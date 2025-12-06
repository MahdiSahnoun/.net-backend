using E_sante.Models;

namespace E_sante.Repositories.Med_rep
{
    public interface IMedicamentRepository
    {
        Task<List<Medicament>> GetAllMedicaments();
        Task<Medicament?> GetMedicamentById(int id);
        Task<Medicament?> CreateMedicament(Medicament medicament);
        Task<Medicament?> UpdateMedicament(int id, Medicament medicament);
        Task<bool> DeleteMedicament(int id);
    }
}
