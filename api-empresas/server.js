const express = require('express');
const cors = require('cors');
const path = require('path');
require('dotenv').config();

const db = require('./database');

const app = express();
const PORT = process.env.PORT || 3000;

// Middleware
app.use(cors());
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

// Servir archivos estáticos (para imágenes subidas)
app.use('/uploads', express.static(path.join(__dirname, 'uploads')));

// Rutas
app.use('/api/auth', require('./routes/auth'));
app.use('/api/empresas', require('./routes/empresas'));
app.use('/api/categorias', require('./routes/categorias'));
app.use('/api/municipios', require('./routes/municipios'));
app.use('/api/geolocalizacion', require('./routes/geolocalizacion'));
app.use('/api/reportes', require('./routes/reportes'));
app.use('/api/notificaciones', require('./routes/notificaciones'));
app.use('/api/usuarios', require('./routes/usuarios'));

// Ruta de inicio
app.get('/', (req, res) => {
  res.json({
    message: 'API para el Sistema de Registro, Identificación y Geolocalización de Empresas del Oriente Antioqueño',
    version: '1.0.0',
    endpoints: {
      auth: '/api/auth',
      empresas: '/api/empresas',
      categorias: '/api/categorias',
      municipios: '/api/municipios',
      geolocalizacion: '/api/geolocalizacion',
      reportes: '/api/reportes',
      notificaciones: '/api/notificaciones',
      usuarios: '/api/usuarios'
    }
  });
});

// Manejo de errores
app.use((err, req, res, next) => {
  console.error(err.stack);
  res.status(500).json({ error: 'Error interno del servidor' });
});

// Ruta 404
app.use((req, res) => {
  res.status(404).json({ error: 'Ruta no encontrada' });
});

// Iniciar servidor
app.listen(PORT, () => {
  console.log(`=================================`);
  console.log(`🚀 Servidor corriendo en puerto ${PORT}`);
  console.log(`📡 API disponible en: http://localhost:${PORT}`);
  console.log(`=================================`);
  console.log(`\nEndpoints disponibles:`);
  console.log(`  POST   /api/auth/registro        - Registrar usuario`);
  console.log(`  POST   /api/auth/login           - Iniciar sesión`);
  console.log(`  GET    /api/auth/perfil          - Obtener perfil`);
  console.log(`  GET    /api/empresas             - Listar empresas`);
  console.log(`  POST   /api/empresas             - Crear empresa`);
  console.log(`  GET    /api/empresas/:id         - Obtener empresa`);
  console.log(`  PUT    /api/empresas/:id         - Actualizar empresa`);
  console.log(`  PUT    /api/empresas/:id/validar - Validar empresa`);
  console.log(`  GET    /api/categorias           - Listar categorías`);
  console.log(`  GET    /api/municipios           - Listar municipios`);
  console.log(`  GET    /api/geolocalizacion/cercanas?lat=&lng=&radio_km= - Empresas cercanas`);
  console.log(`  GET    /api/geolocalizacion/mapa  - Mapa de empresas`);
  console.log(`  GET    /api/reportes/empresas-por-categoria - Reporte por categoría`);
  console.log(`  GET    /api/reportes/empresas-por-municipio - Reporte por municipio`);
  console.log(`  GET    /api/notificaciones       - Listar notificaciones`);
  console.log(`  GET    /api/usuarios             - Listar usuarios (admin)`);
  console.log(`\nUsuario administrador por defecto:`);
  console.log(`  Email: admin@saraitel.com`);
  console.log(`  Password: admin123`);
  console.log(`=================================\n`);
});

module.exports = app;
