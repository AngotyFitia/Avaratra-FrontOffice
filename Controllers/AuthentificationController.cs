using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Avaratra.FrontOffice.Models;
using Avaratra.FrontOffice.Services;
using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Avaratra.FrontOffice.Controllers{
    public class AuthentificationController : Controller
    {
        private readonly ILogger<AuthentificationController> _logger;
        private readonly AuthentificationService _authService;

        public AuthentificationController(ILogger<AuthentificationController> logger, AuthentificationService authService)
        {
            _logger = logger;
            _authService = authService;
        }

        [HttpPost]
        public IActionResult Login(IFormCollection form)
        {
            try{
                if (string.IsNullOrWhiteSpace(form["email"]))
                {
                    throw new Exception("Veuillez renseigner votre email.");
                }else if (string.IsNullOrWhiteSpace(form["motDePasse"]))
                {
                    throw new Exception("Veuillez renseigner votre mot de passe.");
                }
                Utilisateur user = _authService.Login(form["email"], form["motDePasse"].ToString().Trim());
                if(user==null)
                {
                    throw new Exception("Email ou mot de passe incorrect.");
                }
                Console.WriteLine(user.etat);
                if (user.etat == 0)
                {
                    throw new Exception("Veuillez d'abord confirmer votre email dans Gmail.");
                }
                if (user.etat == 5 || user.etat == 10)
                {
                    TempData["WarningMessage"] = "Votre compte est encore en attente de validation.";
                    ViewData["Layout"] = "_LayoutAccueil";
                    return RedirectToAction("Login", "Home");
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes("MaCléSecrèteTrèsLongueEtSécurisée");
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, user.email),
                        new Claim("UserId", user.idUtilisateur.ToString())
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwt = tokenHandler.WriteToken(token);

                ViewData["Layout"] = "_LayoutAccueil";
                // return RedirectToAction("Index", "Accueil", new { token = jwt, id = user.idUtilisateur });
                return RedirectToAction("Index", "Accueil");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                ViewData["Layout"] = "_LayoutAccueil";
                return View("~/Views/Home/Login.cshtml");
            }
        }
    }
}






