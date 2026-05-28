const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken } = require('../middleware/auth');

// Obtener notificaciones del usuario
router.get('/', authenticateToken, (req, res) => {
  db.all(
    'SELECT * FROM notificaciones WHERE usuario_id = ? ORDER BY created_at DESC',
    [req.user.id],
    (err, notificaciones) => {
      if (err) {
        return res.status(500).json({ error: 'Error al obtener notificaciones' });
      }
      res.json(notificaciones);
    }
  );
});

// Marcar notificación como leída
router.put('/:id/leer', authenticateToken, (req, res) => {
  const { id } = req.params;

  db.run(
    'UPDATE notificaciones SET leida = 1 WHERE id = ? AND usuario_id = ?',
    [id, req.user.id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al marcar notificación' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Notificación no encontrada' });
      }
      res.json({ message: 'Notificación marcada como leída' });
    }
  );
});

// Marcar todas las notificaciones como leídas
router.put('/marcar-todas-leidas', authenticateToken, (req, res) => {
  db.run(
    'UPDATE notificaciones SET leida = 1 WHERE usuario_id = ?',
    [req.user.id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al marcar notificaciones' });
      }
      res.json({ message: 'Todas las notificaciones marcadas como leídas' });
    }
  );
});

// Crear notificación (para uso interno del sistema)
router.post('/', authenticateToken, (req, res) => {
  const { usuario_id, titulo, mensaje } = req.body;

  if (!usuario_id || !titulo || !mensaje) {
    return res.status(400).json({ error: 'Usuario, título y mensaje son requeridos' });
  }

  db.run(
    'INSERT INTO notificaciones (usuario_id, titulo, mensaje) VALUES (?, ?, ?)',
    [usuario_id, titulo, mensaje],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al crear notificación' });
      }
      res.status(201).json({
        message: 'Notificación creada exitosamente',
        notificacion: { id: this.lastID }
      });
    }
  );
});

module.exports = router;
