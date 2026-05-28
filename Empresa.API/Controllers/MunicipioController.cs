using Microsoft.AspNetCore.Mvc;
using Empresa.API.Interfaces;
using Empresa.Entidades;

namespace Empresa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MunicipioController : ControllerBase
    {
        private readonly IMunicipioService _municipioService;

        public MunicipioController(IMunicipioService municipioService)
        {
            _municipioService = municipioService;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var municipios = _municipioService.ObtenerTodos();
            return Ok(municipios);
        }

        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var municipio = _municipioService.ObtenerPorId(id);
            if (municipio == null)
                return NotFound("Municipio no encontrado");

            return Ok(municipio);
        }

        [HttpGet("nombre/{nombre}")]
        public IActionResult ObtenerPorNombre(string nombre)
        {
            var municipio = _municipioService.ObtenerPorNombre(nombre);
            if (municipio == null)
                return NotFound("Municipio no encontrado");

            return Ok(municipio);
        }

        [HttpPost]
        public IActionResult Agregar(Municipio municipio)
        {
            if (string.IsNullOrEmpty(municipio.Nombre))
                return BadRequest("El nombre del municipio es requerido");

            var resultado = _municipioService.Agregar(municipio);
            return Ok(resultado);
        }

        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, Municipio municipio)
        {
            var resultado = _municipioService.Actualizar(id, municipio);
            if (resultado == null)
                return NotFound("Municipio no encontrado");

            return Ok(resultado);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var resultado = _municipioService.Eliminar(id);
            if (!resultado)
                return NotFound("Municipio no encontrado");

            return Ok(new { mensaje = "Municipio eliminado exitosamente" });
        }
    }
}
