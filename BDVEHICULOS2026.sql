USE master;
GO

IF DB_ID('BDVEHICULOS2026') IS NULL
BEGIN
    CREATE DATABASE BDVEHICULOS2026;
END;
GO

USE BDVEHICULOS2026;
GO

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Placa VARCHAR(10) NOT NULL,
        Marca VARCHAR(60) NOT NULL,
        Modelo VARCHAR(60) NOT NULL,
        Anio INT NOT NULL,
        Precio DECIMAL(10,2) NOT NULL,
        Estado VARCHAR(20) NOT NULL
    );
END;
GO

SELECT * FROM dbo.Vehiculos;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Anio IS NULL OR @Anio < 1900
        OR @Anio > YEAR(GETDATE()) + 1
        THROW 50001, 'El año del vehículo no es válido.', 1;

    IF @Precio IS NULL OR @Precio <= 0
        THROW 50002, 'El precio debe ser mayor que cero.', 1;

    IF @Estado IS NULL OR @Estado NOT IN
        ('Disponible', 'Reservado', 'Mantenimiento')
        THROW 50003, 'El estado no es válido.', 1;

    INSERT INTO dbo.Vehiculos
        (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES
        (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);

    RETURN @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Anio IS NULL OR @Anio < 1900
        OR @Anio > YEAR(GETDATE()) + 1
        THROW 50001, 'El año del vehículo no es válido.', 1;

    IF @Precio IS NULL OR @Precio <= 0
        THROW 50002, 'El precio debe ser mayor que cero.', 1;

    IF @Estado IS NULL OR @Estado NOT IN
        ('Disponible', 'Reservado', 'Mantenimiento')
        THROW 50003, 'El estado no es válido.', 1;

    UPDATE dbo.Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;

    RETURN @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Vehiculos
    WHERE Id = @Id;

    RETURN @@ROWCOUNT;
END;
GO

EXEC dbo.usp_ListarVehiculos;
GO


CREATE OR ALTER PROCEDURE dbo.usp_ObtenerVehiculoPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_BuscarVehiculos
    @Marca VARCHAR(60) = NULL,
    @Modelo VARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE
        (@Marca IS NULL OR Marca LIKE '%' + @Marca + '%')
        AND
        (@Modelo IS NULL OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
        AND Estado = 'Disponible';

    RETURN @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_FinalizarReserva
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
        AND Estado = 'Reservado';

    RETURN @@ROWCOUNT;
END;
GO

SELECT name AS Procedimiento
FROM sys.procedures
ORDER BY name;
GO

SELECT * FROM dbo.Vehiculos;
GO
