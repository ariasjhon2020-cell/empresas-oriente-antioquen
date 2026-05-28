using Empresa.Entidades;

namespace Empresa.Entidades.Factories
{
    public static class UsuarioFactory
    {
        public static Usuario CrearUsuario(
            string rol,
            int idUsuario,
            string nombre,
            string correo,
            string telefono,
            string contrasena,
            string direccion = "")
        {
            rol = rol.ToLower().Replace(" ", "").Replace("_", "");

            // Roles del sistema según el documento Word
            if (rol == "cliente" || rol == "usuariovisitante" || rol == "clientepotencial" || 
                rol == "emprendedor" || rol == "inversionista")
            {
                return new Cliente
                {
                    IdUsuario = idUsuario,
                    Nombre = nombre,
                    Correo = correo,
                    Telefono = telefono,
                    Contrasena = contrasena,
                    Direccion = direccion,
                    Rol = rol
                };
            }

            // Roles administrativos
            if (rol == "administrador" || rol == "directorgeneral" || rol == "administradorprincipal" ||
                rol == "administradorempresas" || rol == "coordinadorinformacion" || 
                rol == "coordinadorgeolocalizacion" || rol == "soportetecnico" ||
                rol == "empresaregistrada" || rol == "administradorempresa" || 
                rol == "empleadoautorizado" || rol == "entidadgubernamental" || 
                rol == "camaracomercio")
            {
                return new Administrador
                {
                    IdUsuario = idUsuario,
                    Nombre = nombre,
                    Correo = correo,
                    Telefono = telefono,
                    Contrasena = contrasena,
                    Rol = rol
                };
            }

            throw new Exception($"Rol inválido: {rol}. Roles válidos: Cliente, UsuarioVisitante, ClientePotencial, Emprendedor, Inversionista, DirectorGeneral, AdministradorPrincipal, AdministradorEmpresas, CoordinadorInformacion, CoordinadorGeolocalizacion, SoporteTecnico, EmpresaRegistrada, AdministradorEmpresa, EmpleadoAutorizado, EntidadGubernamental, CamaraComercio");
        }
    }
}