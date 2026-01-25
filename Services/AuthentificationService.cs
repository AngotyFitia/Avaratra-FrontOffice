using Avaratra.FrontOffice.Models;
using BCrypt.Net;
using Avaratra.FrontOffice.Models;
namespace Avaratra.FrontOffice.Services{

    public class AuthentificationService
    {

        public AuthentificationService(){ }

        public Utilisateur Login(string email, string motDePasse)
        {
            Utilisateur utilisateur = Utilisateur.login(email);
            Console.WriteLine(utilisateur.prenoms);
            Console.WriteLine(utilisateur.motDePasse);
            if (utilisateur == null)
            {
                return null;
            }else{
                Console.WriteLine($"Mot de passe saisi (codes) : {string.Join(",", motDePasse.Select(c => (int)c))}");
                Console.WriteLine($"Mot de passe saisi : '{motDePasse}' (len={motDePasse.Length})");
                Console.WriteLine($"Hash en base : '{utilisateur.motDePasse}' (len={utilisateur.motDePasse.Length})");
                bool isValid = BCrypt.Net.BCrypt.Verify(motDePasse, utilisateur.motDePasse);
                Console.WriteLine($"Résultat de la vérification : {isValid}");
                if (!isValid) { 
                    return null; 
                }
                Console.WriteLine($"Résultat de la vérification : {isValid}");
            }
            
            return utilisateur;
        }

    }
} 

