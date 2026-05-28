using Entidades = Empresa.Entidades;
using Empresa.API.Interfaces;
using Empresa.Datos.Repositories;

namespace Empresa.API.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly EmpresaRepository _empresaRepository;
        private readonly INotificacionService _notificacionService;

        public EmpresaService(
            EmpresaRepository empresaRepository,
            INotificacionService notificacionService)
        {
            _empresaRepository = empresaRepository;
            _notificacionService = notificacionService;
        }

        public List<Entidades.Empresa> ObtenerTodas()
        {
            return _empresaRepository.ObtenerTodas();
        }

        public Entidades.Empresa? ObtenerPorId(int id)
        {
            return _empresaRepository.ObtenerPorId(id);
        }

        public List<Entidades.Empresa> ObtenerPorCategoria(int categoriaId)
        {
            return _empresaRepository.ObtenerPorCategoria(categoriaId);
        }

        public List<Entidades.Empresa> ObtenerPorMunicipio(int municipioId)
        {
            return _empresaRepository.ObtenerPorMunicipio(municipioId);
        }

        public List<Entidades.Empresa> ObtenerPorEstado(string estado)
        {
            return _empresaRepository.ObtenerPorEstado(estado);
        }

        public List<Entidades.Empresa> Buscar(string termino)
        {
            return _empresaRepository.Buscar(termino);
        }

        public Entidades.Empresa Agregar(Entidades.Empresa empresa)
        {
            var resultado = _empresaRepository.Agregar(empresa);
            
            // Crear notificación para administradores
            var notificacion = new Entidades.Notificacion
            {
                UsuarioId = 1, // ID del administrador principal
                Titulo = "Nueva empresa registrada",
                Mensaje = $"La empresa {empresa.Nombre} ha sido registrada y requiere validación."
            };
            _notificacionService.Agregar(notificacion);

            return resultado;
        }

        public Entidades.Empresa? Actualizar(int id, Entidades.Empresa empresa)
        {
            return _empresaRepository.Actualizar(id, empresa);
        }

        public bool Eliminar(int id)
        {
            return _empresaRepository.Eliminar(id);
        }

        public List<Entidades.Empresa> ObtenerEmpresasCercanas(double latitud, double longitud, double radioKm)
        {
            return _empresaRepository.ObtenerEmpresasCercanas(latitud, longitud, radioKm);
        }

        public string ValidarEmpresa(int id, string estado)
        {
            var empresa = _empresaRepository.ObtenerPorId(id);
            if (empresa == null)
                return "Empresa no encontrada";

            if (estado != "aprobado" && estado != "rechazado")
                return "Estado inválido. Debe ser 'aprobado' o 'rechazado'";

            empresa.Estado = estado;
            _empresaRepository.Actualizar(id, empresa);

            // Crear notificación para el usuario que registró la empresa
            if (empresa.UsuarioRegistroId > 0)
            {
                var notificacion = new Entidades.Notificacion
                {
                    UsuarioId = empresa.UsuarioRegistroId,
                    Titulo = $"Empresa {estado}",
                    Mensaje = $"Tu empresa {empresa.Nombre} ha sido {estado}."
                };
                _notificacionService.Agregar(notificacion);
            }

            return $"Empresa {estado} exitosamente";
        }
    }
}
