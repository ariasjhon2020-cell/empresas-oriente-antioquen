using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Empresa.Entidades;
using Empresa.Datos.Models;

namespace Empresa.Datos.Repositories
{
    public class NotificacionRepository
    {
        private readonly DataStore _dataStore;

        public NotificacionRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Notificacion> ObtenerPorUsuario(int usuarioId)
        {
            return _dataStore.Notificaciones
                .Where(n => n.UsuarioId == usuarioId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public Notificacion Agregar(Notificacion notificacion)
        {
            notificacion.IdNotificacion = _dataStore.Notificaciones.Count + 1;
            notificacion.CreatedAt = DateTime.Now;
            notificacion.Leida = false;
            _dataStore.Notificaciones.Add(notificacion);
            return notificacion;
        }

        public Notificacion? MarcarComoLeida(int id)
        {
            var notificacion = _dataStore.Notificaciones.FirstOrDefault(n => n.IdNotificacion == id);
            if (notificacion == null) return null;

            notificacion.Leida = true;
            return notificacion;
        }

        public bool MarcarTodasComoLeidas(int usuarioId)
        {
            var notificaciones = ObtenerPorUsuario(usuarioId);
            foreach (var notificacion in notificaciones)
            {
                notificacion.Leida = true;
            }
            return true;
        }
    }
}
