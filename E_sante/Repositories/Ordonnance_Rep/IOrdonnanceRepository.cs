using E_sante.Dto;
using E_sante.Models;

namespace E_sante.Repositories.Ordonnance_Rep
{
    public interface IOrdonnanceRepository
    {
        Task<List<Ordonnance>> GetAllOrdonnances();
        Task<bool> DeleteOrdonnance(int id);
        Task<Ordonnance?> CreateOrdonnance(OrdonnanceDto dto);

        Task<Ordonnance?> GetOrdonnanceById(int id);
        Task<Ordonnance?> UpdateOrdonnance(int id, Ordonnance ordonnance);
    }
}
