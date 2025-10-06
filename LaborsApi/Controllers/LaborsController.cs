using LaborsApi.Data;
using LaborsApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LaborsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaborsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LaborsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Labors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Labor>>> GetLabors()
        {
            return await _context.Labors.ToListAsync();
        }

        // GET: api/Labors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Labor>> GetLabor(int id)
        {
            var labor = await _context.Labors.FindAsync(id);

            if (labor == null)
            {
                return NotFound();
            }

            return labor;
        }

        // POST: api/Labors
        [HttpPost]
        public async Task<ActionResult<Labor>> PostLabor(Labor labor)
        {
            _context.Labors.Add(labor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLabor), new { id = labor.Id }, labor);
        }

        // PUT: api/Labors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLabor(int id, Labor labor)
        {
            if (id != labor.Id)
            {
                return BadRequest();
            }

            _context.Entry(labor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LaborExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Labors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLabor(int id)
        {
            var labor = await _context.Labors.FindAsync(id);
            if (labor == null)
            {
                return NotFound();
            }

            _context.Labors.Remove(labor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LaborExists(int id)
        {
            return _context.Labors.Any(e => e.Id == id);
        }
    }
}