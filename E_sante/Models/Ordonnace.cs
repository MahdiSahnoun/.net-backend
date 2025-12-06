using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_sante.Models
{
    public class Ordonnance
    {
        // Primary key
        public int Id { get; set; }
        public DateTime DateOrdonnance { get; set; }
        public string Commentaire { get; set; }
        // FK
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
        
        public int PharmacienId { get; set; }
        [ForeignKey("PharmacienId")]
        public Pharmacien Pharmacien { get; set; }


        // Many‑to‑many avec Medicament
        public ICollection<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; } = new List<OrdonnanceMedicament>();
    }

}

