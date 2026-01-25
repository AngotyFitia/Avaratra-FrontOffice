using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Avaratra.FrontOffice.Models;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Avaratra.FrontOffice.Services;

using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;


namespace Avaratra.FrontOffice.Controllers{
    public class InscriptionController : Controller
    {
        private readonly ILogger<InscriptionController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly AuthentificationService _authService;


        public InscriptionController(ILogger<InscriptionController> logger, IEmailService emailService, AuthentificationService authService,  IConfiguration configuration)
        {
            _logger = logger;
            _emailService = emailService;
            _authService = authService;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<ActionResult> Inscription(IFormCollection form){
            try {
                string idCommuneStr = form["idCommune"];
                if (form["motDePasse"] != form["confirmation"]) { 
                    throw new Exception("La confirmation du mot de passe ne correspond pas."); 
                }
                if (string.IsNullOrWhiteSpace(idCommuneStr))
                {
                    throw new Exception("Veuillez fournir votre commune actuelle.");
                }
                var token = Guid.NewGuid().ToString();            
                int idCommune = int.Parse(idCommuneStr);
                string motDePasseHashe = BCrypt.Net.BCrypt.HashPassword(form["motDePasse"].ToString().Trim());
                Profil profil = Profil.getById(6);
                Commune commune = Commune.getById(idCommune);
                Utilisateur utilisateur = new Utilisateur(form["nom"], form["prenoms"], form["email"], motDePasseHashe, 0, DateTime.Parse(form["dateNaissance"]), profil, commune);
                utilisateur.tokenConfirmation=token;
                Console.WriteLine("avant token"+utilisateur.tokenConfirmation);
                utilisateur.insert(null);
                if(utilisateur!=null){
                    var baseUrl = _configuration["AppSettings:BaseUrl"]; 
                    var confirmationLink = $"{baseUrl}/Inscription/Confirmation?token={token}"; 
                    var emailBody = EmailService.GetConfirmationEmail(utilisateur.nom, confirmationLink); 
                    await _emailService.SendEmailAsync(utilisateur.email, "Confirmation de votre compte", emailBody); 
                    TempData["SuccesMessage"] = "<i class='bi bi-envelope'></i> Un email de confirmation vous a été envoyé. Veuillez vérifier votre boîte mail.";
                }
                return RedirectToAction("Register", "Home");
            } 
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                ViewData["Layout"] = "_LayoutAccueil";
                List<Commune> communes = new Commune().getAll(null);
                return View("~/Views/Home/Register.cshtml", communes);
            }
        }

        public IActionResult Confirmation(string token)
        {
            Utilisateur utilisateur= Utilisateur.getByToken(token);
            if (utilisateur == null)
            {
                TempData["ErrorMessage"] = "Lien de confirmation invalide ou expiré.";
                ViewData["Layout"] = "_LayoutAccueil";
                return RedirectToAction("Register", "Home");
            }
            utilisateur.updateToken(null, 5);
            ViewData["Layout"] = "_LayoutAccueil";
            TempData["SuccesMessage"] = "<i class='bi bi-check'></i> Votre email a été confirmé, mais encore en attente de validation de l'administrateur.";
            return RedirectToAction("Register", "Home");
        }

    }
}






