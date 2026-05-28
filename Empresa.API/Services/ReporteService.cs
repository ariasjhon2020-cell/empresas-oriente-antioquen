using Entidades = Empresa.Entidades;
using Empresa.API.Interfaces;
using Empresa.Datos.Repositories;
using System.Text.Json;

namespace Empresa.API.Services
{
    public class ReporteService : IReporteService
    {
        private readonly ReporteRepository _reporteRepository;

        public ReporteService(ReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }

        public Dictionary<string, int> ObtenerEmpresasPorCategoria()
        {
            return _reporteRepository.ObtenerEmpresasPorCategoria();
        }

        public Dictionary<string, int> ObtenerEmpresasPorMunicipio()
        {
            return _reporteRepository.ObtenerEmpresasPorMunicipio();
        }

        public Dictionary<string, int> ObtenerEmpresasPorEstado()
        {
            return _reporteRepository.ObtenerEmpresasPorEstado();
        }

        public List<Entidades.Empresa> ObtenerEmpresasRecientes(int dias)
        {
            return _reporteRepository.ObtenerEmpresasRecientes(dias);
        }

        public Entidades.Reporte Agregar(Entidades.Reporte reporte)
        {
            return _reporteRepository.Agregar(reporte);
        }

        public List<Entidades.Reporte> ObtenerPorUsuario(int usuarioId)
        {
            return _reporteRepository.ObtenerPorUsuario(usuarioId);
        }
    }
}
