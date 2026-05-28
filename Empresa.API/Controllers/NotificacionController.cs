using Microsoft.AspNetCore.Mvc;
using Empresa.API.Interfaces;
using Empresa.Entidades;

namespace Empresa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacionService _notificacionService;

        public NotificacionController(INotificacionService notificacionService)
        {
            _notificacionService = notificacionService;
        }

        [HttpGet("usuario/{usuarioId:int}")]
        public IActionResult ObtenerPorUsuario(int usuarioId)
        {
            var notificaciones = _notificacionService.ObtenerPorUsuario(usuarioId);
            return Ok(notificaciones);
        }

        [HttpPost]
        public IActionResult Agregar(Notificacion notificacion)
        {
            if (notificacion.UsuarioId == 0 || string.IsNullOrEmpty(notificacion.Titulo) || string.IsNullOrEmpty(notificacion.Mensaje))
                return BadRequest("Usuario, título y mensaje son requeridos");

            var resultado = _notificacionService.Agregar(notificacion);
            return Ok(resultado);
        }

        [HttpPut("{id:int}/leer")]
        public IActionResult MarcarComoLeida(int id)
        {
            var resultado = _notificacionService.MarcarComoLeida(id);
            if (resultado == null)
                return NotFound("Notificación no encontrada");

            return Ok(new { mensaje = "Notificación marcada como leída" });
        }

        [HttpPut("usuario/{usuarioId:int}/marcar-todas-leidas")]
        public IActionResult MarcarTodasComoLeidas(int usuarioId)
        {
            var resultado = _notificacionService.MarcarTodasComoLeidas(usuarioId);
            return Ok(new { mensaje = "Todas las notificaciones marcadas como leídas" });
        }
    }
}
