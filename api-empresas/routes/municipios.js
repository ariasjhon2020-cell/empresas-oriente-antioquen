const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken, authorizeRoles } = require('../middleware/auth');

// Obtener todos los municipios
router.get('/', (req, res) => {
  db.all('SELECT * FROM municipios ORDER BY nombre', [], (err, municipios) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener municipios' });
    }
    res.json(municipios);
  });
});

// Obtener un municipio por ID
router.get('/:id', (req, res) => {
  const { id } = req.params;
  db.get('SELECT * FROM municipios WHERE id = ?', [id], (err, municipio) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener municipio' });
    }
    if (!municipio) {
      return res.status(404).json({ error: 'Municipio no encontrado' });
    }
    res.json(municipio);
  });
});

// Crear nuevo municipio (solo administradores)
router.post('/', authenticateToken, authorizeRoles('director_general', 'administrador_principal', 'coordinador_informacion'), (req, res) => {
  const { nombre } = req.body;

  if (!nombre) {
    return res.status(400).json({ error: 'Nombre es requerido' });
  }

  db.run('INSERT INTO municipios (nombre) VALUES (?)',
    [nombre],
    function(err) {
      if (err) {
        if (err.message.includes('UNIQUE constraint')) {
          return res.status(400).json({ error: 'El municipio ya existe' });
        }
        return res.status(500).json({ error: 'Error al crear municipio' });
      }
      res.status(201).json({
        message: 'Municipio creado exitosamente',
        municipio: { id: this.lastID, nombre }
      });
    }
  );
});

// Actualizar municipio
router.put('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal', 'coordinador_informacion'), (req, res) => {
  const { id } = req.params;
  const { nombre } = req.body;

  db.run('UPDATE municipios SET nombre = ? WHERE id = ?',
    [nombre, id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al actualizar municipio' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Municipio no encontrado' });
      }
      res.json({ message: 'Municipio actualizado exitosamente' });
    }
  );
});

// Eliminar municipio
router.delete('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal'), (req, res) => {
  const { id } = req.params;

  db.run('DELETE FROM municipios WHERE id = ?', [id], function(err) {
    if (err) {
      return res.status(500).json({ error: 'Error al eliminar municipio' });
    }
    if (this.changes === 0) {
      return res.status(404).json({ error: 'Municipio no encontrado' });
    }
    res.json({ message: 'Municipio eliminado exitosamente' });
  });
});

module.exports = router;
