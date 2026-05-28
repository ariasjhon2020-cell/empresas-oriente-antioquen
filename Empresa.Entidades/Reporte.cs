using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class Reporte
    {
        public int IdReporte { get; set; }

        public string Tipo { get; set; } = string.Empty; // empresas_por_categoria, empresas_por_municipio, etc.

        public string Datos { get; set; } = string.Empty; // JSON con los datos del reporte

        public int UsuarioGeneroId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Propiedad de navegación
        public Usuario? UsuarioGenero { get; set; }
    }
}
