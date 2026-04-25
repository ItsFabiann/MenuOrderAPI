using MenuOrderAPI.Data;
using MenuOrderAPI.DTOs;
using MenuOrderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuOrderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly MenuOrderContext _context;

        public PedidosController(MenuOrderContext context)
        {
            _context = context;
        }

        // POST api/pedidos
        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoDto dto)
        {
            var codigo = $"MO-{new Random().Next(1000, 9999)}";
            var total = dto.Items.Sum(i => i.Precio * i.Cantidad);

            var pedido = new Pedido
            {
                Id = Guid.NewGuid().ToString(),
                CodigoPedido = codigo,
                EmailCliente = dto.EmailCliente,
                NombreCliente = dto.NombreCliente,
                Mesa = dto.Mesa,
                MetodoPago = dto.MetodoPago,
                Total = total,
                Estado = "Pendiente",
                Fecha = DateTime.Now,
                Items = dto.Items.Select(i => new ItemPedido
                {
                    NombrePlato = i.NombrePlato,
                    Precio = i.Precio,
                    Cantidad = i.Cantidad
                }).ToList()
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                codigoPedido = pedido.CodigoPedido,
                total = pedido.Total,
                estado = pedido.Estado,
                mensaje = "Pedido recibido en el restaurante"
            });
        }

        // GET api/pedidos/cliente/email@correo.com
        [HttpGet("cliente/{email}")]
        public async Task<IActionResult> GetPedidosCliente(string email)
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Items)
                .Where(p => p.EmailCliente == email)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
            return Ok(pedidos);
        }

        // GET api/pedidos (todos — para el panel admin)
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Items)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
            return Ok(pedidos);
        }

        // PUT api/pedidos/MO-1234/estado
        [HttpPut("{codigo}/estado")]
        public async Task<IActionResult> ActualizarEstado(string codigo, [FromBody] string nuevoEstado)
        {
            var pedido = await _context.Pedidos
                .FirstOrDefaultAsync(p => p.CodigoPedido == codigo);
            if (pedido == null) return NotFound();

            pedido.Estado = nuevoEstado;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = $"Estado actualizado a {nuevoEstado}" });
        }
    }
}