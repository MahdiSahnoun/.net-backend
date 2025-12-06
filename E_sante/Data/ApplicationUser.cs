using Microsoft.AspNetCore.Identity;

namespace E_sante.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }

        // You probably have:
        public string Role { get; set; }  
    }


}
