using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades = Empresa.Entidades;
using Empresa.Datos.Models;

namespace Empresa.Datos.Repositories
{
    public class EmpresaRepository
    {
        private readonly DataStore _dataStore;

        public EmpresaRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Entidades.Empresa> ObtenerTodas()
        {
            return _dataStore.Empresas;
        }

        public Entidades.Empresa? ObtenerPorId(int id)
        {
            return _dataStore.Empresas.FirstOrDefault(e => e.IdEmpresa == id);
        }

        public List<Entidades.Empresa> ObtenerPorCategoria(int categoriaId)
        {
            return _dataStore.Empresas.Where(e => e.CategoriaId == categoriaId).ToList();
        }

        public List<Entidades.Empresa> ObtenerPorMunicipio(int municipioId)
        {
            return _dataStore.Empresas.Where(e => e.MunicipioId == municipioId).ToList();
        }

        public List<Entidades.Empresa> ObtenerPorEstado(string estado)
        {
            return _dataStore.Empresas.Where(e => e.Estado == estado).ToList();
        }

        public List<Entidades.Empresa> Buscar(string termino)
        {
            return _dataStore.Empresas
                .Where(e => e.Nombre.Contains(termino) || e.Descripcion.Contains(termino))
                .ToList();
        }

        public Entidades.Empresa Agregar(Entidades.Empresa empresa)
        {
            empresa.IdEmpresa = _dataStore.Empresas.Count + 1;
            empresa.CreatedAt = DateTime.Now;
            empresa.UpdatedAt = DateTime.Now;
            _dataStore.Empresas.Add(empresa);
            return empresa;
        }

        public Entidades.Empresa? Actualizar(int id, Entidades.Empresa empresaActualizada)
        {
            var empresa = ObtenerPorId(id);
            if (empresa == null) return null;

            empresa.Nombre = empresaActualizada.Nombre;
            empresa.Nit = empresaActualizada.Nit;
            empresa.CategoriaId = empresaActualizada.CategoriaId;
            empresa.MunicipioId = empresaActualizada.MunicipioId;
            empresa.Direccion = empresaActualizada.Direccion;
            empresa.Telefono = empresaActualizada.Telefono;
            empresa.Email = empresaActualizada.Email;
            empresa.SitioWeb = empresaActualizada.SitioWeb;
            empresa.Descripcion = empresaActualizada.Descripcion;
            empresa.Latitud = empresaActualizada.Latitud;
            empresa.Longitud = empresaActualizada.Longitud;
            empresa.Estado = empresaActualizada.Estado;
            empresa.UpdatedAt = DateTime.Now;

            return empresa;
        }

        public bool Eliminar(int id)
        {
            var empresa = ObtenerPorId(id);
            if (empresa == null) return false;

            _dataStore.Empresas.Remove(empresa);
            return true;
        }

        public List<Entidades.Empresa> ObtenerEmpresasCercanas(double latitud, double longitud, double radioKm)
        {
            return _dataStore.Empresas
                .Where(e => e.Latitud != 0 && e.Longitud != 0 && e.Estado == "aprobado")
                .Where(e => CalcularDistancia(latitud, longitud, e.Latitud, e.Longitud) <= radioKm)
                .OrderBy(e => CalcularDistancia(latitud, longitud, e.Latitud, e.Longitud))
                .ToList();
        }

        private double CalcularDistancia(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Radio de la Tierra en km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double angle)
        {
            return angle * Math.PI / 180.0;
        }
    }
}
