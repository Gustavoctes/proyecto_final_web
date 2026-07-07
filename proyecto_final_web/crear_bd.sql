-- ============================================================
--  FIFA 2026 Tickets — Script SQL de creación de base de datos
--  Usar si preferís crear la BD en SSMS en vez de usar EF Core
--  Equivalente a: dotnet ef database update
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'FIFA2026DB')
BEGIN
    CREATE DATABASE FIFA2026DB;
    PRINT '✅ Base de datos FIFA2026DB creada.';
END
ELSE
    PRINT 'ℹ️  FIFA2026DB ya existe.';
GO

USE FIFA2026DB;
GO

-- Tabla __EFMigrationsHistory (requerida por EF Core)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    CREATE TABLE __EFMigrationsHistory (
        MigrationId    NVARCHAR(150) NOT NULL,
        ProductVersion NVARCHAR(32)  NOT NULL,
        CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Estadios')
BEGIN
    CREATE TABLE Estadios (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Nombre    NVARCHAR(MAX)  NOT NULL,
        Ciudad    NVARCHAR(MAX)  NOT NULL,
        Pais      NVARCHAR(MAX)  NOT NULL,
        Capacidad INT            NOT NULL,
        ImagenUrl NVARCHAR(MAX)  NULL
    );
    PRINT '✅ Tabla Estadios creada.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Nombre        NVARCHAR(MAX)  NOT NULL,
        Email         NVARCHAR(450)  NOT NULL,
        PasswordHash  NVARCHAR(MAX)  NOT NULL,
        DNI           NVARCHAR(MAX)  NOT NULL,
        Rol           NVARCHAR(MAX)  NOT NULL,
        FechaRegistro DATETIME2      NOT NULL,
        Activo        BIT            NOT NULL
    );
    CREATE UNIQUE INDEX IX_Usuarios_Email ON Usuarios(Email);
    PRINT '✅ Tabla Usuarios creada.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Partidos')
BEGIN
    CREATE TABLE Partidos (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Phase     NVARCHAR(MAX)  NOT NULL,
        [Group]   NVARCHAR(MAX)  NULL,
        TeamA     NVARCHAR(MAX)  NOT NULL,
        FlagA     NVARCHAR(MAX)  NOT NULL,
        ScoreA    INT            NULL,
        TeamB     NVARCHAR(MAX)  NOT NULL,
        FlagB     NVARCHAR(MAX)  NOT NULL,
        ScoreB    INT            NULL,
        MatchDate DATETIME2      NOT NULL,
        EstadioId INT            NOT NULL,
        CONSTRAINT FK_Partidos_Estadios FOREIGN KEY (EstadioId)
            REFERENCES Estadios(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_Partidos_EstadioId ON Partidos(EstadioId);
    PRINT '✅ Tabla Partidos creada.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tickets')
BEGIN
    CREATE TABLE Tickets (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        PartidoId   INT              NOT NULL,
        UsuarioId   INT              NOT NULL,
        Sector      NVARCHAR(MAX)    NOT NULL,
        Fila        NVARCHAR(MAX)    NOT NULL,
        Asiento     NVARCHAR(MAX)    NOT NULL,
        Precio      DECIMAL(10,2)    NOT NULL,
        Estado      NVARCHAR(MAX)    NOT NULL,
        FechaCompra DATETIME2        NOT NULL,
        CodigoQR    NVARCHAR(MAX)    NOT NULL,
        CONSTRAINT FK_Tickets_Partidos FOREIGN KEY (PartidoId)
            REFERENCES Partidos(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Tickets_Usuarios FOREIGN KEY (UsuarioId)
            REFERENCES Usuarios(Id) ON DELETE NO ACTION
    );
    CREATE INDEX IX_Tickets_PartidoId ON Tickets(PartidoId);
    CREATE INDEX IX_Tickets_UsuarioId ON Tickets(UsuarioId);
    PRINT '✅ Tabla Tickets creada.';
END
GO

-- ── Seed: Estadios ──────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Estadios)
BEGIN
    SET IDENTITY_INSERT Estadios ON;
    INSERT INTO Estadios (Id, Nombre, Ciudad, Pais, Capacidad) VALUES
        (1,  'MetLife Stadium',       'East Rutherford, NJ', 'USA', 82500),
        (2,  'Estadio Azteca',        'Ciudad de México',    'MEX', 87523),
        (3,  'SoFi Stadium',          'Inglewood, CA',       'USA', 70240),
        (4,  'Estadio Akron',         'Guadalajara',         'MEX', 45000),
        (5,  'BC Place',              'Vancouver',           'CAN', 54500),
        (6,  'BMO Field',             'Toronto',             'CAN', 30000),
        (7,  'AT&T Stadium',          'Arlington, TX',       'USA', 80000),
        (8,  'Gillette Stadium',      'Foxborough, MA',      'USA', 65878),
        (9,  'Levi''s Stadium',       'Santa Clara, CA',     'USA', 68500),
        (10, 'Hard Rock Stadium',     'Miami, FL',           'USA', 64767),
        (11, 'Mercedes-Benz Stadium', 'Atlanta, GA',         'USA', 71000);
    SET IDENTITY_INSERT Estadios OFF;
    PRINT '✅ Seed de Estadios insertado.';
END
GO

-- ── Seed: Partidos ──────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Partidos)
BEGIN
    SET IDENTITY_INSERT Partidos ON;
    INSERT INTO Partidos (Id, Phase, [Group], TeamA, FlagA, TeamB, FlagB, MatchDate, EstadioId) VALUES
        (1,  'Grupo',    'A', 'Argentina',   N'🇦🇷', 'Marruecos',    N'🇲🇦', '2026-06-12 18:00:00', 1),
        (2,  'Grupo',    'B', 'Brasil',      N'🇧🇷', 'España',       N'🇪🇸', '2026-06-13 15:00:00', 2),
        (3,  'Grupo',    'C', 'Francia',     N'🇫🇷', 'Alemania',     N'🇩🇪', '2026-06-14 21:00:00', 3),
        (4,  'Grupo',    'D', 'Portugal',    N'🇵🇹', 'México',       N'🇲🇽', '2026-06-15 18:00:00', 4),
        (5,  'Grupo',    'E', 'Inglaterra',  N'🏴󠁧󠁢󠁥󠁮󠁧󠁿', 'Países Bajos', N'🇳🇱', '2026-06-16 15:00:00', 5),
        (6,  'Grupo',    'F', 'Uruguay',     N'🇺🇾', 'Bélgica',     N'🇧🇪', '2026-06-17 21:00:00', 6),
        (7,  'Grupo',    'G', 'Italia',      N'🇮🇹', 'Colombia',     N'🇨🇴', '2026-06-18 18:00:00', 7),
        (8,  'Grupo',    'H', 'Japón',       N'🇯🇵', 'Senegal',      N'🇸🇳', '2026-06-19 15:00:00', 8),
        (9,  'Octavos',  NULL,'Ganador A',   N'🏆',  'Segundo B',    N'🥈',  '2026-07-01 18:00:00', 9),
        (10, 'Cuartos',  NULL,'Por definir', N'🔢',  'Por definir',  N'🔢',  '2026-07-08 20:00:00', 10),
        (11, 'Semifinal',NULL,'Por definir', N'🔢',  'Por definir',  N'🔢',  '2026-07-14 20:00:00', 11),
        (12, 'Final',    NULL,'Por definir', N'🏆',  'Por definir',  N'🏆',  '2026-07-19 18:00:00', 1);
    SET IDENTITY_INSERT Partidos OFF;
    PRINT '✅ Seed de Partidos insertado.';
END
GO

-- ── Seed: Admin ─────────────────────────────────────────────
-- Contraseña: Admin123!  (hash BCrypt fijo, no cambia entre entornos)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'admin@tuinc.com')
BEGIN
    SET IDENTITY_INSERT Usuarios ON;
    INSERT INTO Usuarios (Id, Nombre, Email, PasswordHash, DNI, Rol, FechaRegistro, Activo)
    VALUES (1, 'Administrador', 'admin@tuinc.com',
        '$2a$11$SFLfGA5b9SWxHIrJpBF7JeGHidP8cYGzSoPhOK3NuggUAY0NOHuaq',
        '00000001', 'Admin', '2026-01-01', 1);
    SET IDENTITY_INSERT Usuarios OFF;
    PRINT '✅ Admin insertado (admin@tuinc.com / Admin123!)';
END
GO

-- Registrar la migración para que EF Core la reconozca como aplicada
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20260101000000_InitialCreate')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES ('20260101000000_InitialCreate', '8.0.0');
    PRINT '✅ Migración registrada en __EFMigrationsHistory.';
END
GO

PRINT '';
PRINT '============================================';
PRINT '  FIFA2026DB lista para usar.';
PRINT '  Admin: admin@tuinc.com / Admin123!';
PRINT '============================================';
