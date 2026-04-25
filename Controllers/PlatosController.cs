using MenuOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuOrderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatosController : ControllerBase
    {
        private readonly MenuOrderContext _context;

        public PlatosController(MenuOrderContext context)
        {
            _context = context;
        }

        // GET api/platos
        [HttpGet]
        public async Task<IActionResult> GetPlatos()
        {
            var platos = await _context.Platos
                .Where(p => p.Disponible)
                .ToListAsync();
            return Ok(platos);
        }

        // GET api/platos/categoria/Entradas
        [HttpGet("categoria/{categoria}")]
        public async Task<IActionResult> GetPorCategoria(string categoria)
        {
            var platos = await _context.Platos
                .Where(p => p.Disponible && p.Categoria == categoria)
                .ToListAsync();
            return Ok(platos);
        }

        // PUT api/platos/5 (para el panel admin)
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPlato(int id, [FromBody] MenuOrderAPI.Models.Plato plato)
        {
            var existente = await _context.Platos.FindAsync(id);
            if (existente == null) return NotFound();

            existente.Nombre = plato.Nombre;
            existente.Descripcion = plato.Descripcion;
            existente.Precio = plato.Precio;
            existente.Disponible = plato.Disponible;

            await _context.SaveChangesAsync();
            return Ok(existente);
        }
    }
}