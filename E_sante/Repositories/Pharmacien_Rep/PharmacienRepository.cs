using E_sante.Context;
using E_sante.Models;
using Microsoft.EntityFrameworkCore;

namespace E_sante.Repositories.Pharmacien_Rep
{
    public class PharmacienRepository : IPharmacienRepository
    {
        private readonly AppDbContext context;

        public PharmacienRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Pharmacien?> CreatePharmacien(Pharmacien pharmacien)
        {
            if (pharmacien is null) throw new ArgumentNullException(nameof(pharmacien));

            context.Pharmaciens.Add(pharmacien);
            await context.SaveChangesAsync();
            return pharmacien;
        }

        public async Task<bool> DeletePharmacien(int id)
        {
            var ph = await context.Pharmaciens.FindAsync(id);
            if (ph != null)
            {
                context.Pharmaciens.Remove(ph);
                await context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Pharmacien>> GetAllPharmaciens()
        {
            return await context.Pharmaciens
                .Include(p => p.Ordonnances)                       // ordonnances du pharmacien
                    .ThenInclude(o => o.OrdonnanceMedicaments)     // lignes ordonnance
                        .ThenInclude(om => om.Medicament)          // médicaments
                .Include(p => p.Patients)                          // patients du pharmacien
                    .ThenInclude(pa => pa.Ordonnances)             // ordonnances des patients
                        .ThenInclude(o => o.OrdonnanceMedicaments)
                            .ThenInclude(om => om.Medicament)
                .ToListAsync();


        }

        public async Task<Pharmacien?> GetPharmacienById(int id)
        {
            return await context.Pharmaciens
                .Include(p => p.Patients)                
                    .ThenInclude(pa => pa.Ordonnances)
                        .ThenInclude(o => o.OrdonnanceMedicaments)
                            .ThenInclude(om => om.Medicament)
                .Include(p => p.Ordonnances)
                    .ThenInclude(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament)
                .FirstOrDefaultAsync(p => p.PharmacienId == id);
        }

        public async Task<Pharmacien?> GetPharmacienByEmail(string email)
        {
            return await context.Pharmaciens
                .FirstOrDefaultAsync(p => p.Email == email);
        }


        public async Task<Pharmacien?> UpdatePharmacien(int id, Pharmacien pharmacien)
        {
            if (pharmacien is null) throw new ArgumentNullException(nameof(pharmacien));

            var existing = await context.Pharmaciens.FindAsync(id);
            if (existing == null) return null;

            existing.Nom = pharmacien.Nom;
            existing.Prenom = pharmacien.Prenom;
            existing.Email = pharmacien.Email;
            existing.MotDePasse = pharmacien.MotDePasse;

            await context.SaveChangesAsync();
            return existing;
        }
    }
}
