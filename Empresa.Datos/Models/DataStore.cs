using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades = Empresa.Entidades;

namespace Empresa.Datos.Models
{
    public class DataStore
    {
        // Entidades del sistema de empresas
        public List<Entidades.Usuario> Usuarios { get; set; }
        public List<Entidades.Categoria> Categorias { get; set; }
        public List<Entidades.Empresa> Empresas { get; set; }
        public List<Entidades.Municipio> Municipios { get; set; }
        public List<Entidades.Horario> Horarios { get; set; }
        public List<Entidades.Notificacion> Notificaciones { get; set; }
        public List<Entidades.Reporte> Reportes { get; set; }
        public List<Entidades.RedSocial> RedesSociales { get; set; }
        public List<Entidades.ImagenEmpresarial> ImagenesEmpresariales { get; set; }

        public DataStore()
        {
            Usuarios = new List<Entidades.Usuario>();
            Categorias = new List<Entidades.Categoria>();
            Empresas = new List<Entidades.Empresa>();
            Municipios = new List<Entidades.Municipio>();
            Horarios = new List<Entidades.Horario>();
            Notificaciones = new List<Entidades.Notificacion>();
            Reportes = new List<Entidades.Reporte>();
            RedesSociales = new List<Entidades.RedSocial>();
            ImagenesEmpresariales = new List<Entidades.ImagenEmpresarial>();

            // Inicializar datos por defecto
            InicializarDatosPorDefecto();
        }

        private void InicializarDatosPorDefecto()
        {
            // Categorías empresariales del Oriente Antioqueño
            var categoriasEmpresariales = new List<string>
            {
                "Turismo",
                "Comercio",
                "Gastronomía",
                "Tecnología",
                "Transporte",
                "Manufactura",
                "Servicios",
                "Salud",
                "Educación",
                "Construcción"
            };

            foreach (var cat in categoriasEmpresariales)
            {
                Categorias.Add(new Entidades.Categoria { NombreCategoria = cat });
            }

            // Municipios del Oriente Antioqueño
            var municipiosOriente = new List<string>
            {
                "Rionegro",
                "Marinilla",
                "Guarne",
                "La Ceja",
                "El Retiro",
                "El Carmen de Viboral",
                "Envigado",
                "Sabaneta",
                "Itagüí",
                "Medellín"
            };

            foreach (var mun in municipiosOriente)
            {
                Municipios.Add(new Entidades.Municipio { Nombre = mun });
            }

            // Usuario administrador por defecto
            var admin = new Entidades.Administrador
            {
                Nombre = "Administrador Principal",
                Correo = "admin@empresa.com",
                Telefono = "3001234567",
                Contrasena = "admin123",
                Rol = "DirectorGeneral"
            };
            Usuarios.Add(admin);
        }
    }
}