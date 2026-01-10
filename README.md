# McCollect – Full Stack Application

A continuación detallo la informacion que forma parte de esta aplicación de mi prueba tecnica para formar parte de McCollect.
---

## Arquitectura General

- Frontend: React
- Backend: ASP.NET Core Web API
- Autenticación: JWT
- Persistencia: Entity Framework Core
- Seguridad:
  - Hash de contraseñas con BCrypt
  - Validación de tokens y claims
- Roles:
  - Usuario
  - Administrador

---

# Frontend (React)

## Responsabilidad del Frontend

El frontend se encarga de:

- Interacción con el usuario
- Manejo del estado de autenticación
- Consumo de la API
- Renderizado condicional según el rol del usuario

Las reglas de negocio (horarios, permisos, estado del usuario) se validan exclusivamente desde el backend.

---

## Consideraciones de Idioma en la Interfaz

La interfaz del frontend utiliza terminología en inglés para nombres de acciones y vistas como:

- Edit Profile  
- Register  
- Login  
- Logout  
- Admin Panel  

Esta decisión se tomó únicamente por conveniencia y consistencia durante el desarrollo, sin implicar un requisito funcional o técnico específico.

---

## Autenticación (Login)

Desde la vista de Login, el usuario introduce su email y contraseña.

### Flujo

1. Se envían las credenciales a:
POST /api/users/login

2. Si el backend valida:
- Credenciales correctas
- Usuario activo
- Usuario dentro del horario permitido

se retorna un JWT.

3. El frontend consulta:
GET /api/users/me

4. Si esta petición falla, el acceso es denegado.

Cualquier error en este proceso se interpreta como acceso no permitido, evitando replicar reglas de negocio en el frontend.

---

## User Dashboard

Una vez autenticado, el usuario puede:

- Visualizar su información:
- Nombre
- Email
- Teléfono
- Dirección
- Acceder a la edición de su perfil
- Cerrar sesión

---

## Edición de Perfil

Para modificar su información personal, el usuario debe proporcionar su contraseña actual.

### Características

- El campo `CurrentPassword` es obligatorio
- Sin una contraseña válida, la actualización es rechazada
- Solo se actualizan los campos enviados en la petición

Endpoint utilizado:
PATCH /api/users/update/me
Authorization: Bearer <JWT>

---

## Logout

La acción de Logout:

- Elimina el token del `localStorage`
- Limpia el estado de autenticación
- Redirige al usuario a la vista de login

---

## Admin Dashboard (Frontend)

Si el usuario autenticado tiene el rol de administrador, se habilita una vista adicional desde la cual puede:

- Registrar usuarios normales
- Registrar administradores
- Editar usuarios existentes
- Desactivar usuarios
- Descargar información de usuarios en formato PDF

---

## Descarga de PDF

El administrador puede descargar un PDF con la información de un usuario usando su identificador.

Ejemplo de ID:
45379573-FACB-4065-A704-8A5F6B87AF47

Endpoint:
GET /api/admin/files/users/{id}/pdf


---

## Tecnologías Frontend

- React
- Context API
- React Query
- Axios
- Bootstrap

---

# Backend (ASP.NET Core)

## Responsabilidad del Backend

El backend se encarga de:

- Autenticación y autorización
- Validación de credenciales
- Control de acceso por rol
- Validación de horarios laborales
- Gestión del estado de los usuarios
- Persistencia de datos
- Generación de reportes en PDF

---

## Autenticación y JWT

### Login
POST /api/users/login


Validaciones realizadas:

- Email registrado
- Contraseña correcta (BCrypt)
- Usuario activo
- Usuario dentro de su horario laboral

Si todas las validaciones son correctas, se genera un JWT con los siguientes claims:

- Id
- Email
- isAdmin

---

## Usuario Autenticado

### Obtener usuario actual
GET /api/users/me
Authorization: Bearer <JWT>


Devuelve la información del usuario autenticado según el token enviado.

---

## Actualización de Usuario
PATCH /api/users/update/me
Authorization: Bearer <JWT>


Reglas principales:

- Se requiere la contraseña actual (`CurrentPassword`)
- La contraseña se valida contra el hash almacenado
- Solo se actualizan los campos permitidos
- No es posible modificar rol ni horarios desde este endpoint

---

## Funcionalidades de Administrador

### Registro de usuarios
PATCH /api/admin/update-user
Authorization: Bearer <JWT>


Permite:

- Modificar información general
- Cambiar horario de trabajo
- Activar o desactivar usuarios
- Asignar o remover rol de administrador

---

### Desactivación de usuarios
POST /api/admin/deactivate-users
Authorization: Bearer <JWT>


Permite desactivar múltiples usuarios mediante sus identificadores.

---

### Generación de PDF
GET /api/admin/files/users/{id}/pdf
Authorization: Bearer <JWT>


El archivo PDF incluye:

- Nombre
- Email
- Estado
- Horario
- Rol

---

## Dominio y Seguridad

- La entidad `User` contiene las reglas relacionadas con:
  - Horarios
  - Estado
  - Rol
- Contraseñas almacenadas mediante hash BCrypt
- Autenticación basada en JWT
- Validación de tokens en endpoints protegidos

---

## Tecnologías Backend

- ASP.NET Core
- Entity Framework Core
- BCrypt.Net
- JWT (Microsoft.IdentityModel)
- iText (PDF)
- Arquitectura en capas (API / Application / Domain / Infrastructure)

---

## Consideraciones Generales

- La lógica de negocio se mantiene en el backend
- El frontend se limita a consumir la API y mostrar resultados
- Importante mencionar que el backend usa user-secrets para las claves de Jwt
- El sistema está diseñado para ser mantenible y escalable

