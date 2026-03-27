using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pizzas.Api.Dtos;
using Pizzas.Api.Entities;

namespace Pizzas.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PizzasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ─── PIZZAS ───────────────────────────────────────────

        [HttpGet]
        public IActionResult Get()
        {
            var pizzas = _context.Productos
                .Include(p => p.Menu)
                .Where(p => p.Menu.Titulo == "Pizzas")
                .Select(p => new ProductoDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Ingredientes = p.Ingredientes,
                    Ruta = p.Ruta,
                    Precio = p.Precio
                })
                .ToList();

            return Ok(pizzas);
        }

        // ─── BEBIDAS ──────────────────────────────────────────

        [HttpGet("bebidas")]
        public IActionResult GetBebidas()
        {
            var bebidas = _context.Productos
                .Include(p => p.Menu)
                .Where(p => p.Menu.Titulo == "Bebidas")
                .Select(p => new ProductoConMenuDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Ingredientes = p.Ingredientes,
                    Ruta = p.Ruta,
                    Precio = p.Precio,
                    Menu = new MenuDto
                    {
                        Id = p.Menu.Id,
                        Titulo = p.Menu.Titulo,
                        Subtitulo = p.Menu.Subtitulo,
                        Ruta = p.Menu.Ruta
                    }
                })
                .ToList();

            return Ok(bebidas);
        }

        [HttpPost("bebidas")]
        public IActionResult PostBebida([FromBody] ProductoRequestDto dto)
        {
            var menu = _context.Menus.FirstOrDefault(m => m.Titulo == "Bebidas");
            if (menu is null) return NotFound("No existe el menú de Bebidas.");

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Ingredientes = dto.Ingredientes,
                Ruta = dto.Ruta,
                Precio = dto.Precio,
                MenuId = menu.Id
            };

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetBebidas), new { id = producto.Id }, producto);
        }

        [HttpPut("bebidas/{id}")]
        public IActionResult PutBebida(int id, [FromBody] ProductoRequestDto dto)
        {
            var producto = _context.Productos
                .Include(p => p.Menu)
                .FirstOrDefault(p => p.Id == id && p.Menu.Titulo == "Bebidas");

            if (producto is null) return NotFound($"No se encontró la bebida con Id {id}.");

            producto.Nombre = dto.Nombre;
            producto.Ingredientes = dto.Ingredientes;
            producto.Ruta = dto.Ruta;
            producto.Precio = dto.Precio;

            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("bebidas/{id}")]
        public IActionResult DeleteBebida(int id)
        {
            var producto = _context.Productos
                .Include(p => p.Menu)
                .FirstOrDefault(p => p.Id == id && p.Menu.Titulo == "Bebidas");

            if (producto is null) return NotFound($"No se encontró la bebida con Id {id}.");

            _context.Productos.Remove(producto);
            _context.SaveChanges();

            return NoContent();
        }

        // ─── POLLOS ───────────────────────────────────────────

        [HttpGet("pollos")]
        public IActionResult GetPollos()
        {
            var pollos = _context.Productos
                .Include(p => p.Menu)
                .Where(p => p.Menu.Titulo == "Pollos")
                .Select(p => new ProductoConMenuDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Ingredientes = p.Ingredientes,
                    Ruta = p.Ruta,
                    Precio = p.Precio,
                    Menu = new MenuDto
                    {
                        Id = p.Menu.Id,
                        Titulo = p.Menu.Titulo,
                        Subtitulo = p.Menu.Subtitulo,
                        Ruta = p.Menu.Ruta
                    }
                })
                .ToList();

            return Ok(pollos);
        }

        [HttpPost("pollos")]
        public IActionResult PostPollo([FromBody] ProductoRequestDto dto)
        {
            var menu = _context.Menus.FirstOrDefault(m => m.Titulo == "Pollos");
            if (menu is null) return NotFound("No existe el menú de Pollos.");

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Ingredientes = dto.Ingredientes,
                Ruta = dto.Ruta,
                Precio = dto.Precio,
                MenuId = menu.Id
            };

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetPollos), new { id = producto.Id }, producto);
        }

        [HttpPut("pollos/{id}")]
        public IActionResult PutPollo(int id, [FromBody] ProductoRequestDto dto)
        {
            var producto = _context.Productos
                .Include(p => p.Menu)
                .FirstOrDefault(p => p.Id == id && p.Menu.Titulo == "Pollos");

            if (producto is null) return NotFound($"No se encontró el pollo con Id {id}.");

            producto.Nombre = dto.Nombre;
            producto.Ingredientes = dto.Ingredientes;
            producto.Ruta = dto.Ruta;
            producto.Precio = dto.Precio;

            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("pollos/{id}")]
        public IActionResult DeletePollo(int id)
        {
            var producto = _context.Productos
                .Include(p => p.Menu)
                .FirstOrDefault(p => p.Id == id && p.Menu.Titulo == "Pollos");

            if (producto is null) return NotFound($"No se encontró el pollo con Id {id}.");

            _context.Productos.Remove(producto);
            _context.SaveChanges();

            return NoContent();
        }
    }
}