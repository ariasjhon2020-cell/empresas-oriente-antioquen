using Empresa.Entidades;

namespace Empresa.API.Interfaces
{
    public interface IMunicipioService
    {
        List<Municipio> ObtenerTodos();
        Municipio? ObtenerPorId(int id);
        Municipio? ObtenerPorNombre(string nombre);
        Municipio Agregar(Municipio municipio);
        Municipio? Actualizar(int id, Municipio municipio);
        bool Eliminar(int id);
    }
}
