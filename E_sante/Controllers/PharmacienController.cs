using E_sante.Dto;
using E_sante.Models;
using E_sante.Repositories.Pharmacien_Rep;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
            
namespace E_sante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PharmacienController : ControllerBase
    {
        private readonly IPharmacienRepository repository;

        public PharmacienController(IPharmacienRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPharmaciens()
        {
            var phs = await repository.GetAllPharmaciens();

            return Ok(phs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPharmacienById(int id)
        {
            var ph = await repository.GetPharmacienById(id);
            if (ph == null) return NotFound("Pharmacien inexistant");
            return Ok(ph);
        }

        [HttpPost]
        
        public async Task<IActionResult> CreatePharmacien([FromBody] PharmacienDto pharmacienDto)
        {
            if (pharmacienDto is null) return BadRequest("Payload is null.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var all = await repository.GetAllPharmaciens();
            if (all.Any(p => p.Email == pharmacienDto.Email))
                return Conflict("Pharmacien avec cet email existe déjà.");

            var newPharmacien = new Pharmacien
            {
                Nom = pharmacienDto.Nom,
                Prenom = pharmacienDto.Prenom,
                Email = pharmacienDto.Email,
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(pharmacienDto.MotDePasse)
            };

            var created = await repository.CreatePharmacien(newPharmacien);
            if (created == null)
                return StatusCode(500, "Erreur lors de la création du pharmacien.");

            return CreatedAtAction(nameof(GetPharmacienById), new { id = created.PharmacienId }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePharmacien(int id)
        {
            var existing = await repository.GetPharmacienById(id);
            if (existing == null) return NotFound("Pharmacien inexistant");

            var deleted = await repository.DeletePharmacien(id);
            if (deleted) return NoContent();

            return StatusCode(500, "Erreur lors de la suppression");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePharmacien(int id, [FromBody] Pharmacien pharmacien)
        {
            if (pharmacien is null) return BadRequest("Payload is null.");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != pharmacien.PharmacienId) return BadRequest("Id mismatch.");

            var existing = await repository.GetPharmacienById(id);
            if (existing == null) return NotFound("Pharmacien inexistant");

            var updated = await repository.UpdatePharmacien(id, pharmacien);
            if (updated != null) return NoContent();

            return StatusCode(500, "Erreur lors de la mise à jour du pharmacien");
        }
    }
}
