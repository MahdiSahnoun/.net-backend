using E_sante.Dto;
using E_sante.Dto;
using E_sante.Models;
using E_sante.Repositories.Patient_Rep;
using E_sante.Repositories.Pharmacien_Rep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_sante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository repository;
        private readonly IPharmacienRepository pharmacienRepository;

        public PatientController(IPatientRepository repository)
        {
            this.repository = repository;
        }

       
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            return Ok(await repository.GetAllPatients());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await repository.GetPatientById(id);
            if (patient == null)
            {
                return NotFound("Patient inexistant");
            }
            return Ok(patient);
        }

        // POST: api/Patient
        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] PatientDto patient)
        {
            if (patient is null)
                return BadRequest("Payload is null.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // 1️⃣ Récupérer l’email du pharmacien à partir du token
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            // claim Name = Email dans ton Login
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized("Utilisateur non authentifié.");

            // 2️⃣ Chercher le Pharmacien correspondant
            var pharmacien = await pharmacienRepository.GetPharmacienByEmail(userEmail);

            if (pharmacien == null)
                return BadRequest("Pharmacien introuvable pour cet utilisateur.");


            if (await repository.PatientExists(patient.Email))
            {
                return BadRequest("Patient avec cet email existe déjà.");
            }

            // Map DTO to entity
            var newPatientEntity = new Patient
            {
                Nom = patient.Nom,
                Prenom = patient.Prenom,
                Email = patient.Email,
                DateNaissance = patient.DateNaissance,
                Adresse = patient.Adresse,
                PharmacienId = pharmacien.PharmacienId,
               // Pharmacien = pharmacien
            };

            var created = await repository.CreatePatient(newPatientEntity);

            // created.PatientId will be populated after SaveChangesAsync
            return CreatedAtAction(nameof(GetPatientById),
                new { id = created.PatientId },
                created);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var existingPatient = await repository.GetPatientById(id);
            if (existingPatient == null)
            {
                return NotFound("Patient inexistant.");
            }

            var deleted = await repository.DeletePatient(id);
            if (deleted)
                return NoContent();

            return NotFound("Erreur de suppression");
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] PatientUpdateDto patientDto)
        {
            if (patientDto == null)
            {
                return BadRequest("Payload is null.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingPatient = await repository.GetPatientById(id);
            if (existingPatient == null)
            {
                return NotFound("Patient inexistant");
            }

            var updatedPatient = await repository.UpdatePatient(id, patientDto);
            if (updatedPatient != null)
            {
                return Ok(updatedPatient);
            }

            return StatusCode(500, "Erreur lors de la mise à jour du patient");
        }
    }
}
