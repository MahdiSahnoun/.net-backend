using E_sante.Context;
using E_sante.Models;
using Microsoft.EntityFrameworkCore;

namespace E_sante.Repositories.Med_rep
{
    public class MedicamentRepository : IMedicamentRepository
    {
        private readonly AppDbContext context;

        public MedicamentRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Medicament?> CreateMedicament(Medicament medicament)
        {
            if (medicament == null) {
                throw new ArgumentNullException(nameof(medicament));
            }

            context.Medicaments.Add(medicament);
            await context.SaveChangesAsync();
            return medicament;
        }

        public async Task<bool> DeleteMedicament(int id)
        {
            var med = await context.Medicaments.FindAsync(id);
            if (med != null)
            {
                context.Medicaments.Remove(med);
                await context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Medicament>> GetAllMedicaments()
        {
            return await context.Medicaments
                .Include(m => m.OrdonnanceMedicaments)   // Charge les ordonnances-médicaments
                    .ThenInclude(om => om.Ordonnance)    // Charge la commande liée
                        .ThenInclude(o => o.Patient)     // Charge le patient lié à l'ordonnance
                .ToListAsync();
        }

        public async Task<Medicament?> GetMedicamentById(int id)
        {
            return await context.Medicaments
                .Include(m => m.OrdonnanceMedicaments)
                    .ThenInclude(om => om.Ordonnance)
                        .ThenInclude(o => o.Patient)
                .FirstOrDefaultAsync(m => m.MedicamentId == id);
        }

        public async Task<Medicament?> UpdateMedicament(int id, Medicament medicament)
        {
            if (medicament is null) throw new ArgumentNullException(nameof(medicament));

            var existing = await context.Medicaments.FindAsync(id);
            if (existing == null)
            {
                return null;
            }

            existing.Nom = medicament.Nom;
            existing.Description = medicament.Description;
            existing.Prix = medicament.Prix;
            existing.etat = medicament.etat;
            existing.photo = medicament.photo;

            await context.SaveChangesAsync();
            return existing;
        }
    }
}
