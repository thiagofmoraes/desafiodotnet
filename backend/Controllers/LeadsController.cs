using backend.Models;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leadService;

        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        // GET: api/leads
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lead>>> GetLeads()
        {
            var leads = await _leadService.GetAllLeadsAsync();
            return Ok(leads);
        }

        // GET: api/leads/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Lead>> GetLead(int id)
        {
            var lead = await _leadService.GetLeadByIdAsync(id);
            if (lead == null) return NotFound();
            return Ok(lead);
        }

        // POST: api/leads
        [HttpPost]
        public async Task<ActionResult<Lead>> CreateLead(Lead lead)
        {
            try
            {
                var createdLead = await _leadService.CreateLeadAsync(lead);
                return CreatedAtAction(nameof(GetLead), new { id = createdLead.Id }, createdLead);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/leads/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLead(int id, [FromBody] LeadUpdateDto leadDto)
        {
            try
            {
                var updatedLead = await _leadService.UpdateLeadAsync(id, leadDto);
                if (updatedLead == null) return NotFound();

                return Ok(updatedLead);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/leads/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLead(int id)
        {
            var success = await _leadService.DeleteLeadAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}