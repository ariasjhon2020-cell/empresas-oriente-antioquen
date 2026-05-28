using Microsoft.AspNetCore.Mvc;
using Empresa.API.Interfaces;
using Empresa.Entidades;

namespace Empresa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("empresas-por-categoria")]
        public IActionResult ObtenerEmpresasPorCategoria()
        {
            var reporte = _reporteService.ObtenerEmpresasPorCategoria();
            return Ok(reporte);
        }

        [HttpGet("empresas-por-municipio")]
        public IActionResult ObtenerEmpresasPorMunicipio()
        {
            var reporte = _reporteService.ObtenerEmpresasPorMunicipio();
            return Ok(reporte);
        }

        [HttpGet("empresas-por-estado")]
        public IActionResult ObtenerEmpresasPorEstado()
        {
            var reporte = _reporteService.ObtenerEmpresasPorEstado();
            return Ok(reporte);
        }

        [HttpGet("empresas-recientes")]
        public IActionResult ObtenerEmpresasRecientes([FromQuery] int dias = 30)
        {
            var empresas = _reporteService.ObtenerEmpresasRecientes(dias);
            return Ok(empresas);
        }

        [HttpPost]
        public IActionResult Agregar(Reporte reporte)
        {
            if (string.IsNullOrEmpty(reporte.Tipo) || string.IsNullOrEmpty(reporte.Datos))
                return BadRequest("Tipo y datos son requeridos");

            var resultado = _reporteService.Agregar(reporte);
            return Ok(resultado);
        }

        [HttpGet("usuario/{usuarioId:int}")]
        public IActionResult ObtenerPorUsuario(int usuarioId)
        {
            var reportes = _reporteService.ObtenerPorUsuario(usuarioId);
            return Ok(reportes);
        }
    }
}
