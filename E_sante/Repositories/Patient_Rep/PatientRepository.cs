using E_sante.Context;
using E_sante.Models;
using Microsoft.EntityFrameworkCore;

namespace E_sante.Repositories.Patient_Rep
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext context;
        public PatientRepository(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<Patient?> CreatePatient(Patient patient)
        {
            context.Patients.Add(patient);
            await context.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> DeletePatient(int id)
        {
            var patient = context.Patients.Find(id);
            if (patient != null) {
                context.Patients.Remove(patient);
                await context.SaveChangesAsync();
                return true; }
            else return false;
        }

        public async Task<List<Patient>> GetAllPatients()
        {
            return await context.Patients
                .Include(p => p.Ordonnances)  // ✅ Charge les ordonnances
                    .ThenInclude(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament)
                .Include(p => p.Ordonnances)
                    .ThenInclude(o => o.Pharmacien)
                .ToListAsync();
        }


        public async Task<Patient?> GetPatientById(int id)
        {
            return await context.Patients
                .Include(p => p.Ordonnances)  // ✅ IMPORTANT !
                    .ThenInclude(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament)
                .FirstOrDefaultAsync(p => p.PatientId == id);
        }

        public async Task<Patient?> UpdatePatient(int patientId, Dto.PatientUpdateDto updatedPatient)
        {
            var pat = await context.Patients.FindAsync(patientId);

            if (pat == null)
            {
                return null; 
            }
            pat.DateNaissance = updatedPatient.DateNaissance;
            pat.Prenom = updatedPatient.Prenom;
            pat.Nom = updatedPatient.Nom;
            pat.Email = updatedPatient.Email;
            pat.Adresse = updatedPatient.Adresse;
            await context.SaveChangesAsync();
            return pat;
        }

        public async Task<bool> PatientExists(string email)
        {
            return await context.Patients.AnyAsync(p => p.Email == email);
        }
    }
}
