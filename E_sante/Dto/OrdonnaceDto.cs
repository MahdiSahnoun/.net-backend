using System.ComponentModel.DataAnnotations;

namespace E_sante.Dto
{
    public class OrdonnanceDto
    {
        [Required(ErrorMessage = "Patient ID obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Patient ID invalide")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Pharmacien ID obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Pharmacien ID invalide")]
        public int PharmacienId { get; set; }

        [MaxLength(500, ErrorMessage = "Commentaire trop long")]
        public string? Commentaire { get; set; }

        // Liste des médicaments prescrits
        [Required(ErrorMessage = "Au moins un médicament requis")]
        public List<OrdonnanceMedicamentDto> Medicaments { get; set; } = new();
    }

    public class OrdonnanceMedicamentDto
    {
        [Required(ErrorMessage = "Médicament ID obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Médicament ID invalide")]
        public int MedicamentId { get; set; }

        [Required(ErrorMessage = "Quantité obligatoire")]
        [Range(1, 1000, ErrorMessage = "Quantité entre 1 et 1000")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "Posologie obligatoire")]
        [MaxLength(100, ErrorMessage = "Posologie trop longue")]
        public string Posologie { get; set; }

        [Required(ErrorMessage = "Durée obligatoire")]
        [Range(1, 365, ErrorMessage = "Durée entre 1 et 365 jours")]
        public int DureeEnJours { get; set; }
    }
}
