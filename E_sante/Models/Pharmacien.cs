using System.ComponentModel.DataAnnotations;

namespace E_sante.Models
{
    public class Pharmacien
    {
        public int PharmacienId { get; set; }
        public string Nom { get; set; }

        public string Prenom { get; set; }
        
        public string Email { get; set; }
        
        public string MotDePasse { get; set; }
        // Navigation
        public ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();  // ✅

    }

}
