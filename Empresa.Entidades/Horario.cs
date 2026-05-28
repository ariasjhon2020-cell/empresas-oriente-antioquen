using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class Horario
    {
        public int IdHorario { get; set; }

        public int EmpresaId { get; set; }

        public string DiaSemana { get; set; } = string.Empty; // lunes, martes, etc.

        public string HoraApertura { get; set; } = string.Empty;

        public string HoraCierre { get; set; } = string.Empty;

        public bool Cerrado { get; set; } = false;

        // Propiedad de navegación
        public Empresa? Empresa { get; set; }
    }
}
