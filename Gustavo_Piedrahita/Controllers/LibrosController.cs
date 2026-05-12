using GustavoPiedrahita.Data;
using GustavoPiedrahita.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GustavoPiedrahita.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLibros()
        {
            var libros = await _context.Libros
                .Include(l => l.Libreria)
                .Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    l.Tipo,
                    l.Genero,
                    Libreria = new
                    {
                        l.Libreria.Id,
                        l.Libreria.Nombre,
                        l.Libreria.Direccion,
                        l.Libreria.Ciudad
                    }
                })
                .ToListAsync();

            return Ok(libros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibro(int id)
        {
            var libro = await _context.Libros
                .Include(l => l.Libreria)
                .Where(l => l.Id == id)
                .Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    l.Tipo,
                    l.Genero,
                    Libreria = new
                    {
                        l.Libreria.Id,
                        l.Libreria.Nombre,
                        l.Libreria.Direccion,
                        l.Libreria.Ciudad
                    }
                })
                .FirstOrDefaultAsync();

            if (libro == null)
                return NotFound();

            return Ok(libro);
        }

        [HttpPost]
        public async Task<IActionResult> CrearLibro(Libro libro)
        {
            var existeLibreria = await _context.Librerias
                .AnyAsync(l => l.Id == libro.LibreriaId);

            if (!existeLibreria)
                return BadRequest("La librería no existe");

            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();

            return Ok(libro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarLibro(int id, Libro libro)
        {
            if (id != libro.Id)
                return BadRequest("El id de la URL no coincide con el id del libro.");

            var existeLibro = await _context.Libros.AnyAsync(l => l.Id == id);

            if (!existeLibro)
                return NotFound();

            _context.Entry(libro).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(libro);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarLibro(int id)
        {
            var libro = await _context.Libros.FindAsync(id);

            if (libro == null)
                return NotFound();

            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();

            return Ok(libro);
        }

        [HttpGet("genero/{genero}")]
        public async Task<IActionResult> BuscarPorGenero(string genero)
        {
            var libros = await _context.Libros
                .Include(l => l.Libreria)
                .Where(l => l.Genero.ToLower() == genero.ToLower())
                .ToListAsync();

            return Ok(libros);
        }

        [HttpGet("fisicos")]
        public async Task<IActionResult> LibrosFisicos()
        {
            var libros = await _context.Libros
                .Include(l => l.Libreria)
                .Where(l => l.Tipo.ToLower() == "fisico")
                .ToListAsync();

            return Ok(libros);
        }

        [HttpGet("ordenados")]
        public async Task<IActionResult> LibrosOrdenados()
        {
            var libros = await _context.Libros
                .Include(l => l.Libreria)
                .OrderBy(l => l.Nombre)
                .ToListAsync();

            return Ok(libros);
        }
    }
}
