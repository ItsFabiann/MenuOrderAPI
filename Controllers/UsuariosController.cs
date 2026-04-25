using MenuOrderAPI.Data;
using MenuOrderAPI.DTOs;
using MenuOrderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuOrderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly MenuOrderContext _context;

        public UsuariosController(MenuOrderContext context)
        {
            _context = context;
        }

        // POST api/usuarios/registro
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return BadRequest(new { mensaje = "Datos incompletos" });

            var existe = await _context.Usuarios
                .AnyAsync(u => u.Email == dto.Email.ToLower());
            if (existe)
                return Conflict(new { mensaje = "Ya existe una cuenta con ese correo" });

            var usuario = new Usuario
            {
                Id = Guid.NewGuid().ToString(),
                Nombre = dto.Nombre,
                Email = dto.Email.ToLower(),
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Cuenta creada exitosamente",
                nombre = usuario.Nombre,
                email = usuario.Email
            });
        }

        // POST api/usuarios/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());

            if (usuario == null)
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });

            bool passwordOk = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.Password);
            if (!passwordOk)
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });

            return Ok(new
            {
                mensaje = "Sesión iniciada",
                nombre = usuario.Nombre,
                email = usuario.Email
            });
        }
    }
}