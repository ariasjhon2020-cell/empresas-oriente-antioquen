# API - Sistema de Registro, Identificación y Geolocalización de Empresas del Oriente Antioqueño

Esta API REST proporciona todas las funcionalidades necesarias para el sistema de gestión de empresas del Oriente Antioqueño, incluyendo registro, geolocalización, búsqueda avanzada y generación de reportes.

## 🚀 Instalación y Ejecución

### Requisitos previos
- Node.js (versión 14 o superior)
- npm (incluido con Node.js)

### Pasos de instalación

1. **Navegar al directorio del proyecto**
   ```bash
   cd api-empresas
   ```

2. **Instalar las dependencias**
   ```bash
   npm install
   ```

3. **Iniciar el servidor**
   ```bash
   npm start
   ```

   Para desarrollo con recarga automática:
   ```bash
   npm run dev
   ```

4. **¡Listo!** La API estará disponible en `http://localhost:3000`

## 👤 Usuario Administrador por Defecto

El sistema crea automáticamente un usuario administrador:

- **Email:** `admin@saraitel.com`
- **Password:** `admin123`
- **Rol:** `director_general`

## 📚 Endpoints Disponibles

### Autenticación (`/api/auth`)

- `POST /api/auth/registro` - Registrar nuevo usuario
- `POST /api/auth/login` - Iniciar sesión
- `GET /api/auth/perfil` - Obtener perfil de usuario (requiere token)

### Empresas (`/api/empresas`)

- `GET /api/empresas` - Listar todas las empresas (público)
  - Query params: `categoria`, `municipio`, `estado`, `search`
- `GET /api/empresas/:id` - Obtener detalles de una empresa
- `POST /api/empresas` - Crear nueva empresa (requiere autenticación)
- `PUT /api/empresas/:id` - Actualizar empresa (requiere autenticación)
- `PUT /api/empresas/:id/validar` - Validar empresa (solo administradores)
- `DELETE /api/empresas/:id` - Eliminar empresa (solo administradores)
- `POST /api/empresas/:id/horarios` - Agregar horario a empresa
- `POST /api/empresas/:id/redes-sociales` - Agregar red social
- `POST /api/empresas/:id/imagenes` - Agregar imagen

### Categorías (`/api/categorias`)

- `GET /api/categorias` - Listar todas las categorías
- `GET /api/categorias/:id` - Obtener una categoría
- `POST /api/categorias` - Crear categoría (solo administradores)
- `PUT /api/categorias/:id` - Actualizar categoría (solo administradores)
- `DELETE /api/categorias/:id` - Eliminar categoría (solo administradores)

### Municipios (`/api/municipios`)

- `GET /api/municipios` - Listar todos los municipios
- `GET /api/municipios/:id` - Obtener un municipio
- `POST /api/municipios` - Crear municipio (solo administradores)
- `PUT /api/municipios/:id` - Actualizar municipio (solo administradores)
- `DELETE /api/municipios/:id` - Eliminar municipio (solo administradores)

### Geolocalización (`/api/geolocalizacion`)

- `GET /api/geolocalizacion/cercanas?lat=&lng=&radio_km=` - Buscar empresas cercanas
- `GET /api/geolocalizacion/municipio/:municipio_id` - Empresas por municipio con coordenadas
- `GET /api/geolocalizacion/mapa` - Obtener mapa de empresas para visualización

### Reportes (`/api/reportes`)

- `GET /api/reportes/empresas-por-categoria` - Reporte de empresas por categoría
- `GET /api/reportes/empresas-por-municipio` - Reporte de empresas por municipio
- `GET /api/reportes/empresas-por-estado` - Reporte de empresas por estado
- `GET /api/reportes/empresas-recientes?dias=` - Reporte de empresas recientes
- `POST /api/reportes` - Guardar reporte personalizado
- `GET /api/reportes/guardados` - Obtener reportes guardados

### Notificaciones (`/api/notificaciones`)

- `GET /api/notificaciones` - Listar notificaciones del usuario
- `PUT /api/notificaciones/:id/leer` - Marcar notificación como leída
- `PUT /api/notificaciones/marcar-todas-leidas` - Marcar todas como leídas
- `POST /api/notificaciones` - Crear notificación

### Usuarios (`/api/usuarios`)

- `GET /api/usuarios` - Listar todos los usuarios (solo administradores)
- `GET /api/usuarios/:id` - Obtener un usuario
- `PUT /api/usuarios/:id` - Actualizar usuario
- `DELETE /api/usuarios/:id` - Eliminar usuario (solo administradores)

## 🔐 Roles del Sistema

- `director_general` - Director general del sistema
- `administrador_principal` - Administrador principal
- `administrador_empresas` - Administrador de empresas
- `coordinador_informacion` - Coordinador de información empresarial
- `coordinador_geolocalizacion` - Coordinador de geolocalización
- `soporte_tecnico` - Soporte técnico
- `empresa_registrada` - Empresa registrada
- `administrador_empresa` - Administrador de empresa
- `empleado_autorizado` - Empleado autorizado
- `usuario_visitante` - Usuario visitante
- `cliente_potencial` - Cliente potencial
- `entidad_gubernamental` - Entidad gubernamental
- `camara_comercio` - Cámara de comercio
- `emprendedor` - Emprendedor
- `inversionista` - Inversionista

## 📝 Ejemplos de Uso

### Registrar un nuevo usuario

```bash
curl -X POST http://localhost:3000/api/auth/registro \
  -H "Content-Type: application/json" \
  -d '{
    "email": "usuario@ejemplo.com",
    "password": "password123",
    "nombre": "Juan Pérez",
    "rol": "usuario_visitante"
  }'
```

### Iniciar sesión

```bash
curl -X POST http://localhost:3000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@saraitel.com",
    "password": "admin123"
  }'
```

### Crear una empresa

```bash
curl -X POST http://localhost:3000/api/empresas \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer TU_TOKEN" \
  -d '{
    "nombre": "Mi Empresa",
    "categoria_id": 1,
    "municipio_id": 1,
    "direccion": "Calle Principal #123",
    "telefono": "3001234567",
    "email": "info@miempresa.com",
    "descripcion": "Empresa de tecnología",
    "latitud": 6.15,
    "longitud": -75.5
  }'
```

### Buscar empresas cercanas

```bash
curl "http://localhost:3000/api/geolocalizacion/cercanas?lat=6.15&lng=-75.5&radio_km=5"
```

### Listar empresas por categoría

```bash
curl "http://localhost:3000/api/empresas?categoria=1"
```

## 🗄️ Base de Datos

La API utiliza SQLite como base de datos, la cual se crea automáticamente en el archivo `database.sqlite`. No requiere configuración adicional.

## 📂 Estructura del Proyecto

```
api-empresas/
├── database.js              # Configuración de la base de datos
├── server.js                # Servidor principal
├── package.json             # Dependencias del proyecto
├── .env                     # Variables de entorno
├── middleware/
│   └── auth.js             # Middleware de autenticación
├── routes/
│   ├── auth.js             # Rutas de autenticación
│   ├── empresas.js         # Rutas de empresas
│   ├── categorias.js       # Rutas de categorías
│   ├── municipios.js       # Rutas de municipios
│   ├── geolocalizacion.js  # Rutas de geolocalización
│   ├── reportes.js         # Rutas de reportes
│   ├── notificaciones.js   # Rutas de notificaciones
│   └── usuarios.js         # Rutas de usuarios
├── uploads/                # Directorio para imágenes (se crea automáticamente)
└── database.sqlite         # Base de datos SQLite (se crea automáticamente)
```

## 🔧 Variables de Entorno

- `PORT` - Puerto del servidor (default: 3000)
- `JWT_SECRET` - Secreto para tokens JWT
- `DB_PATH` - Ruta de la base de datos (default: ./database.sqlite)

## 📄 Licencia

MIT

## 👥 Soporte

Para cualquier consulta o problema, por favor contacte al equipo de desarrollo.
