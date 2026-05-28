using Microsoft.AspNetCore.Mvc;
using Empresa.API.Interfaces;
using Entidades = Empresa.Entidades;

namespace Empresa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _empresaService;

        public EmpresaController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        [HttpGet]
        public IActionResult ObtenerTodas()
        {
            var empresas = _empresaService.ObtenerTodas();
            return Ok(empresas);
        }

        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var empresa = _empresaService.ObtenerPorId(id);
            if (empresa == null)
                return NotFound("Empresa no encontrada");

            return Ok(empresa);
        }

        [HttpGet("categoria/{categoriaId:int}")]
        public IActionResult ObtenerPorCategoria(int categoriaId)
        {
            var empresas = _empresaService.ObtenerPorCategoria(categoriaId);
            return Ok(empresas);
        }

        [HttpGet("municipio/{municipioId:int}")]
        public IActionResult ObtenerPorMunicipio(int municipioId)
        {
            var empresas = _empresaService.ObtenerPorMunicipio(municipioId);
            return Ok(empresas);
        }

        [HttpGet("estado/{estado}")]
        public IActionResult ObtenerPorEstado(string estado)
        {
            var empresas = _empresaService.ObtenerPorEstado(estado);
            return Ok(empresas);
        }

        [HttpGet("buscar")]
        public IActionResult Buscar([FromQuery] string termino)
        {
            if (string.IsNullOrEmpty(termino))
                return BadRequest("El término de búsqueda es requerido");

            var empresas = _empresaService.Buscar(termino);
            return Ok(empresas);
        }

        [HttpGet("cercanas")]
        public IActionResult ObtenerCercanas(
            [FromQuery] double latitud,
            [FromQuery] double longitud,
            [FromQuery] double radioKm = 10)
        {
            if (latitud == 0 || longitud == 0)
                return BadRequest("Latitud y longitud son requeridos");

            var empresas = _empresaService.ObtenerEmpresasCercanas(latitud, longitud, radioKm);
            return Ok(empresas);
        }

        [HttpPost]
        public IActionResult Agregar(Entidades.Empresa empresa)
        {
            if (string.IsNullOrEmpty(empresa.Nombre) || empresa.CategoriaId == 0 || empresa.MunicipioId == 0)
                return BadRequest("Nombre, categoría y municipio son requeridos");

            var resultado = _empresaService.Agregar(empresa);
            return Ok(resultado);
        }

        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, Entidades.Empresa empresa)
        {
            var resultado = _empresaService.Actualizar(id, empresa);
            if (resultado == null)
                return NotFound("Empresa no encontrada");

            return Ok(resultado);
        }

        [HttpPut("{id:int}/validar")]
        public IActionResult Validar(int id, [FromBody] ValidacionRequest request)
        {
            var resultado = _empresaService.ValidarEmpresa(id, request.Estado);
            return Ok(new { mensaje = resultado });
        }

        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            var resultado = _empresaService.Eliminar(id);
            if (!resultado)
                return NotFound("Empresa no encontrada");

            return Ok(new { mensaje = "Empresa eliminada exitosamente" });
        }
    }

    public class ValidacionRequest
    {
        public string Estado { get; set; } = string.Empty;
    }
}
