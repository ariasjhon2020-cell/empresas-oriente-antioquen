const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken, authorizeRoles } = require('../middleware/auth');

// Generar reporte de empresas por categoría
router.get('/empresas-por-categoria', authenticateToken, (req, res) => {
  const query = `
    SELECT c.nombre as categoria, COUNT(e.id) as total_empresas
    FROM categorias c
    LEFT JOIN empresas e ON c.id = e.categoria_id
    GROUP BY c.id, c.nombre
    ORDER BY total_empresas DESC
  `;

  db.all(query, [], (err, resultados) => {
    if (err) {
      return res.status(500).json({ error: 'Error al generar reporte' });
    }
    res.json(resultados);
  });
});

// Generar reporte de empresas por municipio
router.get('/empresas-por-municipio', authenticateToken, (req, res) => {
  const query = `
    SELECT m.nombre as municipio, COUNT(e.id) as total_empresas
    FROM municipios m
    LEFT JOIN empresas e ON m.id = e.municipio_id
    GROUP BY m.id, m.nombre
    ORDER BY total_empresas DESC
  `;

  db.all(query, [], (err, resultados) => {
    if (err) {
      return res.status(500).json({ error: 'Error al generar reporte' });
    }
    res.json(resultados);
  });
});

// Generar reporte de empresas por estado
router.get('/empresas-por-estado', authenticateToken, (req, res) => {
  const query = `
    SELECT estado, COUNT(*) as total
    FROM empresas
    GROUP BY estado
  `;

  db.all(query, [], (err, resultados) => {
    if (err) {
      return res.status(500).json({ error: 'Error al generar reporte' });
    }
    res.json(resultados);
  });
});

// Generar reporte de empresas recientes
router.get('/empresas-recientes', authenticateToken, (req, res) => {
  const { dias = 30 } = req.query;

  const query = `
    SELECT e.*, c.nombre as categoria_nombre, m.nombre as municipio_nombre
    FROM empresas e
    LEFT JOIN categorias c ON e.categoria_id = c.id
    LEFT JOIN municipios m ON e.municipio_id = m.id
    WHERE e.created_at >= datetime('now', '-' || ? || ' days')
    ORDER BY e.created_at DESC
  `;

  db.all(query, [dias], (err, resultados) => {
    if (err) {
      return res.status(500).json({ error: 'Error al generar reporte' });
    }
    res.json(resultados);
  });
});

// Guardar reporte personalizado
router.post('/', authenticateToken, (req, res) => {
  const { tipo, datos } = req.body;

  if (!tipo || !datos) {
    return res.status(400).json({ error: 'Tipo y datos son requeridos' });
  }

  db.run(
    'INSERT INTO reportes (tipo, datos, usuario_genero_id) VALUES (?, ?, ?)',
    [tipo, JSON.stringify(datos), req.user.id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al guardar reporte' });
      }
      res.status(201).json({
        message: 'Reporte guardado exitosamente',
        reporte: { id: this.lastID, tipo }
      });
    }
  );
});

// Obtener reportes guardados por usuario
router.get('/guardados', authenticateToken, (req, res) => {
  db.all(
    'SELECT * FROM reportes WHERE usuario_genero_id = ? ORDER BY created_at DESC',
    [req.user.id],
    (err, reportes) => {
      if (err) {
        return res.status(500).json({ error: 'Error al obtener reportes' });
      }
      res.json(reportes);
    }
  );
});

module.exports = router;
