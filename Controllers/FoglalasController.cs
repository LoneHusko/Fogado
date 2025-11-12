using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fogado.Data;
using Fogado.Models;

namespace Fogado.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoglalasController : ControllerBase
    {
        private readonly FogadoContext _context;

        public FoglalasController(FogadoContext context)
        {
            _context = context;
        }

        // GET: api/Foglalas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Foglalasok>>> GetFoglalasok()
        {
            return await _context.Foglalasok.ToListAsync();
        }

        // GET: api/Foglalas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Foglalasok>> GetFoglalasok(int id)
        {
            var foglalasok = await _context.Foglalasok.FindAsync(id);

            if (foglalasok == null)
            {
                return NotFound();
            }

            return foglalasok;
        }

        // PUT: api/Foglalas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFoglalasok(int id, Foglalasok foglalasok)
        {
            if (id != foglalasok.Fsorsz)
            {
                return BadRequest();
            }

            _context.Entry(foglalasok).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FoglalasokExists(id))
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

        // POST: api/Foglalas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Foglalasok>> PostFoglalasok(Foglalasok foglalasok)
        {
            _context.Foglalasok.Add(foglalasok);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFoglalasok", new { id = foglalasok.Fsorsz }, foglalasok);
        }

        // DELETE: api/Foglalas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFoglalasok(int id)
        {
            var foglalasok = await _context.Foglalasok.FindAsync(id);
            if (foglalasok == null)
            {
                return NotFound();
            }

            _context.Foglalasok.Remove(foglalasok);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FoglalasokExists(int id)
        {
            return _context.Foglalasok.Any(e => e.Fsorsz == id);
        }
    }
}
