using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class ImagenEmpresarial
    {
        public int IdImagen { get; set; }

        public int EmpresaId { get; set; }

        public string Url { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Propiedad de navegación
        public Empresa? Empresa { get; set; }
    }
}
