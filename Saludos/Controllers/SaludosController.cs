using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Saludos.Dtos;

namespace Saludos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaludosController : ControllerBase
    {
        /// <summary>
        /// Handles HTTP GET requests and returns a simple greeting message.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the greeting message as the response body.</returns>
        [HttpGet] //Decorador para indicar que este método responde a solicitudes GET
        public IActionResult Get()
        {
            return Ok("Hola Mundo");
        }

        [HttpGet("{saludo}")]
        public IActionResult Get(string saludo)
        {
            return Ok($"Hola {saludo}");
        }

        [HttpPost]
        public IActionResult Post([FromBody] SaludoDtoIn saludoDtoIn)
        {
            //var json = new { Mensaje = $"Hola {saludoDtoIn.Saludo}" }; //Creación de un objeto anónimo con la propiedad Mensaje
            //return Ok(json);
            IdDto idDto = new IdDto 
            {
                Id = Guid.NewGuid().ToString(),
                Mensaje = $"Hola {saludoDtoIn.Saludo}",
            }; //Creación de un objeto IdDto con un nuevo GUID

            return Ok(idDto);
        }

        /// <summary>
        /// Regresa un error 500 Internal Server Error con un ProblemDetails personalizado
        /// </summary>
        /// <returns></returns>
        /// <response code="500"></response>
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        [HttpDelete]
        public IActionResult Delete()
        {
            try
            {
                throw new Exception("Este es un error");
            }
            catch (Exception)
            {
                ProblemDetails problemDetails = new ProblemDetails
                {
                    Title = "Error al eliminar el saludo",
                    Detail = "Ocurrió un error al intentar eliminar el saludo. Por favor, inténtelo de nuevo más tarde.",
                    Status = StatusCodes.Status500InternalServerError
                };
                return StatusCode(StatusCodes.Status500InternalServerError, problemDetails);
            }
        }
    }
}
