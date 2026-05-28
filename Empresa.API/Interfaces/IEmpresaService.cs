using Entidades = Empresa.Entidades;

namespace Empresa.API.Interfaces
{
    public interface IEmpresaService
    {
        List<Entidades.Empresa> ObtenerTodas();
        Entidades.Empresa? ObtenerPorId(int id);
        List<Entidades.Empresa> ObtenerPorCategoria(int categoriaId);
        List<Entidades.Empresa> ObtenerPorMunicipio(int municipioId);
        List<Entidades.Empresa> ObtenerPorEstado(string estado);
        List<Entidades.Empresa> Buscar(string termino);
        Entidades.Empresa Agregar(Entidades.Empresa empresa);
        Entidades.Empresa? Actualizar(int id, Entidades.Empresa empresa);
        bool Eliminar(int id);
        List<Entidades.Empresa> ObtenerEmpresasCercanas(double latitud, double longitud, double radioKm);
        string ValidarEmpresa(int id, string estado);
    }
}
