using Empresa.Entidades;
using Empresa.API.Interfaces;
using Empresa.Datos.Repositories;

namespace Empresa.API.Services
{
    public class MunicipioService : IMunicipioService
    {
        private readonly MunicipioRepository _municipioRepository;

        public MunicipioService(MunicipioRepository municipioRepository)
        {
            _municipioRepository = municipioRepository;
        }

        public List<Municipio> ObtenerTodos()
        {
            return _municipioRepository.ObtenerTodos();
        }

        public Municipio? ObtenerPorId(int id)
        {
            return _municipioRepository.ObtenerPorId(id);
        }

        public Municipio? ObtenerPorNombre(string nombre)
        {
            return _municipioRepository.ObtenerPorNombre(nombre);
        }

        public Municipio Agregar(Municipio municipio)
        {
            return _municipioRepository.Agregar(municipio);
        }

        public Municipio? Actualizar(int id, Municipio municipio)
        {
            return _municipioRepository.Actualizar(id, municipio);
        }

        public bool Eliminar(int id)
        {
            return _municipioRepository.Eliminar(id);
        }
    }
}
