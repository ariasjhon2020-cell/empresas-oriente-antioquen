using Empresa.API.Interfaces;
using Empresa.Datos.Repositories;
using Empresa.Entidades;

namespace Empresa.API.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly CategoriaRepository _repo;

        public CategoriaService(CategoriaRepository repo)
        {
            _repo = repo;
        }

        public List<Categoria> ObtenerCategorias()
            => _repo.ObtenerCategorias();

        public Categoria? ObtenerPorId(int id)
            => _repo.ObtenerCategoriaPorId(id);

        public Categoria AgregarCategoria(Categoria categoria)
        {
            int nuevoId = ObtenerCategorias().Any() ? ObtenerCategorias().Max(c => c.IdCategoria) + 1 : 1;
            categoria.IdCategoria = nuevoId;
            _repo.AgregarCategoria(categoria);
            return categoria;
        }

        public string EliminarCategoria(int id)
        {
            _repo.EliminarCategoria(id);
            return "Categoria eliminada";
        }
    }
}