using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionPrestamos.Api.Models;
using GestionPrestamos.Context;

namespace GestionPrestamos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PrestamosController : ControllerBase
    {
        private readonly Contexto _context;

        public PrestamosController(Contexto context)
        {
            _context = context;
        }

        // GET: api/Prestamos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prestamos>>> GetPrestamos()
        {
            return await _context.Prestamos.AsNoTracking().ToListAsync();
        }

        // GET: api/Prestamos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Prestamos>> GetPrestamo(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);

            if (prestamo == null)
                return NotFound();

            return prestamo;
        }

        // POST: api/Prestamos
        [HttpPost]
        public async Task<ActionResult<Prestamos>> PostPrestamo(Prestamos prestamo)
        {
            prestamo.Fecha = DateTime.Now;

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPrestamo), new { id = prestamo.PrestamoId }, prestamo);
        }

        // PUT: api/Prestamos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrestamo(int id, Prestamos prestamo)
        {
            var existente = await _context.Prestamos.FindAsync(id);
            if (existente == null)
                return NotFound($"No se encontró un préstamo con ID {id}");

            // Actualizar campos relevantes
            existente.NombreCliente = prestamo.NombreCliente;
            existente.Concepto = prestamo.Concepto;
            existente.Balance = prestamo.Balance;
            existente.Fecha = prestamo.Fecha != default ? prestamo.Fecha : existente.Fecha;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Prestamos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrestamo(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null)
                return NotFound($"No existe un préstamo con ID {id}");

            _context.Prestamos.Remove(prestamo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}