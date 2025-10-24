using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesAPI.Data;
using NotesAPI.Models;
using System.Security.Claims;

namespace NotesAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotasController : ControllerBase
    {
        private readonly NotesContext _context;

        public NotasController(NotesContext context)
        {
            _context = context;
        }
        // ✅ GET: api/notas (Solo devuelve las notas del usuario autenticado)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetNotas()
        {
            // 1️⃣ Obtener el ID del usuario autenticado
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token inválido o expirado.");

            int userId = int.Parse(userIdClaim.Value);

            // 2️⃣ Obtener las notas del usuario autenticado
            var notas = await _context.Notas
                .Where(n => n.UsuarioId == userId)
                .Select(n => new
                {
                    n.Id,
                    n.Titulo,
                    n.Contenido,
                    n.Etiquetas,
                    n.Favorito,
                    n.FechaCreacion
                })
                .ToListAsync();

            // 3️⃣ Responder con una lista limpia (sin referencia al usuario)
            return Ok(notas);
        }


        // ✅ GET: api/notas/5 (Solo puede ver sus propias notas)
        [HttpGet("{id}")]
        public async Task<ActionResult<Nota>> GetNota(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token inválido.");

            int userId = int.Parse(userIdClaim.Value);

            var nota = await _context.Notas
                .Where(n => n.UsuarioId == userId && n.Id == id)
                .Include(n => n.Usuario)
                .FirstOrDefaultAsync();

            if (nota == null)
                return NotFound("Nota no encontrada o no te pertenece.");

            return Ok(nota);
        }

        // ✅ POST: api/notas
        [HttpPost]
        public async Task<ActionResult<Nota>> CrearNota(Nota nota)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token inválido.");

            int userId = int.Parse(userIdClaim.Value);

            // Asociar automáticamente la nota con el usuario autenticado
            nota.UsuarioId = userId;

            _context.Notas.Add(nota);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNota), new { id = nota.Id }, nota);
        }

        // ✅ PUT: api/notas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarNota(int id, Nota nota)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token inválido.");

            int userId = int.Parse(userIdClaim.Value);

            if (id != nota.Id)
                return BadRequest("El ID de la nota no coincide.");

            // Solo permitir actualizar notas del usuario logueado
            var notaExistente = await _context.Notas.FirstOrDefaultAsync(n => n.Id == id && n.UsuarioId == userId);
            if (notaExistente == null)
                return NotFound("Nota no encontrada o no te pertenece.");

            notaExistente.Titulo = nota.Titulo;
            notaExistente.Contenido = nota.Contenido;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ DELETE: api/notas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarNota(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token inválido.");

            int userId = int.Parse(userIdClaim.Value);

            var nota = await _context.Notas.FirstOrDefaultAsync(n => n.Id == id && n.UsuarioId == userId);
            if (nota == null)
                return NotFound("Nota no encontrada o no te pertenece.");

            _context.Notas.Remove(nota);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
