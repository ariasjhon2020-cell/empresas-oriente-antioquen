using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class Notificacion
    {
        public int IdNotificacion { get; set; }

        public int UsuarioId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        public bool Leida { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Propiedad de navegación
        public Usuario? Usuario { get; set; }
    }
}
