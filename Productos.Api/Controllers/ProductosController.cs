using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Productos.Api.Context;
using Productos.Api.Dtos;
using Productos.Api.Entities;

namespace Productos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ProductosController(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }
        /// <summary>
        /// Obtiene la lista de productos disponibles en la base de datos.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Devuelve la lista de productos.</response>
        [ProducesResponseType<List<ProductoDto>>(StatusCodes.Status200OK)]
        [Produces("application/json")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<ProductoDto> productos;
            var entities = await _appDbContext.Producto.ToListAsync();
            productos = entities.Select(p => new ProductoDto
            {
                Id = p.Id,
                Encodedkey = p.Encodedkey,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio
            }).ToList();

            return Ok(productos);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductoDtoIn productoDto)
        {
            var producto = new ProductoEntity
            {
                Encodedkey = productoDto.Encodedkey,
                Nombre = productoDto.Nombre,
                Descripcion = productoDto.Descripcion,
                Precio = productoDto.Precio
            };
            _appDbContext.Producto.Add(producto);
            await _appDbContext.SaveChangesAsync();
            IdDto idDto = new IdDto { Id = producto.Id, Mensaje = "Producto registrado" };

            return Created($"Productos/{producto.Id}", idDto); // Se manda el header de localización con la ruta del nuevo recurso creado y el id del producto registrado en el cuerpo de la respuesta
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            ProductoEntity producto = await _appDbContext.Producto.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (producto is null)
                return NotFound(new IdDto { Mensaje = "No se encontro el producto"});          

            ProductoDto productoDto = new ProductoDto 
            {
                Descripcion = producto.Descripcion,
                Encodedkey = producto.Encodedkey,
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio
            };

            return Ok(productoDto);
        }
    }
}
