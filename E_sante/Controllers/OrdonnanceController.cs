using E_sante.Dto;
using E_sante.Models;
using E_sante.Repositories;
using E_sante.Repositories.Ordonnance_Rep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_sante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdonnanceController : ControllerBase
    {
        private readonly IOrdonnanceRepository repository;

        public OrdonnanceController(IOrdonnanceRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrdonnances()
        {
            return Ok(await repository.GetAllOrdonnances());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrdonnanceById(int id)
        {
            var ordonnance = await repository.GetOrdonnanceById(id);
            if (ordonnance == null)
                return NotFound("Ordonnance inexistante");
            return Ok(ordonnance);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrdonnance([FromBody] OrdonnanceDto dto)
        {
            if (dto == null) return BadRequest("Payload is null.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await repository.CreateOrdonnance(dto);
            if (created == null)
                return BadRequest("Erreur création ordonnance inexistant");

            return CreatedAtAction(nameof(GetOrdonnanceById),
                new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrdonnance(int id)
        {
            var deleted = await repository.DeleteOrdonnance(id);
            if (deleted) return NoContent();
            return NotFound("Ordonnance inexistante");
        }
    }
}
