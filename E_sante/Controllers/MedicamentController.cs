using E_sante.Models;
using E_sante.Repositories.Med_rep;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using E_sante.Dto;
using Microsoft.AspNetCore.Authorization;

namespace E_sante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MedicamentController : ControllerBase
    {
        private readonly IMedicamentRepository repository;
        public MedicamentController(IMedicamentRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMedicament()
        {
            var medicaments = await repository.GetAllMedicaments();
            return Ok(medicaments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMedicamentById(int id)
        {
            var medicament = await repository.GetMedicamentById(id);
            if (medicament == null)
            {
                return NotFound("Medicament inexistant");
            }
            return Ok(medicament);
        }

        [HttpPost]

        public async Task<IActionResult> CreateMedicament([FromBody] MedicamentDto medicament)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // Vérification existence
            var allMedicament = await repository.GetAllMedicaments();
            if (allMedicament.Any(m => m.Nom == medicament.Nom))
                return Conflict("Medicament déjà existant");
            // Mapping DTO → Entity
            var newMedicament = new Medicament
            {
                Nom = medicament.Nom,
                Description = medicament.Description,
                Prix = medicament.Prix,
                etat = medicament.etat,
                photo = medicament.photo
            };
            var createdMed = await repository.CreateMedicament(newMedicament);
            // Vérification
            if (createdMed == null)
                return StatusCode(500, "Erreur lors de la création du médicament.");
            return CreatedAtAction(nameof(GetMedicamentById), new { id = createdMed.MedicamentId }, createdMed);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicament(int id)
        {
            var med = await repository.GetMedicamentById(id);
            if (med == null)
                return NotFound("Medicament inexistant");
            var deleted = await repository.DeleteMedicament(id);
            if (deleted)
            {
                return NoContent();
            }
            return NotFound("erreur de suppression medicament");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMedicament([FromBody] Medicament medicament)
        {
            if (medicament is null)
                return BadRequest("Payload is null.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingMedicament = await repository.GetMedicamentById(medicament.MedicamentId);
            if (existingMedicament == null)
                return NotFound("Medicament inexistant");

            var updatedMedicament = await repository.UpdateMedicament(medicament.MedicamentId, medicament);
            if (updatedMedicament != null)
            {
                return NoContent();
            }

            return StatusCode(500, "Erreur lors de la mise à jour du medicament");
        }
    }
}

