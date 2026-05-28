using Empresa.Entidades;
using Empresa.API.Interfaces;
using Empresa.Datos.Repositories;

namespace Empresa.API.Services
{
    public class NotificacionService : INotificacionService
    {
        private readonly NotificacionRepository _notificacionRepository;

        public NotificacionService(NotificacionRepository notificacionRepository)
        {
            _notificacionRepository = notificacionRepository;
        }

        public List<Notificacion> ObtenerPorUsuario(int usuarioId)
        {
            return _notificacionRepository.ObtenerPorUsuario(usuarioId);
        }

        public Notificacion Agregar(Notificacion notificacion)
        {
            return _notificacionRepository.Agregar(notificacion);
        }

        public Notificacion? MarcarComoLeida(int id)
        {
            return _notificacionRepository.MarcarComoLeida(id);
        }

        public bool MarcarTodasComoLeidas(int usuarioId)
        {
            return _notificacionRepository.MarcarTodasComoLeidas(usuarioId);
        }
    }
}
