using System.Runtime.InteropServices;

namespace E_sante.Models
{
    public class Medicament
    {
        public int MedicamentId { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }
        public string etat { get; set; }

        public string? photo { get; set; }

        public ICollection<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; } = new List<OrdonnanceMedicament>();
    }

}
