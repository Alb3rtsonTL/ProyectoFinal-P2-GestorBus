
-- Sistema de Control de Autobuses
-- Script de Base de Datos Completo


USE master;
GO

-- Crear base de datos si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SistemaAutobuses')
BEGIN
    CREATE DATABASE SistemaAutobuses;
END
GO

USE SistemaAutobuses;
GO


-- TABLAS


-- Tabla Usuarios
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
        NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
        Contrasena NVARCHAR(255) NOT NULL,
        TipoUsuario NVARCHAR(20) NOT NULL CHECK (TipoUsuario IN ('Administrador', 'Usuario')),
        Activo BIT NOT NULL DEFAULT 1,
        FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Tabla Choferes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Choferes')
BEGIN
    CREATE TABLE Choferes (
        ChoferID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(50) NOT NULL,
        Apellido NVARCHAR(50) NOT NULL,
        FechaNacimiento DATE NOT NULL,
        Cedula NVARCHAR(20) NOT NULL UNIQUE,
        Disponible BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Tabla Autobuses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Autobuses')
BEGIN
    CREATE TABLE Autobuses (
        AutobusID INT IDENTITY(1,1) PRIMARY KEY,
        Marca NVARCHAR(50) NOT NULL,
        Modelo NVARCHAR(50) NOT NULL,
        Placa NVARCHAR(20) NOT NULL UNIQUE,
        Color NVARCHAR(30) NOT NULL,
        Anio INT NOT NULL,
        Disponible BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Tabla Rutas
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Rutas')
BEGIN
    CREATE TABLE Rutas (
        RutaID INT IDENTITY(1,1) PRIMARY KEY,
        NombreRuta NVARCHAR(100) NOT NULL UNIQUE,
        Disponible BIT NOT NULL DEFAULT 1,
        FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Tabla Asignaciones
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Asignaciones')
BEGIN
    CREATE TABLE Asignaciones (
        AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
        ChoferID INT NOT NULL FOREIGN KEY REFERENCES Choferes(ChoferID),
        AutobusID INT NOT NULL FOREIGN KEY REFERENCES Autobuses(AutobusID),
        RutaID INT NOT NULL FOREIGN KEY REFERENCES Rutas(RutaID),
        FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
        FechaFinalizacion DATETIME NULL,
        Activo BIT NOT NULL DEFAULT 1
    );
END
GO


-- PROCEDIMIENTOS ALMACENADOS - USUARIOS


-- SP: Validar Usuario
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ValidarUsuario')
    DROP PROCEDURE sp_ValidarUsuario;
GO

CREATE PROCEDURE sp_ValidarUsuario
    @NombreUsuario NVARCHAR(50),
    @Contrasena NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT UsuarioID, NombreUsuario, TipoUsuario, Activo
    FROM Usuarios
    WHERE NombreUsuario = @NombreUsuario 
        AND Contrasena = @Contrasena 
        AND Activo = 1;
END
GO

-- SP: Insertar Usuario
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_InsertarUsuario')
    DROP PROCEDURE sp_InsertarUsuario;
GO

CREATE PROCEDURE sp_InsertarUsuario
    @NombreUsuario NVARCHAR(50),
    @Contrasena NVARCHAR(255),
    @TipoUsuario NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Usuarios (NombreUsuario, Contrasena, TipoUsuario)
        VALUES (@NombreUsuario, @Contrasena, @TipoUsuario);
        
        SELECT SCOPE_IDENTITY() AS UsuarioID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO


-- PROCEDIMIENTOS ALMACENADOS - CHOFERES


-- SP: Insertar Chofer
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_InsertarChofer')
    DROP PROCEDURE sp_InsertarChofer;
GO

CREATE PROCEDURE sp_InsertarChofer
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Choferes (Nombre, Apellido, FechaNacimiento, Cedula)
        VALUES (@Nombre, @Apellido, @FechaNacimiento, @Cedula);
        
        SELECT SCOPE_IDENTITY() AS ChoferID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Actualizar Chofer
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ActualizarChofer')
    DROP PROCEDURE sp_ActualizarChofer;
GO

CREATE PROCEDURE sp_ActualizarChofer
    @ChoferID INT,
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Choferes
        SET Nombre = @Nombre,
            Apellido = @Apellido,
            FechaNacimiento = @FechaNacimiento,
            Cedula = @Cedula
        WHERE ChoferID = @ChoferID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Eliminar Chofer
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_EliminarChofer')
    DROP PROCEDURE sp_EliminarChofer;
GO

CREATE PROCEDURE sp_EliminarChofer
    @ChoferID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Verificar si tiene asignaciones activas
        IF EXISTS (SELECT 1 FROM Asignaciones WHERE ChoferID = @ChoferID AND Activo = 1)
        BEGIN
            RAISERROR('No se puede eliminar un chofer con asignaciones activas.', 16, 1);
            RETURN;
        END
        
        DELETE FROM Choferes WHERE ChoferID = @ChoferID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener Todos los Choferes
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerChoferes')
    DROP PROCEDURE sp_ObtenerChoferes;
GO

CREATE PROCEDURE sp_ObtenerChoferes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT ChoferID, Nombre, Apellido, FechaNacimiento, Cedula, Disponible, FechaRegistro
    FROM Choferes
    ORDER BY Apellido, Nombre;
END
GO

-- SP: Obtener Choferes Disponibles
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerChoferesDisponibles')
    DROP PROCEDURE sp_ObtenerChoferesDisponibles;
GO

CREATE PROCEDURE sp_ObtenerChoferesDisponibles
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT ChoferID, Nombre, Apellido, Cedula
    FROM Choferes
    WHERE Disponible = 1
    ORDER BY Apellido, Nombre;
END
GO


-- PROCEDIMIENTOS ALMACENADOS - AUTOBUSES


-- SP: Insertar Autobus
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_InsertarAutobus')
    DROP PROCEDURE sp_InsertarAutobus;
GO

CREATE PROCEDURE sp_InsertarAutobus
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Autobuses (Marca, Modelo, Placa, Color, Anio)
        VALUES (@Marca, @Modelo, @Placa, @Color, @Anio);
        
        SELECT SCOPE_IDENTITY() AS AutobusID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Actualizar Autobus
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ActualizarAutobus')
    DROP PROCEDURE sp_ActualizarAutobus;
GO

CREATE PROCEDURE sp_ActualizarAutobus
    @AutobusID INT,
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Autobuses
        SET Marca = @Marca,
            Modelo = @Modelo,
            Placa = @Placa,
            Color = @Color,
            Anio = @Anio
        WHERE AutobusID = @AutobusID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Eliminar Autobus
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_EliminarAutobus')
    DROP PROCEDURE sp_EliminarAutobus;
GO

CREATE PROCEDURE sp_EliminarAutobus
    @AutobusID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Verificar si tiene asignaciones activas
        IF EXISTS (SELECT 1 FROM Asignaciones WHERE AutobusID = @AutobusID AND Activo = 1)
        BEGIN
            RAISERROR('No se puede eliminar un autobús con asignaciones activas.', 16, 1);
            RETURN;
        END
        
        DELETE FROM Autobuses WHERE AutobusID = @AutobusID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener Todos los Autobuses
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerAutobuses')
    DROP PROCEDURE sp_ObtenerAutobuses;
GO

CREATE PROCEDURE sp_ObtenerAutobuses
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT AutobusID, Marca, Modelo, Placa, Color, Anio, Disponible, FechaRegistro
    FROM Autobuses
    ORDER BY Marca, Modelo;
END
GO

-- SP: Obtener Autobuses Disponibles
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerAutobusesDisponibles')
    DROP PROCEDURE sp_ObtenerAutobusesDisponibles;
GO

CREATE PROCEDURE sp_ObtenerAutobusesDisponibles
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT AutobusID, Marca, Modelo, Placa
    FROM Autobuses
    WHERE Disponible = 1
    ORDER BY Marca, Modelo;
END
GO


-- PROCEDIMIENTOS ALMACENADOS - RUTAS


-- SP: Insertar Ruta
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_InsertarRuta')
    DROP PROCEDURE sp_InsertarRuta;
GO

CREATE PROCEDURE sp_InsertarRuta
    @NombreRuta NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Rutas (NombreRuta)
        VALUES (@NombreRuta);
        
        SELECT SCOPE_IDENTITY() AS RutaID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Actualizar Ruta
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ActualizarRuta')
    DROP PROCEDURE sp_ActualizarRuta;
GO

CREATE PROCEDURE sp_ActualizarRuta
    @RutaID INT,
    @NombreRuta NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Rutas
        SET NombreRuta = @NombreRuta
        WHERE RutaID = @RutaID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Eliminar Ruta
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_EliminarRuta')
    DROP PROCEDURE sp_EliminarRuta;
GO

CREATE PROCEDURE sp_EliminarRuta
    @RutaID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Verificar si tiene asignaciones activas
        IF EXISTS (SELECT 1 FROM Asignaciones WHERE RutaID = @RutaID AND Activo = 1)
        BEGIN
            RAISERROR('No se puede eliminar una ruta con asignaciones activas.', 16, 1);
            RETURN;
        END
        
        DELETE FROM Rutas WHERE RutaID = @RutaID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener Todas las Rutas
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerRutas')
    DROP PROCEDURE sp_ObtenerRutas;
GO

CREATE PROCEDURE sp_ObtenerRutas
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT RutaID, NombreRuta, Disponible, FechaCreacion
    FROM Rutas
    ORDER BY NombreRuta;
END
GO

-- SP: Obtener Rutas Disponibles
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerRutasDisponibles')
    DROP PROCEDURE sp_ObtenerRutasDisponibles;
GO

CREATE PROCEDURE sp_ObtenerRutasDisponibles
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT RutaID, NombreRuta
    FROM Rutas
    WHERE Disponible = 1
    ORDER BY NombreRuta;
END
GO


-- PROCEDIMIENTOS ALMACENADOS - ASIGNACIONES


-- SP: Insertar Asignación
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_InsertarAsignacion')
    DROP PROCEDURE sp_InsertarAsignacion;
GO

CREATE PROCEDURE sp_InsertarAsignacion
    @ChoferID INT,
    @AutobusID INT,
    @RutaID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Verificar disponibilidad del chofer
        IF NOT EXISTS (SELECT 1 FROM Choferes WHERE ChoferID = @ChoferID AND Disponible = 1)
        BEGIN
            ROLLBACK;
            RAISERROR('El chofer no está disponible.', 16, 1);
            RETURN;
        END
        
        -- Verificar disponibilidad del autobús
        IF NOT EXISTS (SELECT 1 FROM Autobuses WHERE AutobusID = @AutobusID AND Disponible = 1)
        BEGIN
            ROLLBACK;
            RAISERROR('El autobús no está disponible.', 16, 1);
            RETURN;
        END
        
        -- Verificar disponibilidad de la ruta
        IF NOT EXISTS (SELECT 1 FROM Rutas WHERE RutaID = @RutaID AND Disponible = 1)
        BEGIN
            ROLLBACK;
            RAISERROR('La ruta no está disponible.', 16, 1);
            RETURN;
        END
        
        -- Insertar asignación
        INSERT INTO Asignaciones (ChoferID, AutobusID, RutaID)
        VALUES (@ChoferID, @AutobusID, @RutaID);
        
        -- Marcar como no disponibles
        UPDATE Choferes SET Disponible = 0 WHERE ChoferID = @ChoferID;
        UPDATE Autobuses SET Disponible = 0 WHERE AutobusID = @AutobusID;
        UPDATE Rutas SET Disponible = 0 WHERE RutaID = @RutaID;
        
        COMMIT;
        
        SELECT SCOPE_IDENTITY() AS AsignacionID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- SP: Finalizar Asignación
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_FinalizarAsignacion')
    DROP PROCEDURE sp_FinalizarAsignacion;
GO

CREATE PROCEDURE sp_FinalizarAsignacion
    @AsignacionID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @ChoferID INT, @AutobusID INT, @RutaID INT;
        
        -- Obtener IDs de la asignación
        SELECT @ChoferID = ChoferID, @AutobusID = AutobusID, @RutaID = RutaID
        FROM Asignaciones
        WHERE AsignacionID = @AsignacionID AND Activo = 1;
        
        IF @ChoferID IS NULL
        BEGIN
            ROLLBACK;
            RAISERROR('La asignación no existe o ya fue finalizada.', 16, 1);
            RETURN;
        END
        
        -- Finalizar asignación
        UPDATE Asignaciones
        SET Activo = 0, FechaFinalizacion = GETDATE()
        WHERE AsignacionID = @AsignacionID;
        
        -- Marcar como disponibles
        UPDATE Choferes SET Disponible = 1 WHERE ChoferID = @ChoferID;
        UPDATE Autobuses SET Disponible = 1 WHERE AutobusID = @AutobusID;
        UPDATE Rutas SET Disponible = 1 WHERE RutaID = @RutaID;
        
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH
END
GO

-- SP: Obtener Asignaciones
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'sp_ObtenerAsignaciones')
    DROP PROCEDURE sp_ObtenerAsignaciones;
GO

CREATE PROCEDURE sp_ObtenerAsignaciones
    @SoloActivas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.AsignacionID,
        a.ChoferID,
        c.Nombre + ' ' + c.Apellido AS NombreChofer,
        c.Cedula AS CedulaChofer,
        a.AutobusID,
        au.Marca + ' ' + au.Modelo AS DescripcionAutobus,
        au.Placa,
        a.RutaID,
        r.NombreRuta,
        a.FechaAsignacion,
        a.FechaFinalizacion,
        a.Activo
    FROM Asignaciones a
    INNER JOIN Choferes c ON a.ChoferID = c.ChoferID
    INNER JOIN Autobuses au ON a.AutobusID = au.AutobusID
    INNER JOIN Rutas r ON a.RutaID = r.RutaID
    WHERE (@SoloActivas = 0 OR a.Activo = 1)
    ORDER BY a.FechaAsignacion DESC;
END
GO


-- DATOS INICIALES

-- Insertar usuarios 
INSERT INTO Usuarios (NombreUsuario, Contrasena, TipoUsuario)
VALUES
('admin', 'admin123', 'Administrador'), -- Administrador por defecto
('usuario', 'usuario123', 'Usuario'); -- Usuario genérico por defecto
GO

-- Insertar rutas 
INSERT INTO Rutas (NombreRuta) 
VALUES 
('Villa Mella'),
('Sabana Perdida'),
('La Charle'),
('La Churchill'),
('Puente Juan Carlos'),
('Los Mina'),
('Herrera'),
('Cristo Rey');
GO

-- TABLA Choferes
INSERT INTO Choferes (Nombre, Apellido, FechaNacimiento, Cedula, Disponible)
VALUES
('Juan','Perez','1985-01-15','001-0000001-1',1),
('Carlos','Gomez','1980-03-22','001-0000002-2',1),
('Luis','Martinez','1990-06-10','001-0000003-3',1),
('Pedro','Ramirez','1987-09-05','001-0000004-4',1),
('Jose','Lopez','1979-12-18','001-0000005-5',1),
('Miguel','Santos','1992-02-25','001-0000006-6',1),
('Rafael','Diaz','1984-07-30','001-0000007-7',1),
('Andres','Torres','1989-11-08','001-0000008-8',1);

-- INSERTS TABLA Autobuses
INSERT INTO Autobuses (Marca, Modelo, Placa, Color, Anio, Disponible)
VALUES
('Toyota','Coaster','ABC-101','Blanco',2018,1),
('Hyundai','County','ABC-102','Azul',2019,1),
('Mercedes','Sprinter','ABC-103','Gris',2020,1),
('Isuzu','NQR','ABC-104','Rojo',2017,1),
('Volvo','9700','ABC-105','Negro',2021,1),
('Scania','K360','ABC-106','Blanco',2022,1),
('Hino','RK8','ABC-107','Verde',2016,1),
('Ford','Transit','ABC-108','Amarillo',2019,1);

-- INSERTS TABLA Rutas
INSERT INTO Rutas (NombreRuta, Disponible)
VALUES
('Ruta Centro',1),
('Ruta Norte',1),
('Ruta Sur',1),
('Ruta Este',1),
('Ruta Oeste',1),
('Ruta Universitaria',1),
('Ruta Industrial',1),
('Ruta Aeropuerto',1);

-- INSERTS TABLA Asignaciones
INSERT INTO Asignaciones (ChoferID, AutobusID, RutaID, Activo)
VALUES
(1,1,1,1),
(2,2,2,1),
(3,3,3,1),
(4,4,4,1),
(5,5,5,1),
(6,6,6,1),
(7,7,7,1),
(8,8,8,1);


PRINT '...Base de datos creada exitosamente con todos los procedimientos almacenados.';
PRINT '...Usuarios, Rutas, Choferes, Autobuses, Rutas y Asignaciones... Cargadas';
GO