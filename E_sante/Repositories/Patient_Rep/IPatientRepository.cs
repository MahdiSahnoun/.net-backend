using E_sante.Models;

namespace E_sante.Repositories.Patient_Rep
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllPatients();
        Task<Patient?> GetPatientById(int id);
        Task<Patient?> CreatePatient(Patient patient);
        Task<Patient?> UpdatePatient(int id, Dto.PatientUpdateDto patient);
        Task<bool> DeletePatient(int id);
        Task<bool> PatientExists(string email);
    }
}
