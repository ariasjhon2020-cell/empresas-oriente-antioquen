const express = require('express');
const router = express.Router();
const db = require('../database');
const { authenticateToken, authorizeRoles } = require('../middleware/auth');

// Obtener todas las empresas (público)
router.get('/', (req, res) => {
  const { categoria, municipio, estado, search } = req.query;
  
  let query = `
    SELECT e.*, 
           c.nombre as categoria_nombre, 
           m.nombre as municipio_nombre 
    FROM empresas e
    LEFT JOIN categorias c ON e.categoria_id = c.id
    LEFT JOIN municipios m ON e.municipio_id = m.id
    WHERE 1=1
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

  if (estado) {
    query += ' AND e.estado = ?';
    params.push(estado);
  }

  if (search) {
    query += ' AND (e.nombre LIKE ? OR e.descripcion LIKE ?)';
    params.push(`%${search}%`, `%${search}%`);
  }

  query += ' ORDER BY e.created_at DESC';

  db.all(query, params, (err, empresas) => {
    if (err) {
      return res.status(500).json({ error: 'Error al obtener empresas' });
    }
    res.json(empresas);
  });
});

// Obtener una empresa por ID
router.get('/:id', (req, res) => {
  const { id } = req.params;

  db.get(
    `SELECT e.*, 
            c.nombre as categoria_nombre, 
            m.nombre as municipio_nombre 
     FROM empresas e
     LEFT JOIN categorias c ON e.categoria_id = c.id
     LEFT JOIN municipios m ON e.municipio_id = m.id
     WHERE e.id = ?`,
    [id],
    (err, empresa) => {
      if (err) {
        return res.status(500).json({ error: 'Error al obtener empresa' });
      }
      if (!empresa) {
        return res.status(404).json({ error: 'Empresa no encontrada' });
      }

      // Obtener horarios
      db.all('SELECT * FROM horarios WHERE empresa_id = ?', [id], (err, horarios) => {
        if (err) {
          return res.status(500).json({ error: 'Error al obtener horarios' });
        }

        // Obtener redes sociales
        db.all('SELECT * FROM redes_sociales WHERE empresa_id = ?', [id], (err, redes) => {
          if (err) {
            return res.status(500).json({ error: 'Error al obtener redes sociales' });
          }

          // Obtener imágenes
          db.all('SELECT * FROM imagenes WHERE empresa_id = ?', [id], (err, imagenes) => {
            if (err) {
              return res.status(500).json({ error: 'Error al obtener imágenes' });
            }

            res.json({
              ...empresa,
              horarios,
              redes_sociales: redes,
              imagenes
            });
          });
        });
      });
    }
  );
});

// Crear nueva empresa
router.post('/', authenticateToken, (req, res) => {
  const {
    nombre, nit, categoria_id, municipio_id, direccion, telefono,
    email, sitio_web, descripcion, latitud, longitud
  } = req.body;

  if (!nombre || !categoria_id || !municipio_id) {
    return res.status(400).json({ 
      error: 'Nombre, categoría y municipio son requeridos' 
    });
  }

  db.run(
    `INSERT INTO empresas 
     (nombre, nit, categoria_id, municipio_id, direccion, telefono, email, 
      sitio_web, descripcion, latitud, longitud, usuario_registro_id)
     VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`,
    [nombre, nit, categoria_id, municipio_id, direccion, telefono, email,
     sitio_web, descripcion, latitud, longitud, req.user.id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al crear empresa' });
      }

      res.status(201).json({
        message: 'Empresa creada exitosamente',
        empresa: { id: this.lastID, nombre }
      });
    }
  );
});

// Actualizar empresa
router.put('/:id', authenticateToken, (req, res) => {
  const { id } = req.params;
  const {
    nombre, nit, categoria_id, municipio_id, direccion, telefono,
    email, sitio_web, descripcion, latitud, longitud, estado
  } = req.body;

  db.run(
    `UPDATE empresas SET 
     nombre = ?, nit = ?, categoria_id = ?, municipio_id = ?, direccion = ?, 
     telefono = ?, email = ?, sitio_web = ?, descripcion = ?, latitud = ?, 
     longitud = ?, estado = ?, updated_at = CURRENT_TIMESTAMP
     WHERE id = ?`,
    [nombre, nit, categoria_id, municipio_id, direccion, telefono, email,
     sitio_web, descripcion, latitud, longitud, estado, id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al actualizar empresa' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Empresa no encontrada' });
      }
      res.json({ message: 'Empresa actualizada exitosamente' });
    }
  );
});

// Validar empresa (solo administradores)
router.put('/:id/validar', authenticateToken, authorizeRoles('director_general', 'administrador_principal', 'administrador_empresas'), (req, res) => {
  const { id } = req.params;
  const { estado } = req.body;

  if (!estado || !['aprobado', 'rechazado'].includes(estado)) {
    return res.status(400).json({ error: 'Estado inválido' });
  }

  db.run('UPDATE empresas SET estado = ?, updated_at = CURRENT_TIMESTAMP WHERE id = ?',
    [estado, id],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al validar empresa' });
      }
      if (this.changes === 0) {
        return res.status(404).json({ error: 'Empresa no encontrada' });
      }
      res.json({ message: `Empresa ${estado} exitosamente` });
    }
  );
});

// Eliminar empresa
router.delete('/:id', authenticateToken, authorizeRoles('director_general', 'administrador_principal'), (req, res) => {
  const { id } = req.params;

  db.run('DELETE FROM empresas WHERE id = ?', [id], function(err) {
    if (err) {
      return res.status(500).json({ error: 'Error al eliminar empresa' });
    }
    if (this.changes === 0) {
      return res.status(404).json({ error: 'Empresa no encontrada' });
    }
    res.json({ message: 'Empresa eliminada exitosamente' });
  });
});

// Agregar horario a empresa
router.post('/:id/horarios', authenticateToken, (req, res) => {
  const { id } = req.params;
  const { dia_semana, hora_apertura, hora_cierre, cerrado } = req.body;

  if (!dia_semana) {
    return res.status(400).json({ error: 'Día de la semana es requerido' });
  }

  db.run(
    'INSERT INTO horarios (empresa_id, dia_semana, hora_apertura, hora_cierre, cerrado) VALUES (?, ?, ?, ?, ?)',
    [id, dia_semana, hora_apertura, hora_cierre, cerrado || 0],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al agregar horario' });
      }
      res.status(201).json({ message: 'Horario agregado exitosamente' });
    }
  );
});

// Agregar red social a empresa
router.post('/:id/redes-sociales', authenticateToken, (req, res) => {
  const { id } = req.params;
  const { plataforma, url } = req.body;

  if (!plataforma || !url) {
    return res.status(400).json({ error: 'Plataforma y URL son requeridos' });
  }

  db.run(
    'INSERT INTO redes_sociales (empresa_id, plataforma, url) VALUES (?, ?, ?)',
    [id, plataforma, url],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al agregar red social' });
      }
      res.status(201).json({ message: 'Red social agregada exitosamente' });
    }
  );
});

// Agregar imagen a empresa
router.post('/:id/imagenes', authenticateToken, (req, res) => {
  const { id } = req.params;
  const { url, descripcion } = req.body;

  if (!url) {
    return res.status(400).json({ error: 'URL de imagen es requerida' });
  }

  db.run(
    'INSERT INTO imagenes (empresa_id, url, descripcion) VALUES (?, ?, ?)',
    [id, url, descripcion],
    function(err) {
      if (err) {
        return res.status(500).json({ error: 'Error al agregar imagen' });
      }
      res.status(201).json({ message: 'Imagen agregada exitosamente' });
    }
  );
});

module.exports = router;
