-- ==========================================================
-- SCRIPT DE BASE DE DATOS - PROYECTO AD02
-- CRUD de Mantenimientos de Vehículos
-- Instancia: . | Base de datos: MantenimientosVehiculosDB
-- ==========================================================

IF DB_ID(N'MantenimientosVehiculosDB') IS NULL
BEGIN
    CREATE DATABASE [MantenimientosVehiculosDB];
END
GO

USE [MantenimientosVehiculosDB];
GO

-- 1. Tabla Vehiculos
IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Placa NVARCHAR(20) NOT NULL,
        Marca NVARCHAR(60) NOT NULL,
        Modelo NVARCHAR(60) NOT NULL,
        Anio INT NOT NULL,
        Kilometraje INT NOT NULL,

        CONSTRAINT PK_Vehiculos PRIMARY KEY CLUSTERED (Id ASC),
        CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa),
        CONSTRAINT CK_Vehiculos_Anio CHECK (Anio >= 1950 AND Anio <= 2100),
        CONSTRAINT CK_Vehiculos_Kilometraje CHECK (Kilometraje >= 0)
    );
END
GO

-- 2. Tabla TiposMantenimiento
IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(250) NOT NULL,

        CONSTRAINT PK_TiposMantenimiento PRIMARY KEY CLUSTERED (Id ASC),
        CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
    );
END
GO

-- 3. Tabla Mantenimientos (Relaciones 1:N con Vehiculos y TiposMantenimiento)
IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos
    (
        Id INT IDENTITY(1,1) NOT NULL,
        IdVehiculo INT NOT NULL,
        IdTipoMantenimiento INT NOT NULL,
        Fecha DATE NOT NULL,
        Hora TIME NOT NULL,
        Kilometraje INT NOT NULL,
        Estado NVARCHAR(40) NOT NULL,
        Observaciones NVARCHAR(500) NULL,

        CONSTRAINT PK_Mantenimientos PRIMARY KEY CLUSTERED (Id ASC),
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo)
            REFERENCES dbo.Vehiculos (Id),
        CONSTRAINT FK_Mantenimientos_TiposMantenimiento FOREIGN KEY (IdTipoMantenimiento)
            REFERENCES dbo.TiposMantenimiento (Id),
        CONSTRAINT CK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0)
    );
END
GO

-- Datos iniciales: al menos 5 vehículos
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos)
BEGIN
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
    VALUES
        (N'PBC-1021', N'Toyota', N'Corolla', 2020, 48500),
        (N'GBA-4582', N'Hyundai', N'Tucson', 2022, 31200),
        (N'ABC-7890', N'Chevrolet', N'Sail', 2019, 76400),
        (N'QWE-3344', N'Kia', N'Sportage', 2023, 19800),
        (N'LTX-9012', N'Nissan', N'Sentra', 2021, 54100);
END
GO

-- Datos iniciales: al menos 5 tipos de mantenimiento
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento)
BEGIN
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
    VALUES
        (N'Cambio de aceite y filtro', N'Reemplazo de aceite de motor y filtro de aceite.'),
        (N'Revisión de frenos', N'Inspección de pastillas, discos y líquido de frenos.'),
        (N'Alineación y balanceo', N'Ajuste de ángulos de dirección y balanceo de ruedas.'),
        (N'Mantenimiento preventivo general', N'Revisión integral de niveles, bandas, batería y filtros.'),
        (N'Diagnóstico electrónico', N'Escaneo computarizado de sensores y sistemas del vehículo.');
END
GO