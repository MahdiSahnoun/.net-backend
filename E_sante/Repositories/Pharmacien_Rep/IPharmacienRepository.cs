using E_sante.Models;

namespace E_sante.Repositories.Pharmacien_Rep
{
    public interface IPharmacienRepository
    {
        Task<List<Pharmacien>> GetAllPharmaciens();
        Task<Pharmacien?> GetPharmacienById(int id);
        Task<Pharmacien?> CreatePharmacien(Pharmacien pharmacien);
        Task<Pharmacien?> UpdatePharmacien(int id, Pharmacien pharmacien);
        Task<Pharmacien?> GetPharmacienByEmail(string email);
        Task<bool> DeletePharmacien(int id);
    }
}
