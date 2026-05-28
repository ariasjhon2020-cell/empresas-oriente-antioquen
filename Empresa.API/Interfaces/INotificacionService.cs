using Empresa.Entidades;

namespace Empresa.API.Interfaces
{
    public interface INotificacionService
    {
        List<Notificacion> ObtenerPorUsuario(int usuarioId);
        Notificacion Agregar(Notificacion notificacion);
        Notificacion? MarcarComoLeida(int id);
        bool MarcarTodasComoLeidas(int usuarioId);
    }
}
