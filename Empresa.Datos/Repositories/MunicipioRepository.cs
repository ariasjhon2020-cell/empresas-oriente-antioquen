using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Empresa.Entidades;
using Empresa.Datos.Models;

namespace Empresa.Datos.Repositories
{
    public class MunicipioRepository
    {
        private readonly DataStore _dataStore;

        public MunicipioRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Municipio> ObtenerTodos()
        {
            return _dataStore.Municipios;
        }

        public Municipio? ObtenerPorId(int id)
        {
            return _dataStore.Municipios.FirstOrDefault(m => m.IdMunicipio == id);
        }

        public Municipio? ObtenerPorNombre(string nombre)
        {
            return _dataStore.Municipios.FirstOrDefault(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public Municipio Agregar(Municipio municipio)
        {
            municipio.IdMunicipio = _dataStore.Municipios.Count + 1;
            municipio.CreatedAt = DateTime.Now;
            _dataStore.Municipios.Add(municipio);
            return municipio;
        }

        public Municipio? Actualizar(int id, Municipio municipioActualizado)
        {
            var municipio = ObtenerPorId(id);
            if (municipio == null) return null;

            municipio.Nombre = municipioActualizado.Nombre;
            return municipio;
        }

        public bool Eliminar(int id)
        {
            var municipio = ObtenerPorId(id);
            if (municipio == null) return false;

            _dataStore.Municipios.Remove(municipio);
            return true;
        }
    }
}
