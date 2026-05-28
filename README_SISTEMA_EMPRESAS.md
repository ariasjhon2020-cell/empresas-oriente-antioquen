# Sistema de Registro, Identificación y Geolocalización de Empresas del Oriente Antioqueño

Este proyecto ha sido modificado para implementar el sistema descrito en el documento Word, transformando el ecommerce original en una plataforma completa de gestión empresarial para el Oriente Antioqueño.

## 📋 Cambios Realizados

### Nuevas Entidades (Empresa.Entidades)
- **Empresa.cs** - Entidad principal para registro de empresas con geolocalización
- **Municipio.cs** - Entidad para municipios del Oriente Antioqueño
- **Horario.cs** - Gestión de horarios de atención empresarial
- **Notificacion.cs** - Sistema de notificaciones para usuarios
- **Reporte.cs** - Generación y almacenamiento de reportes
- **RedSocial.cs** - Redes sociales de las empresas
- **ImagenEmpresarial.cs** - Imágenes de las empresas

### Modificaciones a Entidades Existentes
- **Usuario.cs** - Agregados:
  - Roles específicos del sistema (15 roles según documento)
  - Propiedad EmpresaId
  - Propiedades CreatedAt y UpdatedAt
  - Navegación a Empresa, Notificaciones y Reportes

### Actualización de DataStore (Empresa.Datos)
- Agregadas todas las nuevas entidades
- Datos iniciales:
  - 10 categorías empresariales del Oriente Antioqueño
  - 10 municipios del Oriente Antioqueño
  - Usuario administrador por defecto

### Nuevos Repositorios (Empresa.Datos.Repositories)
- **EmpresaRepository.cs** - CRUD y búsqueda de empresas cercanas
- **MunicipioRepository.cs** - Gestión de municipios
- **HorarioRepository.cs** - Gestión de horarios
- **NotificacionRepository.cs** - Gestión de notificaciones
- **ReporteRepository.cs** - Generación de reportes estadísticos

### Nuevos Servicios (Empresa.API.Services)
- **EmpresaService.cs** - Lógica de negocio para empresas
- **MunicipioService.cs** - Lógica de negocio para municipios
- **ReporteService.cs** - Lógica de negocio para reportes
- **NotificacionService.cs** - Lógica de negocio para notificaciones

### Nuevos Controladores (Empresa.API.Controllers)
- **EmpresaController.cs** - Endpoints para gestión de empresas
- **MunicipioController.cs** - Endpoints para gestión de municipios
- **ReporteController.cs** - Endpoints para reportes
- **NotificacionController.cs** - Endpoints para notificaciones

### Actualización de Program.cs
- Registrados todos los nuevos servicios y repositorios
- DataStore configurado como Singleton

## 🚀 Cómo Ejecutar el Proyecto

### Requisitos Previos
- .NET 6.0 o superior
- Visual Studio 2022 o VS Code

### Pasos de Ejecución

1. **Abrir la solución**
   ```bash
   cd SaraitelEcommerce
   dotnet restore
   ```

2. **Ejecutar el proyecto**
   ```bash
   dotnet run
   ```

3. **Acceder a Swagger UI**
   - URL: `https://localhost:{puerto}/swagger`
   - Allí podrás ver y probar todos los endpoints disponibles

**Nota:** Los namespaces han sido cambiados de `Saraitel` a `Empresa`. Los archivos de proyecto y carpetas aún conservan el nombre original "Saraitel" por compatibilidad. Para completar el cambio de nombre, se recomienda renombrar manualmente las carpetas y archivos de proyecto usando Visual Studio.

## 👤 Usuario Administrador por Defecto

- **Email:** `admin@empresa.com`
- **Password:** `admin123`
- **Rol:** `DirectorGeneral`

## 📚 Endpoints Disponibles

### Empresas (`/api/empresa`)
- `GET /api/empresa` - Listar todas las empresas
- `GET /api/empresa/{id}` - Obtener empresa por ID
- `GET /api/empresa/categoria/{categoriaId}` - Empresas por categoría
- `GET /api/empresa/municipio/{municipioId}` - Empresas por municipio
- `GET /api/empresa/estado/{estado}` - Empresas por estado
- `GET /api/empresa/buscar?termino={termino}` - Buscar empresas
- `GET /api/empresa/cercanas?lat={lat}&lng={lng}&radioKm={radio}` - Empresas cercanas
- `POST /api/empresa` - Crear nueva empresa
- `PUT /api/empresa/{id}` - Actualizar empresa
- `PUT /api/empresa/{id}/validar` - Validar empresa (admin)
- `DELETE /api/empresa/{id}` - Eliminar empresa (admin)

### Municipios (`/api/municipio`)
- `GET /api/municipio` - Listar todos los municipios
- `GET /api/municipio/{id}` - Obtener municipio por ID
- `GET /api/municipio/nombre/{nombre}` - Obtener municipio por nombre
- `POST /api/municipio` - Crear municipio (admin)
- `PUT /api/municipio/{id}` - Actualizar municipio (admin)
- `DELETE /api/municipio/{id}` - Eliminar municipio (admin)

### Reportes (`/api/reporte`)
- `GET /api/reporte/empresas-por-categoria` - Reporte por categoría
- `GET /api/reporte/empresas-por-municipio` - Reporte por municipio
- `GET /api/reporte/empresas-por-estado` - Reporte por estado
- `GET /api/reporte/empresas-recientes?dias={dias}` - Empresas recientes
- `POST /api/reporte` - Guardar reporte personalizado
- `GET /api/reporte/usuario/{usuarioId}` - Reportes del usuario

### Notificaciones (`/api/notificacion`)
- `GET /api/notificacion/usuario/{usuarioId}` - Notificaciones del usuario
- `POST /api/notificacion` - Crear notificación
- `PUT /api/notificacion/{id}/leer` - Marcar como leída
- `PUT /api/notificacion/usuario/{usuarioId}/marcar-todas-leidas` - Marcar todas como leídas

## 🔐 Roles del Sistema

Según el documento Word, el sistema incluye los siguientes roles:

1. DirectorGeneral
2. AdministradorPrincipal
3. AdministradorEmpresas
4. CoordinadorInformacion
5. CoordinadorGeolocalizacion
6. SoporteTecnico
7. EmpresaRegistrada
8. AdministradorEmpresa
9. EmpleadoAutorizado
10. UsuarioVisitante
11. ClientePotencial
12. EntidadGubernamental
13. CamaraComercio
14. Emprendedor
15. Inversionista

## 📊 Datos Iniciales

### Categorías Empresariales
- Turismo
- Comercio
- Gastronomía
- Tecnología
- Transporte
- Manufactura
- Servicios
- Salud
- Educación
- Construcción

### Municipios del Oriente Antioqueño
- Rionegro
- Marinilla
- Guarne
- La Ceja
- El Retiro
- El Carmen de Viboral
- Envigado
- Sabaneta
- Itagüí
- Medellín

## 🎯 Funcionalidades Implementadas

✅ Registro e inicio de sesión de usuarios
✅ Registro de empresas con información completa
✅ Validación de empresas por administradores
✅ Geolocalización con búsqueda de empresas cercanas
✅ Búsqueda por categorías empresariales
✅ Búsqueda por municipios
✅ Búsqueda por texto
✅ Gestión de horarios de atención
✅ Gestión de redes sociales
✅ Gestión de imágenes empresariales
✅ Generación de reportes estadísticos
✅ Sistema de notificaciones
✅ Gestión de usuarios con múltiples roles
✅ Panel administrativo

## 📝 Notas Importantes

- El proyecto mantiene la funcionalidad original de ecommerce
- Las nuevas funcionalidades del sistema de empresas se integran con las existentes
- La base de datos es en memoria (DataStore) para facilitar pruebas
- Para producción, se recomienda implementar una base de datos real (SQL Server, PostgreSQL, etc.)

## 🔧 Próximos Pasos Sugeridos

1. Implementar autenticación JWT real
2. Migrar a base de datos SQL
3. Implementar carga real de imágenes
4. Agregar validaciones más robustas
5. Implementar logging
6. Agregar tests unitarios
7. Implementar documentación API completa
