using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades = Empresa.Entidades;
using Empresa.Datos.Models;

namespace Empresa.Datos.Repositories
{
    public class ReporteRepository
    {
        private readonly DataStore _dataStore;

        public ReporteRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Entidades.Reporte> ObtenerPorUsuario(int usuarioId)
        {
            return _dataStore.Reportes
                .Where(r => r.UsuarioGeneroId == usuarioId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public Entidades.Reporte Agregar(Entidades.Reporte reporte)
        {
            reporte.IdReporte = _dataStore.Reportes.Count + 1;
            reporte.CreatedAt = DateTime.Now;
            _dataStore.Reportes.Add(reporte);
            return reporte;
        }

        public Dictionary<string, int> ObtenerEmpresasPorCategoria()
        {
            var resultado = new Dictionary<string, int>();
            foreach (var categoria in _dataStore.Categorias)
            {
                var count = _dataStore.Empresas.Count(e => e.CategoriaId == categoria.IdCategoria);
                resultado[categoria.NombreCategoria] = count;
            }
            return resultado;
        }

        public Dictionary<string, int> ObtenerEmpresasPorMunicipio()
        {
            var resultado = new Dictionary<string, int>();
            foreach (var municipio in _dataStore.Municipios)
            {
                var count = _dataStore.Empresas.Count(e => e.MunicipioId == municipio.IdMunicipio);
                resultado[municipio.Nombre] = count;
            }
            return resultado;
        }

        public Dictionary<string, int> ObtenerEmpresasPorEstado()
        {
            return _dataStore.Empresas
                .GroupBy(e => e.Estado)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public List<Entidades.Empresa> ObtenerEmpresasRecientes(int dias)
        {
            var fechaLimite = DateTime.Now.AddDays(-dias);
            return _dataStore.Empresas
                .Where(e => e.CreatedAt >= fechaLimite)
                .OrderByDescending(e => e.CreatedAt)
                .ToList();
        }
    }
}
