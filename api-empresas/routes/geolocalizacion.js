const express = require('express');
const router = express.Router();
const db = require('../database');

// Obtener empresas cercanas a una ubicación
router.get('/cercanas', (req, res) => {
  const { lat, lng, radio_km = 10 } = req.query;

  if (!lat || !lng) {
    return res.status(400).json({ error: 'Latitud y longitud son requeridos' });
  }

  const latitud = parseFloat(lat);
  const longitud = parseFloat(lng);
  const radio = parseFloat(radio_km);

  // Fórmula de Haversine para calcular distancia
  const query = `
    SELECT e.*, 
           c.nombre as categoria_nombre, 
           m.nombre as municipio_nombre,
           (6371 * acos(
             cos(radians(?)) * cos(radians(e.latitud)) * 
             cos(radians(e.longitud) - radians(?)) + 
             sin(radians(?)) * sin(radians(e.latitud))
           )) as distancia
    FROM empresas e
    LEFT JOIN categorias c ON e.categoria_id = c.id
    LEFT JOIN municipios m ON e.municipio_id = m.id
    WHERE e.latitud IS NOT NULL 
      AND e.longitud IS NOT NULL
      AND e.estado = 'aprobado'
    HAVING distancia <= ?
    ORDER BY distancia ASC
  `;

  db.all(query, [latitud, longitud, latitud, radio], (err, empresas) => {
    if (err) {
      return res.status(500).json({ error: 'Error al buscar empresas cercanas' });
    }
    res.json(empresas);
  });
});

// Obtener empresas por municipio con coordenadas
router.get('/municipio/:municipio_id', (req, res) => {
  const { municipio_id } = req.params;

  const query = `
    SELECT e.*, 
           c.nombre as categoria_nombre, 
           m.nombre as municipio_nombre
    FROM empresas e
    LEFT JOIN categorias c ON e.categoria_id = c.id
    LEFT JOIN municipios m ON e.municipio_id = m.id
    WHERE e.municipio_id = ? 
      AND e.latitud IS NOT NULL 
      AND e.longitud IS NOT NULL
      AND e.estado = 'aprobado'
    ORDER BY e.nombre ASC
  `;

  db.all(query, [municipio_id], (err, empresas) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener empresas del municipio' });
    }
    res.json(empresas);
  });
});

// Obtener mapa de empresas (para visualización en mapa)
router.get('/mapa', (req, res) => {
  const { categoria, municipio } = req.query;

  let query = `
    SELECT e.id, e.nombre, e.latitud, e.longitud, e.direccion, 
           c.nombre as categoria, m.nombre as municipio
    FROM empresas e
    LEFT JOIN categorias c ON e.categoria_id = c.id
    LEFT JOIN municipios m ON e.municipio_id = m.id
    WHERE e.latitud IS NOT NULL 
      AND e.longitud IS NOT NULL
      AND e.estado = 'aprobado'
  `;
  const params = [];

  if (categoria) {
    query += ' AND e.categoria_id = ?';
    params.push(categoria);
  }

  if (municipio) {
    query += ' AND e.municipio_id = ?';
    params.push(municipio);
  }

  db.all(query, params, (err, empresas) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener mapa de empresas' });
    }
    res.json(empresas);
  });
});

module.exports = router;
