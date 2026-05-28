using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Entidades
{
    public class Cliente : Usuario
    {
        public string Direccion { get; set; } = string.Empty;

        public Cliente()
        {
            Rol = "Cliente";
        }
    }
}