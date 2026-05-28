using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Empresa.Entidades
{
    [JsonPolymorphic(
    TypeDiscriminatorPropertyName = "tipo")]

    [JsonDerivedType(
    typeof(Cliente),
    "Cliente")]

    [JsonDerivedType(
    typeof(Administrador),
    "Administrador")]

    public abstract class Usuario
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string Contrasena { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public int? EmpresaId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación
        public Empresa? Empresa { get; set; }

        public List<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();

        public List<Reporte> ReportesGenerados { get; set; } = new List<Reporte>();
    }

    // Roles del sistema según el documento Word
    public enum RolesUsuario
    {
        DirectorGeneral,
        AdministradorPrincipal,
        AdministradorEmpresas,
        CoordinadorInformacion,
        CoordinadorGeolocalizacion,
        SoporteTecnico,
        EmpresaRegistrada,
        AdministradorEmpresa,
        EmpleadoAutorizado,
        UsuarioVisitante,
        ClientePotencial,
        EntidadGubernamental,
        CamaraComercio,
        Emprendedor,
        Inversionista
    }
}