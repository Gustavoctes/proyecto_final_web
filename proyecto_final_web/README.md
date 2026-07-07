# TP 4 — Integrador: Guía completa del sistema

## Estructura del proyecto

```
TP4/
├── backend/
│   ├── TicketsAPI.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Controllers/
│   │   ├── AdminController.cs       ← NUEVO: estadísticas del dashboard
│   │   ├── AuthController.cs        ← TP3 sin cambios
│   │   ├── EstadiosController.cs    ← NUEVO: CRUD de estadios
│   │   ├── PartidosController.cs    ← actualizado: FK a Estadio + CRUD admin
│   │   ├── TicketsController.cs     ← actualizado: GET todos (admin) + filtros
│   │   └── UsuariosController.cs    ← NUEVO: CRUD de usuarios (solo admin)
│   ├── Models/
│   │   ├── Estadio.cs               ← NUEVO
│   │   ├── Partido.cs               ← actualizado: FK EstadioId
│   │   ├── Ticket.cs
│   │   └── Usuario.cs
│   ├── DTOs/DTOs.cs                 ← unifica todos los DTOs + DashboardStats
│   ├── Services/JwtService.cs
│   └── Data/AppDbContext.cs         ← agrega DbSet<Estadio> + seed completo
└── frontend/
    ├── index.html                   ← sitio público (TP3)
    ├── styles.css
    ├── app.js
    ├── admin.html                   ← NUEVO: panel de administración
    ├── admin.css
    └── admin.js
```

---

## 1. Levantar el Backend

```powershell
# En Package Manager Console:
Update-Package
Add-Migration TP4Integrador
Update-Database
```

Corrés con F5. Swagger en: `https://localhost:XXXX/swagger`

**Credenciales admin por defecto:**
| Campo | Valor |
|-------|-------|
| Email | `admin@tuinc.com` |
| Contraseña | `Admin123!` |

---

## 2. Conectar el Frontend

En **`app.js`** y **`admin.js`**, cambiá:
```js
USE_MOCK_API: false,
BASE_URL:     'https://localhost:7123',  // ← tu puerto
```

---

## 3. Endpoints completos del sistema

### Públicos (sin token)
| Método | Endpoint               | Descripción              |
|--------|------------------------|--------------------------|
| POST   | `/api/auth/registro`   | Crear cuenta             |
| POST   | `/api/auth/login`      | Obtener JWT              |
| GET    | `/api/partidos`        | Listar partidos          |
| GET    | `/api/partidos/{id}`   | Detalle de partido       |
| GET    | `/api/estadios`        | Listar estadios          |
| GET    | `/api/estadios/{id}`   | Detalle de estadio       |

### Usuario autenticado (Bearer token)
| Método | Endpoint                    | Descripción                   |
|--------|-----------------------------|-------------------------------|
| GET    | `/api/auth/perfil`          | Ver mis datos                 |
| POST   | `/api/tickets`              | Comprar ticket                |
| GET    | `/api/tickets/mis-tickets`  | Ver mis tickets               |
| GET    | `/api/tickets/{id}`         | Ver ticket (solo el dueño)    |
| DELETE | `/api/tickets/{id}`         | Cancelar ticket               |

### Solo Admin (rol Admin en el token)
| Método | Endpoint                   | Descripción                      |
|--------|----------------------------|----------------------------------|
| GET    | `/api/admin/dashboard`     | Estadísticas generales           |
| POST   | `/api/estadios`            | Crear estadio                    |
| PUT    | `/api/estadios/{id}`       | Editar estadio                   |
| DELETE | `/api/estadios/{id}`       | Eliminar estadio (sin partidos)  |
| POST   | `/api/partidos`            | Crear partido                    |
| PUT    | `/api/partidos/{id}`       | Editar partido (con scores)      |
| DELETE | `/api/partidos/{id}`       | Eliminar partido (sin tickets)   |
| GET    | `/api/usuarios`            | Listar usuarios (con filtros)    |
| GET    | `/api/usuarios/{id}`       | Ver usuario                      |
| PUT    | `/api/usuarios/{id}`       | Editar datos/rol/estado          |
| DELETE | `/api/usuarios/{id}`       | Desactivar usuario (soft delete) |
| GET    | `/api/tickets`             | Listar todos los tickets         |

---

## 4. Diagrama de la base de datos

```
┌──────────┐       ┌──────────────┐       ┌──────────┐
│ Usuario  │──1:N──│   Ticket     │──N:1──│ Partido  │
│          │       │              │       │          │──N:1──┌──────────┐
│ Id       │       │ Id           │       │ Id       │       │ Estadio  │
│ Nombre   │       │ UsuarioId FK │       │ Phase    │       │          │
│ Email    │       │ PartidoId FK │       │ Group    │       │ Id       │
│ PwdHash  │       │ Sector       │       │ TeamA/B  │       │ Nombre   │
│ DNI      │       │ Fila         │       │ ScoreA/B │       │ Ciudad   │
│ Rol      │       │ Asiento      │       │ MatchDate│       │ Pais     │
│ Activo   │       │ Precio       │       │EstadioId │       │ Capacidad│
└──────────┘       │ Estado       │       └──────────┘       └──────────┘
                   │ CodigoQR     │
                   └──────────────┘
```

---

## 5. Cómo usar el Panel de Administración

1. Abrí `admin.html` en el navegador
2. Ingresá con `admin@tuinc.com` / `Admin123!`
3. El panel tiene 5 secciones:
   - **Dashboard**: métricas globales, estado de tickets, ventas por fase y estadio
   - **Partidos**: tabla con todos los partidos, botones editar/eliminar, formulario para crear nuevos
   - **Estadios**: CRUD completo de estadios sede
   - **Usuarios**: lista filtrable por nombre/email/rol, editar datos y rol, desactivar cuentas
   - **Tickets**: vista completa con filtros por estado/sector, cancelar desde el panel

---

## 6. Checklist de criterios de evaluación

- [x] Visualización de partidos (TP1 integrado)
- [x] Registro de usuarios con contraseña hasheada (BCrypt)
- [x] Login con JWT y protección de endpoints
- [x] Compra de tickets autenticada
- [x] CRUD de partidos (admin)
- [x] CRUD de estadios (admin)
- [x] CRUD de usuarios (admin, soft delete)
- [x] Listado y cancelación de tickets (admin)
- [x] Dashboard con estadísticas de recaudación
- [x] Base de datos con 4 entidades relacionadas
- [x] Frontend público + panel de admin separados
- [x] Swagger documentado con autenticación Bearer
