using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class Empresa
    {
        public int IdEmpresa { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Nit { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        public int MunicipioId { get; set; }

        public string Direccion { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string SitioWeb { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public double Latitud { get; set; }

        public double Longitud { get; set; }

        public string Estado { get; set; } = "pendiente"; // pendiente, aprobado, rechazado

        public int UsuarioRegistroId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación
        public Categoria? Categoria { get; set; }

        public Municipio? Municipio { get; set; }

        public Usuario? UsuarioRegistro { get; set; }

        public List<Horario> Horarios { get; set; } = new List<Horario>();

        public List<RedSocial> RedesSociales { get; set; } = new List<RedSocial>();

        public List<ImagenEmpresarial> Imagenes { get; set; } = new List<ImagenEmpresarial>();
    }
}
