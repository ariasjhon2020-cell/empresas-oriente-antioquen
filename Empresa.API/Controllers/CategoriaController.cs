using Microsoft.AspNetCore.Mvc;
using Empresa.API.Interfaces;
using Empresa.Entidades;

namespace Empresa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.ObtenerCategorias());

        [HttpPost]
        public IActionResult Post(Categoria categoria)
        {
            return Ok(_service.AgregarCategoria(categoria));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok(_service.EliminarCategoria(id));
        }
    }
}