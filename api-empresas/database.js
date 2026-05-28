const sqlite3 = require('sqlite3').verbose();
const path = require('path');

const dbPath = path.join(__dirname, 'database.sqlite');

const db = new sqlite3.Database(dbPath, (err) => {
  if (err) {
    console.error('Error al conectar con la base de datos:', err.message);
  } else {
    console.log('Conectado a la base de datos SQLite');
    initializeDatabase();
  }
});

function initializeDatabase() {
  // Tabla de usuarios
  db.run(`
    CREATE TABLE IF NOT EXISTS users (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      email TEXT UNIQUE NOT NULL,
      password TEXT NOT NULL,
      nombre TEXT NOT NULL,
      rol TEXT NOT NULL,
      empresa_id INTEGER,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      updated_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      FOREIGN KEY (empresa_id) REFERENCES empresas(id)
    )
  `);

  // Tabla de categorías empresariales
  db.run(`
    CREATE TABLE IF NOT EXISTS categorias (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      nombre TEXT UNIQUE NOT NULL,
      descripcion TEXT,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP
    )
  `);

  // Tabla de municipios
  db.run(`
    CREATE TABLE IF NOT EXISTS municipios (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      nombre TEXT UNIQUE NOT NULL,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP
    )
  `);

  // Tabla de empresas
  db.run(`
    CREATE TABLE IF NOT EXISTS empresas (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      nombre TEXT NOT NULL,
      nit TEXT UNIQUE,
      categoria_id INTEGER,
      municipio_id INTEGER,
      direccion TEXT,
      telefono TEXT,
      email TEXT,
      sitio_web TEXT,
      descripcion TEXT,
      latitud REAL,
      longitud REAL,
      estado TEXT DEFAULT 'pendiente',
      usuario_registro_id INTEGER,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      updated_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      FOREIGN KEY (categoria_id) REFERENCES categorias(id),
      FOREIGN KEY (municipio_id) REFERENCES municipios(id),
      FOREIGN KEY (usuario_registro_id) REFERENCES users(id)
    )
  `);

  // Tabla de horarios
  db.run(`
    CREATE TABLE IF NOT EXISTS horarios (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      empresa_id INTEGER NOT NULL,
      dia_semana TEXT NOT NULL,
      hora_apertura TEXT,
      hora_cierre TEXT,
      cerrado INTEGER DEFAULT 0,
      FOREIGN KEY (empresa_id) REFERENCES empresas(id)
    )
  `);

  // Tabla de redes sociales
  db.run(`
    CREATE TABLE IF NOT EXISTS redes_sociales (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      empresa_id INTEGER NOT NULL,
      plataforma TEXT NOT NULL,
      url TEXT NOT NULL,
      FOREIGN KEY (empresa_id) REFERENCES empresas(id)
    )
  `);

  // Tabla de imágenes empresariales
  db.run(`
    CREATE TABLE IF NOT EXISTS imagenes (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      empresa_id INTEGER NOT NULL,
      url TEXT NOT NULL,
      descripcion TEXT,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      FOREIGN KEY (empresa_id) REFERENCES empresas(id)
    )
  `);

  // Tabla de notificaciones
  db.run(`
    CREATE TABLE IF NOT EXISTS notificaciones (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      usuario_id INTEGER NOT NULL,
      titulo TEXT NOT NULL,
      mensaje TEXT NOT NULL,
      leida INTEGER DEFAULT 0,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      FOREIGN KEY (usuario_id) REFERENCES users(id)
    )
  `);

  // Tabla de reportes
  db.run(`
    CREATE TABLE IF NOT EXISTS reportes (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      tipo TEXT NOT NULL,
      datos TEXT NOT NULL,
      usuario_genero_id INTEGER NOT NULL,
      created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
      FOREIGN KEY (usuario_genero_id) REFERENCES users(id)
    )
  `);

  // Insertar datos iniciales
  insertInitialData();
}

function insertInitialData() {
  // Insertar categorías
  const categorias = [
    'Turismo',
    'Comercio',
    'Gastronomía',
    'Tecnología',
    'Transporte',
    'Manufactura',
    'Servicios',
    'Salud',
    'Educación',
    'Construcción'
  ];

  categorias.forEach(cat => {
    db.run('INSERT OR IGNORE INTO categorias (nombre) VALUES (?)', [cat]);
  });

  // Insertar municipios del Oriente Antioqueño
  const municipios = [
    'Rionegro',
    'Marinilla',
    'Guarne',
    'La Ceja',
    'El Retiro',
    'El Carmen de Viboral',
    'Envigado',
    'Sabaneta',
    'Itagüí',
    'Medellín'
  ];

  municipios.forEach(mun => {
    db.run('INSERT OR IGNORE INTO municipios (nombre) VALUES (?)', [mun]);
  });

  // Crear usuario administrador por defecto
  const bcrypt = require('bcryptjs');
  const passwordHash = bcrypt.hashSync('admin123', 10);
  
  db.run('INSERT OR IGNORE INTO users (email, password, nombre, rol) VALUES (?, ?, ?, ?)',
    ['admin@saraitel.com', passwordHash, 'Administrador Principal', 'director_general']);
}

module.exports = db;
