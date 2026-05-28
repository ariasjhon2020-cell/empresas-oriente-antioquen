const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken, authorizeRoles } = require('../middleware/auth');

// Obtener todos los usuarios (solo administradores)
router.get('/', authenticateToken, authorizeRoles('director_general', 'administrador_principal'), (req, res) => {
  db.all('SELECT id, email, nombre, rol, empresa_id, created_at FROM users ORDER BY created_at DESC', 
    [], 
    (err, usuarios) => {
      if (err) {
        return res.status(500).json({ error: 'Error al obtener usuarios' });
      }
      res.json(usuarios);
    }
  );
});

// Obtener un usuario por ID
router.get('/:id', authenticateToken, (req, res) => {
  const { id } = req.params;
  
  // Solo puede ver su propio perfil o si es administrador
  if (req.user.id !== parseInt(id) && 
      !['director_general', 'administrador_principal'].includes(req.user.rol)) {
    return res.status(403).json({ error: 'No tienes permisos para ver este usuario' });
  }

  db.get('SELECT id, email, nombre, rol, empresa_id, created_at FROM users WHERE id = ?', 
    [id], 
    (err, usuario) => {
      if (err) {
        return res.status(500).json({ error: 'Error al obtener usuario' });
      }
      if (!usuario) {
        return res.status(404).json({ error: 'Usuario no encontrado' });
      }
      res.json(usuario);
    }
  );
});

// Actualizar usuario
router.put('/:id', authenticateToken, (req, res) => {
  const { id } = req.params;
  const { nombre, email, rol, empresa_id } = req.body;

  // Solo puede actualizar su propio perfil o si es administrador
  if (req.user.id !== parseInt(id) && 
      !['director_general', 'administrador_principal'].includes(req.user.rol)) {
    return res.status(403).json({ error: 'No tienes permisos para actualizar este usuario' });
  }

  // Si no es administrador, no puede cambiar el rol
  if (!['director_general', 'administrador_principal'].includes(req.user.rol)) {
    delete req.body.rol;
  }

  db.run(
    'UPDATE users SET nombre = ?, email = ?, rol = ?, empresa_id = ?, updated_at = CURRENT_TIMESTAMP WHERE id = ?',
    [nombre, email, rol, empresa_id, id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al actualizar usuario' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Usuario no encontrado' });
      }
      res.json({ message: 'Usuario actualizado exitosamente' });
    }
  );
});

// Eliminar usuario (solo administradores)
router.delete('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal'), (req, res) => {
  const { id } = req.params;

  // No puede eliminarse a sí mismo
  if (req.user.id === parseInt(id)) {
    return res.status(400).json({ error: 'No puedes eliminar tu propio usuario' });
  }

  db.run('DELETE FROM users WHERE id = ?', [id], function(err) {
    if (err) {
      return res.status(500).json({ error: 'Error al eliminar usuario' });
    }
    if (this.changes === 0) {
      return res.status(404).json({ error: 'Usuario no encontrado' });
    }
    res.json({ message: 'Usuario eliminado exitosamente' });
  });
});

module.exports = router;
