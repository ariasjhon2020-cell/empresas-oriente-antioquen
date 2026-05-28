using System.Collections.Generic;
using System.Linq;
using Empresa.Datos.Models;
using Empresa.Entidades;

namespace Empresa.Datos.Repositories
{
    public class CategoriaRepository
    {
        private readonly DataStore _dataStore;

        public CategoriaRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Categoria> ObtenerCategorias()
        {
            return _dataStore.Categorias;
        }

        public void AgregarCategoria(Categoria categoria)
        {
            _dataStore.Categorias.Add(categoria);
        }

        public void EliminarCategoria(int id)
        {
            var categoria = _dataStore.Categorias.FirstOrDefault(c => c.IdCategoria == id);

            if (categoria != null)
            {
                _dataStore.Categorias.Remove(categoria);
            }
        }

        public Categoria? ObtenerCategoriaPorId(int id)
        {
            return ObtenerCategorias().FirstOrDefault(c => c.IdCategoria == id);
        }
    }
}