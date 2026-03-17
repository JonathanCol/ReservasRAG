-- ============================================================
-- ReservasDB - Script de creación e inicialización
-- ============================================================

USE master;
GO

-- Eliminar la base de datos si ya existe
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'ReservasDB')
BEGIN
    ALTER DATABASE ReservasDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ReservasDB;
END
GO

CREATE DATABASE ReservasDB;
GO

USE ReservasDB;
GO

-- ============================================================
-- TABLAS
-- ============================================================

CREATE TABLE Usuarios (
    Id    INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Email  NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Proveedores (
    Id     INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);

CREATE TABLE Estados (
    Id     INT          NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Reservas (
    Id          INT              NOT NULL IDENTITY(1,1) PRIMARY KEY,
    GUID        UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    FechaReserva DATETIME2       NOT NULL,
    UsuarioId   INT              NOT NULL REFERENCES Usuarios(Id),
    ProveedorId INT              NOT NULL REFERENCES Proveedores(Id),
    EstadoId    INT              NOT NULL REFERENCES Estados(Id)
);
GO

-- ============================================================
-- DATOS DE PRUEBA
-- ============================================================

INSERT INTO Estados (Nombre) VALUES
    ('Pendiente'),
    ('Confirmada'),
    ('Cancelada');

INSERT INTO Proveedores (Nombre) VALUES
    ('Hotel Barceló Madrid'),
    ('Aerolíneas Latinas'),
    ('Turismo Aventura Sur');

INSERT INTO Usuarios (Nombre, Email) VALUES
    ('Carlos Mendoza',    'carlos.mendoza@email.com'),
    ('Laura Fernández',   'laura.fernandez@email.com'),
    ('Miguel Ángel Ruiz', 'miguel.ruiz@email.com'),
    ('Sofía Torres',      'sofia.torres@email.com'),
    ('Andrés Castillo',   'andres.castillo@email.com');

-- EstadoId: 1=Pendiente, 2=Confirmada, 3=Cancelada
-- ProveedorId: 1=Hotel Barceló, 2=Aerolíneas Latinas, 3=Turismo Aventura Sur
INSERT INTO Reservas (FechaReserva, UsuarioId, ProveedorId, EstadoId) VALUES
    ('2025-04-10 09:00:00', 1, 1, 2),   -- Carlos  / Hotel Barceló    / Confirmada
    ('2025-04-12 14:30:00', 2, 2, 1),   -- Laura   / Aerolíneas       / Pendiente
    ('2025-04-15 11:00:00', 3, 3, 2),   -- Miguel  / Aventura Sur     / Confirmada
    ('2025-04-18 16:00:00', 4, 1, 3),   -- Sofía   / Hotel Barceló    / Cancelada
    ('2025-04-20 08:45:00', 5, 2, 2),   -- Andrés  / Aerolíneas       / Confirmada
    ('2025-05-01 10:00:00', 1, 3, 1),   -- Carlos  / Aventura Sur     / Pendiente
    ('2025-05-05 13:15:00', 2, 1, 2),   -- Laura   / Hotel Barceló    / Confirmada
    ('2025-05-08 17:00:00', 3, 2, 3),   -- Miguel  / Aerolíneas       / Cancelada
    ('2025-05-10 09:30:00', 4, 3, 1),   -- Sofía   / Aventura Sur     / Pendiente
    ('2025-05-14 12:00:00', 5, 1, 2);   -- Andrés  / Hotel Barceló    / Confirmada
GO

-- ============================================================
-- VISTA
-- ============================================================

CREATE VIEW VistaReservasDetalle AS
SELECT
    r.Id              AS ReservaId,
    r.GUID            AS ReservaGUID,
    r.FechaReserva,
    u.Nombre          AS Usuario,
    u.Email           AS EmailUsuario,
    p.Nombre          AS Proveedor,
    e.Nombre          AS Estado
FROM Reservas r
    INNER JOIN Usuarios   u ON u.Id = r.UsuarioId
    INNER JOIN Proveedores p ON p.Id = r.ProveedorId
    INNER JOIN Estados    e ON e.Id = r.EstadoId;
GO

-- ============================================================
-- VERIFICACIÓN
-- ============================================================

SELECT * FROM VistaReservasDetalle ORDER BY FechaReserva;
GO
