using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_sante.Models
{
    public class OrdonnanceMedicament
    {
        // 1ère partie de la clé primaire
        [Key, Column(Order = 0)]
        public int OrdonnanceId { get; set; }
        [ForeignKey("OrdonnanceId")]
        public Ordonnance Ordonnance { get; set; }

        // 2ème partie de la clé primaire
        [Key, Column(Order = 1)]
        public int MedicamentId { get; set; }
        [ForeignKey("MedicamentId")]
        public Medicament Medicament { get; set; }

        // Champs métier (PAS dans la clé primaire)
        
        public int Quantite { get; set; }

        
        public string Posologie { get; set; } = "1cp/jour";

        
        public int DureeEnJours { get; set; }
    }
}
