using System.ComponentModel.DataAnnotations;

namespace E_sante.Authentification
{
    // login (inscription)
    public class LoginDto
    {
        [Required(ErrorMessage = "Email obligatoire")]
        [EmailAddress]
        public string Email { get; set; }

        [ Required(ErrorMessage = "Mot de passe obligatoire")]
        public string MotDePasse { get; set; }
    }
}