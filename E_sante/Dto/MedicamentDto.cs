using System.ComponentModel.DataAnnotations;

namespace E_sante.Dto
{
    public class MedicamentDto
    {
        [Required]
        public string Nom { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public decimal Prix { get; set; }
        [Required]
        public string etat { get; set; }
        public string? photo { get; set; }
    }
}
