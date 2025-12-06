using E_sante.Context;
using E_sante.Dto;
using E_sante.Models;
using E_sante.Repositories.Ordonnance_Rep;
using Microsoft.EntityFrameworkCore;

namespace E_sante.Repositories
{
    public class OrdonnanceRepository : IOrdonnanceRepository
    {
        private readonly AppDbContext context;

        public OrdonnanceRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Ordonnance?> CreateOrdonnance(OrdonnanceDto dto)
        {
            if (dto == null || !dto.Medicaments.Any()) return null;

            // Charger les entités avec leurs collections
            var patient = await context.Patients
                .Include(p => p.Ordonnances)  // ✅ Charge la collection
                .FirstOrDefaultAsync(p => p.PatientId == dto.PatientId);

            var pharmacien = await context.Pharmaciens
                .Include(p => p.Ordonnances)  // ✅ Charge la collection
                .FirstOrDefaultAsync(p => p.PharmacienId == dto.PharmacienId);

            var ordonnance = new Ordonnance
            {
                PatientId = dto.PatientId,
                PharmacienId = dto.PharmacienId,
                DateOrdonnance = DateTime.Now,
                Commentaire = dto.Commentaire,
                OrdonnanceMedicaments = new List<OrdonnanceMedicament>()
            };

            // Ajouter à Patient.Ordonnances
            if (patient != null) patient.Ordonnances.Add(ordonnance);

            // Ajouter à Pharmacien.Ordonnances  
            if (pharmacien != null) pharmacien.Ordonnances.Add(ordonnance);

            // Ajouter médicaments (même logique)
            foreach (var med in dto.Medicaments)
            {
                var medicament = await context.Medicaments
                    .Include(m => m.OrdonnanceMedicaments)
                    .FirstOrDefaultAsync(m => m.MedicamentId == med.MedicamentId);

                if (medicament != null)
                {
                    var om = new OrdonnanceMedicament
                    {
                        MedicamentId = med.MedicamentId,
                        Quantite = med.Quantite,
                        Posologie = med.Posologie,
                        DureeEnJours = med.DureeEnJours
                    };
                    ordonnance.OrdonnanceMedicaments.Add(om);
                    medicament.OrdonnanceMedicaments.Add(om);  // ✅ Bidirectionnel
                }
            }

            context.Ordonnances.Add(ordonnance);
            await context.SaveChangesAsync();
            return ordonnance;
        }

        public async Task<bool> DeleteOrdonnance(int id)
        {
            var ordonnance = await context.Ordonnances
                .Include(o => o.Patient)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (ordonnance != null)
            {
                context.Ordonnances.Remove(ordonnance);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Ordonnance>> GetAllOrdonnances()
        {
            return await context.Ordonnances
                .Include(o => o.Patient)
                .Include(o => o.Pharmacien)
                .Include(o => o.OrdonnanceMedicaments)
                    .ThenInclude(om => om.Medicament)
                .ToListAsync();
        }

        public async Task<Ordonnance?> GetOrdonnanceById(int id)
        {
            return await context.Ordonnances
                .Include(o => o.Patient)
                .Include(o => o.Pharmacien)
                .Include(o => o.OrdonnanceMedicaments)
                    .ThenInclude(om => om.Medicament)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Ordonnance?> UpdateOrdonnance(int id, Ordonnance ordonnance)
        {
            var existing = await context.Ordonnances.FindAsync(id);
            if (existing == null) return null;

            existing.PatientId = ordonnance.PatientId;
            existing.PharmacienId = ordonnance.PharmacienId;
            existing.DateOrdonnance = ordonnance.DateOrdonnance;
            existing.Commentaire = ordonnance.Commentaire;
            // OrdonnanceMedicaments géré séparément

            await context.SaveChangesAsync();
            return existing;
        }
    }
}
