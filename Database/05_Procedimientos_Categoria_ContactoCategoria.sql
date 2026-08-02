/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    ARCHIVO: 05_Procedimientos_Categoria_ContactoCategoria.sql
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Crea o actualiza los siete procedimientos almacenados correspondientes
    a los módulos de categorías y asignación de categorías a contactos.

    PROCEDIMIENTOS:
        1. dbo.sp_Categoria_Insertar
        2. dbo.sp_Categoria_Actualizar
        3. dbo.sp_Categoria_Eliminar
        4. dbo.sp_Categoria_Listar
        5. dbo.sp_ContactoCategoria_Asignar
        6. dbo.sp_ContactoCategoria_Eliminar
        7. dbo.sp_ContactoCategoria_ListarPorContacto

    CONSIDERACIONES:
        - Todos los accesos se realizan mediante procedimientos almacenados.
        - Se utiliza CREATE OR ALTER para permitir la reejecución del script.
        - Las operaciones de escritura usan transacciones y manejo de errores.
        - No se permite duplicar el nombre de una categoría.
        - No se permite asignar dos veces la misma categoría a un contacto.
        - No se utiliza SELECT *.
==============================================================================*/

USE AgendaElectronica2DB;
GO


/*==============================================================================
    1. PROCEDIMIENTO: sp_Categoria_Insertar

    PROPÓSITO:
    Registra una nueva categoría y devuelve el identificador generado mediante
    el parámetro de salida @IdCategoria.

    REGLAS:
        - El nombre es obligatorio.
        - No puede existir otra categoría con el mismo nombre.
        - El color hexadecimal es opcional.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Insertar
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @ColorHexadecimal NVARCHAR(7) = NULL,
    @IdCategoria INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));
    SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), N'');
    SET @ColorHexadecimal = NULLIF(UPPER(LTRIM(RTRIM(@ColorHexadecimal))), N'');

    IF @Nombre IS NULL OR @Nombre = N''
        THROW 50057, N'El nombre de la categoría es obligatorio.', 1;

    IF @ColorHexadecimal IS NOT NULL
       AND
       (
           LEN(@ColorHexadecimal) <> 7
           OR LEFT(@ColorHexadecimal, 1) <> N'#'
           OR SUBSTRING(@ColorHexadecimal, 2, 6) LIKE N'%[^0-9A-F]%'
       )
        THROW 50058, N'El color debe utilizar el formato hexadecimal #RRGGBB.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE Nombre = @Nombre
    )
        THROW 50059, N'Ya existe una categoría con el nombre indicado.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Categoria
        (
            Nombre,
            Descripcion,
            ColorHexadecimal
        )
        VALUES
        (
            @Nombre,
            @Descripcion,
            @ColorHexadecimal
        );

        SET @IdCategoria = CONVERT(INT, SCOPE_IDENTITY());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    2. PROCEDIMIENTO: sp_Categoria_Actualizar

    PROPÓSITO:
    Modifica el nombre, la descripción y el color de una categoría existente.

    REGLAS:
        - La categoría debe existir.
        - El nombre es obligatorio.
        - No puede existir otra categoría con el mismo nombre.
        - El color hexadecimal es opcional.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Actualizar
    @IdCategoria INT,
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @ColorHexadecimal NVARCHAR(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));
    SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), N'');
    SET @ColorHexadecimal = NULLIF(UPPER(LTRIM(RTRIM(@ColorHexadecimal))), N'');

    IF @IdCategoria <= 0
        THROW 50060, N'El identificador de la categoría no es válido.', 1;

    IF @Nombre IS NULL OR @Nombre = N''
        THROW 50061, N'El nombre de la categoría es obligatorio.', 1;

    IF @ColorHexadecimal IS NOT NULL
       AND
       (
           LEN(@ColorHexadecimal) <> 7
           OR LEFT(@ColorHexadecimal, 1) <> N'#'
           OR SUBSTRING(@ColorHexadecimal, 2, 6) LIKE N'%[^0-9A-F]%'
       )
        THROW 50062, N'El color debe utilizar el formato hexadecimal #RRGGBB.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE IdCategoria = @IdCategoria
    )
        THROW 50063, N'La categoría indicada no existe.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE Nombre = @Nombre
          AND IdCategoria <> @IdCategoria
    )
        THROW 50064, N'Ya existe otra categoría con el nombre indicado.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Categoria
        SET
            Nombre = @Nombre,
            Descripcion = @Descripcion,
            ColorHexadecimal = @ColorHexadecimal
        WHERE IdCategoria = @IdCategoria;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    3. PROCEDIMIENTO: sp_Categoria_Eliminar

    PROPÓSITO:
    Elimina una categoría. Las asignaciones existentes en ContactoCategoria
    se eliminan mediante la relación configurada con ON DELETE CASCADE.

    REGLAS:
        - La categoría debe existir.
        - La eliminación no afecta los contactos.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Eliminar
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdCategoria <= 0
        THROW 50065, N'El identificador de la categoría no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE IdCategoria = @IdCategoria
    )
        THROW 50066, N'La categoría indicada no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.Categoria
        WHERE IdCategoria = @IdCategoria;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    4. PROCEDIMIENTO: sp_Categoria_Listar

    PROPÓSITO:
    Devuelve todas las categorías disponibles junto con la cantidad de contactos
    asignados a cada una.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Listar
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT
            c.IdCategoria,
            c.Nombre,
            c.Descripcion,
            c.ColorHexadecimal,
            c.FechaCreacion,
            COUNT_BIG(cc.IdContacto) AS CantidadContactos
        FROM dbo.Categoria AS c
        LEFT JOIN dbo.ContactoCategoria AS cc
            ON cc.IdCategoria = c.IdCategoria
        GROUP BY
            c.IdCategoria,
            c.Nombre,
            c.Descripcion,
            c.ColorHexadecimal,
            c.FechaCreacion
        ORDER BY
            c.Nombre ASC,
            c.IdCategoria ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    5. PROCEDIMIENTO: sp_ContactoCategoria_Asignar

    PROPÓSITO:
    Asigna una categoría existente a un contacto existente.

    REGLAS:
        - El contacto debe existir.
        - La categoría debe existir.
        - La misma categoría no puede asignarse dos veces al mismo contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_ContactoCategoria_Asignar
    @IdContacto INT,
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdContacto <= 0
        THROW 50067, N'El identificador del contacto no es válido.', 1;

    IF @IdCategoria <= 0
        THROW 50068, N'El identificador de la categoría no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50069, N'El contacto indicado no existe.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE IdCategoria = @IdCategoria
    )
        THROW 50070, N'La categoría indicada no existe.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.ContactoCategoria
        WHERE IdContacto = @IdContacto
          AND IdCategoria = @IdCategoria
    )
        THROW 50071, N'La categoría ya está asignada al contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.ContactoCategoria
        (
            IdContacto,
            IdCategoria
        )
        VALUES
        (
            @IdContacto,
            @IdCategoria
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    6. PROCEDIMIENTO: sp_ContactoCategoria_Eliminar

    PROPÓSITO:
    Elimina una categoría específica de un contacto sin eliminar ninguna
    de las dos entidades relacionadas.

    REGLAS:
        - El contacto debe existir.
        - La categoría debe existir.
        - La asignación debe existir.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_ContactoCategoria_Eliminar
    @IdContacto INT,
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdContacto <= 0
        THROW 50072, N'El identificador del contacto no es válido.', 1;

    IF @IdCategoria <= 0
        THROW 50073, N'El identificador de la categoría no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50074, N'El contacto indicado no existe.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Categoria
        WHERE IdCategoria = @IdCategoria
    )
        THROW 50075, N'La categoría indicada no existe.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.ContactoCategoria
        WHERE IdContacto = @IdContacto
          AND IdCategoria = @IdCategoria
    )
        THROW 50076, N'La categoría no está asignada al contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.ContactoCategoria
        WHERE IdContacto = @IdContacto
          AND IdCategoria = @IdCategoria;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    7. PROCEDIMIENTO: sp_ContactoCategoria_ListarPorContacto

    PROPÓSITO:
    Devuelve todas las categorías asignadas a un contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_ContactoCategoria_ListarPorContacto
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdContacto <= 0
        THROW 50077, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50078, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        SELECT
            c.IdCategoria,
            c.Nombre,
            c.Descripcion,
            c.ColorHexadecimal,
            cc.FechaAsignacion
        FROM dbo.ContactoCategoria AS cc
        INNER JOIN dbo.Categoria AS c
            ON c.IdCategoria = cc.IdCategoria
        WHERE cc.IdContacto = @IdContacto
        ORDER BY
            c.Nombre ASC,
            c.IdCategoria ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    CONFIRMACIÓN
==============================================================================*/

PRINT N'Los 7 procedimientos almacenados de los módulos Categoria y ContactoCategoria fueron creados o actualizados correctamente.';
GO