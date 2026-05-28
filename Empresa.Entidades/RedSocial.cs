using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class RedSocial
    {
        public int IdRedSocial { get; set; }

        public int EmpresaId { get; set; }

        public string Plataforma { get; set; } = string.Empty; // facebook, instagram, twitter, etc.

        public string Url { get; set; } = string.Empty;

        // Propiedad de navegación
        public Empresa? Empresa { get; set; }
    }
}
