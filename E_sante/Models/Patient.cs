namespace E_sante.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }

        public DateTime DateNaissance { get; set; }
        public string Adresse { get; set; }

        // FK vers pharmacien créateur / responsable
        public int? PharmacienId { get; set; }          // ✅ clé étrangère
        public Pharmacien? Pharmacien { get; set; }  // navigation
        public ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    }

}
