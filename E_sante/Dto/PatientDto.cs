using System.ComponentModel.DataAnnotations;

namespace E_sante.Dto
{
    public class PatientDto
    {
        [Required]
        public string Nom { get; set; }
        [Required]
        public string Prenom { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public DateTime DateNaissance { get; set; }
       
        public string Adresse { get; set; }

    }
}

