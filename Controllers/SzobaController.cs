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
    public class SzobaController : ControllerBase
    {
        private readonly FogadoContext _context;

        public SzobaController(FogadoContext context)
        {
            _context = context;
        }

        // GET: api/Szoba
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Szobak>>> GetSzobak()
        {
            return await _context.Szobak.ToListAsync();
        }

        // GET: api/Szoba/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Szobak>> GetSzobak(int id)
        {
            var szobak = await _context.Szobak.FindAsync(id);

            if (szobak == null)
            {
                return NotFound();
            }

            return szobak;
        }

        // PUT: api/Szoba/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSzobak(int id, Szobak szobak)
        {
            if (id != szobak.Szazon)
            {
                return BadRequest();
            }

            _context.Entry(szobak).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SzobakExists(id))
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

        // POST: api/Szoba
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Szobak>> PostSzobak(Szobak szobak)
        {
            _context.Szobak.Add(szobak);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSzobak", new { id = szobak.Szazon }, szobak);
        }

        // DELETE: api/Szoba/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSzobak(int id)
        {
            var szobak = await _context.Szobak.FindAsync(id);
            if (szobak == null)
            {
                return NotFound();
            }

            _context.Szobak.Remove(szobak);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SzobakExists(int id)
        {
            return _context.Szobak.Any(e => e.Szazon == id);
        }
    }
}
