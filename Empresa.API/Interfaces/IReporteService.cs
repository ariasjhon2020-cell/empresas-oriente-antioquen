using Entidades = Empresa.Entidades;

namespace Empresa.API.Interfaces
{
    public interface IReporteService
    {
        Dictionary<string, int> ObtenerEmpresasPorCategoria();
        Dictionary<string, int> ObtenerEmpresasPorMunicipio();
        Dictionary<string, int> ObtenerEmpresasPorEstado();
        List<Entidades.Empresa> ObtenerEmpresasRecientes(int dias);
        Entidades.Reporte Agregar(Entidades.Reporte reporte);
        List<Entidades.Reporte> ObtenerPorUsuario(int usuarioId);
    }
}
