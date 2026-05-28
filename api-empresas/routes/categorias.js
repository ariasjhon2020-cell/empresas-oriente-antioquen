const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken, authorizeRoles } = require('../middleware/auth');

// Obtener todas las categorías
router.get('/', (req, res) => {
  db.all('SELECT * FROM categorias ORDER BY nombre', [], (err, categorias) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener categorías' });
    }
    res.json(categorias);
  });
});

// Obtener una categoría por ID
router.get('/:id', (req, res) => {
  const { id } = req.params;
  db.get('SELECT * FROM categorias WHERE id = ?', [id], (err, categoria) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener categoría' });
    }
    if (!categoria) {
      return res.status(404).json({ error: 'Categoría no encontrada' });
    }
    res.json(categoria);
  });
});

// Crear nueva categoría (solo administradores)
router.post('/', authenticateToken, authorizeRoles('director_general', 'administrador_principal', 'coordinador_informacion'), (req, res) => {
  const { nombre, descripcion } = req.body;

  if (!nombre) {
    return res.status(400).json({ error: 'Nombre es requerido' });
  }

  db.run('INSERT INTO categorias (nombre, descripcion) VALUES (?, ?)',
    [nombre, descripcion],
    function(err) {
      if (err) {
        if (err.message.includes('UNIQUE constraint')) {
          return res.status(400).json({ error: 'La categoría ya existe' });
        }
        return res.status(500).json({ error: 'Error al crear categoría' });
      }
      res.status(201).json({
        message: 'Categoría creada exitosamente',
        categoria: { id: this.lastID, nombre }
      });
    }
  );
});

// Actualizar categoría
router.put('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal', 'coordinador_informacion'), (req, res) => {
  const { id } = req.params;
  const { nombre, descripcion } = req.body;

  db.run('UPDATE categorias SET nombre = ?, descripcion = ? WHERE id = ?',
    [nombre, descripcion, id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al actualizar categoría' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Categoría no encontrada' });
      }
      res.json({ message: 'Categoría actualizada exitosamente' });
    }
  );
});

// Eliminar categoría
router.delete('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal'), (req, res) => {
  const { id } = req.params;

  db.run('DELETE FROM categorias WHERE id = ?', [id], function(err) {
    if (err) {
      return res.status(500).json({ error: 'Error al eliminar categoría' });
    }
    if (this.changes === 0) {
      return res.status(404).json({ error: 'Categoría no encontrada' });
    }
    res.json({ message: 'Categoría eliminada exitosamente' });
  });
});

module.exports = router;
