/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    ARCHIVO: 04_Procedimientos_CorreoContacto.sql
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Crea o actualiza los cinco procedimientos almacenados correspondientes
    al módulo de correos electrónicos de contacto.

    PROCEDIMIENTOS:
        1. dbo.sp_CorreoContacto_Insertar
        2. dbo.sp_CorreoContacto_Actualizar
        3. dbo.sp_CorreoContacto_Eliminar
        4. dbo.sp_CorreoContacto_ListarPorContacto
        5. dbo.sp_CorreoContacto_EstablecerPrincipal

    CONSIDERACIONES:
        - Todos los accesos se realizan mediante procedimientos almacenados.
        - Se utiliza CREATE OR ALTER para permitir la reejecución del script.
        - Las operaciones de escritura usan transacciones y manejo de errores.
        - Se garantiza que, si un contacto tiene correos electrónicos, uno de
          ellos quede establecido como principal.
        - No se utiliza SELECT *.
==============================================================================*/

USE AgendaElectronica2DB;
GO


/*==============================================================================
    1. PROCEDIMIENTO: sp_CorreoContacto_Insertar

    PROPÓSITO:
    Registra un correo electrónico para un contacto y devuelve el identificador
    generado mediante el parámetro de salida @IdCorreoContacto.

    REGLAS:
        - El contacto debe existir.
        - El correo electrónico no puede estar vacío.
        - El tipo de correo no puede estar vacío.
        - Un contacto no puede registrar dos veces el mismo correo.
        - El primer correo del contacto se establece automáticamente como
          principal.
        - Si el nuevo correo se marca como principal, se desmarcan los demás.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_CorreoContacto_Insertar
    @IdContacto INT,
    @CorreoElectronico NVARCHAR(150),
    @TipoCorreo NVARCHAR(30),
    @EsPrincipal BIT = 0,
    @IdCorreoContacto INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @CorreoElectronico = LOWER(LTRIM(RTRIM(@CorreoElectronico)));
    SET @TipoCorreo = LTRIM(RTRIM(@TipoCorreo));

    IF @IdContacto <= 0
        THROW 50039, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50040, N'El contacto indicado no existe.', 1;

    IF @CorreoElectronico IS NULL OR @CorreoElectronico = N''
        THROW 50041, N'El correo electrónico es obligatorio.', 1;

    IF @TipoCorreo IS NULL OR @TipoCorreo = N''
        THROW 50042, N'El tipo de correo es obligatorio.', 1;

    IF @CorreoElectronico NOT LIKE N'%_@_%._%'
        THROW 50043, N'El formato del correo electrónico no es válido.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CorreoContacto
        WHERE IdContacto = @IdContacto
          AND CorreoElectronico = @CorreoElectronico
    )
        THROW 50044, N'El correo electrónico ya está registrado para este contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.CorreoContacto
            WHERE IdContacto = @IdContacto
        )
        BEGIN
            SET @EsPrincipal = 1;
        END;

        IF @EsPrincipal = 1
        BEGIN
            UPDATE dbo.CorreoContacto
            SET EsPrincipal = 0
            WHERE IdContacto = @IdContacto
              AND EsPrincipal = 1;
        END;

        INSERT INTO dbo.CorreoContacto
        (
            IdContacto,
            CorreoElectronico,
            TipoCorreo,
            EsPrincipal
        )
        VALUES
        (
            @IdContacto,
            @CorreoElectronico,
            @TipoCorreo,
            @EsPrincipal
        );

        SET @IdCorreoContacto = CONVERT(INT, SCOPE_IDENTITY());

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
    2. PROCEDIMIENTO: sp_CorreoContacto_Actualizar

    PROPÓSITO:
    Modifica la dirección, el tipo y el estado principal de un correo existente.

    REGLAS:
        - El correo debe existir.
        - La dirección y el tipo no pueden estar vacíos.
        - No se permite duplicar la dirección dentro del mismo contacto.
        - Si se marca como principal, se desmarcan los demás correos.
        - Si después de la actualización no queda un correo principal,
          se establece automáticamente uno de los correos del contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_CorreoContacto_Actualizar
    @IdCorreoContacto INT,
    @CorreoElectronico NVARCHAR(150),
    @TipoCorreo NVARCHAR(30),
    @EsPrincipal BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @CorreoElectronico = LOWER(LTRIM(RTRIM(@CorreoElectronico)));
    SET @TipoCorreo = LTRIM(RTRIM(@TipoCorreo));

    IF @IdCorreoContacto <= 0
        THROW 50045, N'El identificador del correo no es válido.', 1;

    IF @CorreoElectronico IS NULL OR @CorreoElectronico = N''
        THROW 50046, N'El correo electrónico es obligatorio.', 1;

    IF @TipoCorreo IS NULL OR @TipoCorreo = N''
        THROW 50047, N'El tipo de correo es obligatorio.', 1;

    IF @CorreoElectronico NOT LIKE N'%_@_%._%'
        THROW 50048, N'El formato del correo electrónico no es válido.', 1;

    DECLARE @IdContacto INT;

    SELECT
        @IdContacto = IdContacto
    FROM dbo.CorreoContacto
    WHERE IdCorreoContacto = @IdCorreoContacto;

    IF @IdContacto IS NULL
        THROW 50049, N'El correo indicado no existe.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CorreoContacto
        WHERE IdContacto = @IdContacto
          AND CorreoElectronico = @CorreoElectronico
          AND IdCorreoContacto <> @IdCorreoContacto
    )
        THROW 50050, N'El correo electrónico ya está registrado para este contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @EsPrincipal = 1
        BEGIN
            UPDATE dbo.CorreoContacto
            SET EsPrincipal = 0
            WHERE IdContacto = @IdContacto
              AND IdCorreoContacto <> @IdCorreoContacto
              AND EsPrincipal = 1;
        END;

        UPDATE dbo.CorreoContacto
        SET
            CorreoElectronico = @CorreoElectronico,
            TipoCorreo = @TipoCorreo,
            EsPrincipal = @EsPrincipal
        WHERE IdCorreoContacto = @IdCorreoContacto;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.CorreoContacto
            WHERE IdContacto = @IdContacto
              AND EsPrincipal = 1
        )
        BEGIN
            UPDATE dbo.CorreoContacto
            SET EsPrincipal = 1
            WHERE IdCorreoContacto =
            (
                SELECT TOP (1)
                    IdCorreoContacto
                FROM dbo.CorreoContacto
                WHERE IdContacto = @IdContacto
                ORDER BY IdCorreoContacto ASC
            );
        END;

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
    3. PROCEDIMIENTO: sp_CorreoContacto_Eliminar

    PROPÓSITO:
    Elimina un correo electrónico específico.

    REGLAS:
        - El correo debe existir.
        - Si se elimina el correo principal y quedan otros correos,
          se establece automáticamente otro como principal.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_CorreoContacto_Eliminar
    @IdCorreoContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdCorreoContacto <= 0
        THROW 50051, N'El identificador del correo no es válido.', 1;

    DECLARE
        @IdContacto INT,
        @EraPrincipal BIT;

    SELECT
        @IdContacto = IdContacto,
        @EraPrincipal = EsPrincipal
    FROM dbo.CorreoContacto
    WHERE IdCorreoContacto = @IdCorreoContacto;

    IF @IdContacto IS NULL
        THROW 50052, N'El correo indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.CorreoContacto
        WHERE IdCorreoContacto = @IdCorreoContacto;

        IF @EraPrincipal = 1
           AND EXISTS
           (
               SELECT 1
               FROM dbo.CorreoContacto
               WHERE IdContacto = @IdContacto
           )
           AND NOT EXISTS
           (
               SELECT 1
               FROM dbo.CorreoContacto
               WHERE IdContacto = @IdContacto
                 AND EsPrincipal = 1
           )
        BEGIN
            UPDATE dbo.CorreoContacto
            SET EsPrincipal = 1
            WHERE IdCorreoContacto =
            (
                SELECT TOP (1)
                    IdCorreoContacto
                FROM dbo.CorreoContacto
                WHERE IdContacto = @IdContacto
                ORDER BY IdCorreoContacto ASC
            );
        END;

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
    4. PROCEDIMIENTO: sp_CorreoContacto_ListarPorContacto

    PROPÓSITO:
    Devuelve todos los correos electrónicos asociados con un contacto.
    El correo principal aparece primero.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_CorreoContacto_ListarPorContacto
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdContacto <= 0
        THROW 50053, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50054, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        SELECT
            c.IdCorreoContacto,
            c.IdContacto,
            c.CorreoElectronico,
            c.TipoCorreo,
            c.EsPrincipal,
            c.FechaCreacion
        FROM dbo.CorreoContacto AS c
        WHERE c.IdContacto = @IdContacto
        ORDER BY
            c.EsPrincipal DESC,
            c.IdCorreoContacto ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    5. PROCEDIMIENTO: sp_CorreoContacto_EstablecerPrincipal

    PROPÓSITO:
    Establece un correo como principal y desmarca cualquier otro correo
    principal perteneciente al mismo contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_CorreoContacto_EstablecerPrincipal
    @IdCorreoContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdCorreoContacto <= 0
        THROW 50055, N'El identificador del correo no es válido.', 1;

    DECLARE @IdContacto INT;

    SELECT
        @IdContacto = IdContacto
    FROM dbo.CorreoContacto
    WHERE IdCorreoContacto = @IdCorreoContacto;

    IF @IdContacto IS NULL
        THROW 50056, N'El correo indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.CorreoContacto
        SET EsPrincipal =
            CASE
                WHEN IdCorreoContacto = @IdCorreoContacto THEN 1
                ELSE 0
            END
        WHERE IdContacto = @IdContacto;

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
    CONFIRMACIÓN
==============================================================================*/

PRINT N'Los 5 procedimientos almacenados del módulo CorreoContacto fueron creados o actualizados correctamente.';
GO