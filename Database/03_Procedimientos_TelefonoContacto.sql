/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    ARCHIVO: 03_Procedimientos_TelefonoContacto.sql
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Crea o actualiza los cinco procedimientos almacenados correspondientes
    al módulo de teléfonos de contacto.

    PROCEDIMIENTOS:
        1. dbo.sp_TelefonoContacto_Insertar
        2. dbo.sp_TelefonoContacto_Actualizar
        3. dbo.sp_TelefonoContacto_Eliminar
        4. dbo.sp_TelefonoContacto_ListarPorContacto
        5. dbo.sp_TelefonoContacto_EstablecerPrincipal

    CONSIDERACIONES:
        - Todos los accesos se realizan mediante procedimientos almacenados.
        - Se utiliza CREATE OR ALTER para permitir la reejecución del script.
        - Las operaciones de escritura usan transacciones y manejo de errores.
        - Se garantiza que, si un contacto tiene teléfonos, uno de ellos quede
          establecido como principal.
        - No se utiliza SELECT *.
==============================================================================*/

USE AgendaElectronica2DB;
GO


/*==============================================================================
    1. PROCEDIMIENTO: sp_TelefonoContacto_Insertar

    PROPÓSITO:
    Registra un teléfono para un contacto y devuelve el identificador generado
    mediante el parámetro de salida @IdTelefonoContacto.

    REGLAS:
        - El contacto debe existir.
        - El número no puede estar vacío.
        - Un contacto no puede registrar dos veces el mismo número.
        - El primer teléfono del contacto se establece automáticamente como
          principal.
        - Si el nuevo teléfono se marca como principal, se desmarcan los demás.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_TelefonoContacto_Insertar
    @IdContacto INT,
    @Numero NVARCHAR(25),
    @TipoTelefono NVARCHAR(30),
    @EsPrincipal BIT = 0,
    @IdTelefonoContacto INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Numero = LTRIM(RTRIM(@Numero));
    SET @TipoTelefono = LTRIM(RTRIM(@TipoTelefono));

    IF @IdContacto <= 0
        THROW 50023, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50024, N'El contacto indicado no existe.', 1;

    IF @Numero IS NULL OR @Numero = N''
        THROW 50025, N'El número de teléfono es obligatorio.', 1;

    IF @TipoTelefono IS NULL OR @TipoTelefono = N''
        THROW 50026, N'El tipo de teléfono es obligatorio.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.TelefonoContacto
        WHERE IdContacto = @IdContacto
          AND Numero = @Numero
    )
        THROW 50027, N'El número de teléfono ya está registrado para este contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.TelefonoContacto
            WHERE IdContacto = @IdContacto
        )
        BEGIN
            SET @EsPrincipal = 1;
        END;

        IF @EsPrincipal = 1
        BEGIN
            UPDATE dbo.TelefonoContacto
            SET EsPrincipal = 0
            WHERE IdContacto = @IdContacto
              AND EsPrincipal = 1;
        END;

        INSERT INTO dbo.TelefonoContacto
        (
            IdContacto,
            Numero,
            TipoTelefono,
            EsPrincipal
        )
        VALUES
        (
            @IdContacto,
            @Numero,
            @TipoTelefono,
            @EsPrincipal
        );

        SET @IdTelefonoContacto = CONVERT(INT, SCOPE_IDENTITY());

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
    2. PROCEDIMIENTO: sp_TelefonoContacto_Actualizar

    PROPÓSITO:
    Modifica el número, el tipo y el estado principal de un teléfono existente.

    REGLAS:
        - El teléfono debe existir.
        - El número no puede estar vacío.
        - No se permite duplicar el número dentro del mismo contacto.
        - Si se marca como principal, se desmarcan los demás teléfonos.
        - Si después de la actualización no queda un teléfono principal,
          se establece automáticamente uno de los teléfonos del contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_TelefonoContacto_Actualizar
    @IdTelefonoContacto INT,
    @Numero NVARCHAR(25),
    @TipoTelefono NVARCHAR(30),
    @EsPrincipal BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Numero = LTRIM(RTRIM(@Numero));
    SET @TipoTelefono = LTRIM(RTRIM(@TipoTelefono));

    IF @IdTelefonoContacto <= 0
        THROW 50028, N'El identificador del teléfono no es válido.', 1;

    IF @Numero IS NULL OR @Numero = N''
        THROW 50029, N'El número de teléfono es obligatorio.', 1;

    IF @TipoTelefono IS NULL OR @TipoTelefono = N''
        THROW 50030, N'El tipo de teléfono es obligatorio.', 1;

    DECLARE @IdContacto INT;

    SELECT
        @IdContacto = IdContacto
    FROM dbo.TelefonoContacto
    WHERE IdTelefonoContacto = @IdTelefonoContacto;

    IF @IdContacto IS NULL
        THROW 50031, N'El teléfono indicado no existe.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.TelefonoContacto
        WHERE IdContacto = @IdContacto
          AND Numero = @Numero
          AND IdTelefonoContacto <> @IdTelefonoContacto
    )
        THROW 50032, N'El número de teléfono ya está registrado para este contacto.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @EsPrincipal = 1
        BEGIN
            UPDATE dbo.TelefonoContacto
            SET EsPrincipal = 0
            WHERE IdContacto = @IdContacto
              AND IdTelefonoContacto <> @IdTelefonoContacto
              AND EsPrincipal = 1;
        END;

        UPDATE dbo.TelefonoContacto
        SET
            Numero = @Numero,
            TipoTelefono = @TipoTelefono,
            EsPrincipal = @EsPrincipal
        WHERE IdTelefonoContacto = @IdTelefonoContacto;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.TelefonoContacto
            WHERE IdContacto = @IdContacto
              AND EsPrincipal = 1
        )
        BEGIN
            UPDATE dbo.TelefonoContacto
            SET EsPrincipal = 1
            WHERE IdTelefonoContacto =
            (
                SELECT TOP (1)
                    IdTelefonoContacto
                FROM dbo.TelefonoContacto
                WHERE IdContacto = @IdContacto
                ORDER BY IdTelefonoContacto ASC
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
    3. PROCEDIMIENTO: sp_TelefonoContacto_Eliminar

    PROPÓSITO:
    Elimina un teléfono específico.

    REGLAS:
        - El teléfono debe existir.
        - Si se elimina el teléfono principal y quedan otros teléfonos,
          se establece automáticamente otro como principal.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_TelefonoContacto_Eliminar
    @IdTelefonoContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdTelefonoContacto <= 0
        THROW 50033, N'El identificador del teléfono no es válido.', 1;

    DECLARE
        @IdContacto INT,
        @EraPrincipal BIT;

    SELECT
        @IdContacto = IdContacto,
        @EraPrincipal = EsPrincipal
    FROM dbo.TelefonoContacto
    WHERE IdTelefonoContacto = @IdTelefonoContacto;

    IF @IdContacto IS NULL
        THROW 50034, N'El teléfono indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.TelefonoContacto
        WHERE IdTelefonoContacto = @IdTelefonoContacto;

        IF @EraPrincipal = 1
           AND EXISTS
           (
               SELECT 1
               FROM dbo.TelefonoContacto
               WHERE IdContacto = @IdContacto
           )
           AND NOT EXISTS
           (
               SELECT 1
               FROM dbo.TelefonoContacto
               WHERE IdContacto = @IdContacto
                 AND EsPrincipal = 1
           )
        BEGIN
            UPDATE dbo.TelefonoContacto
            SET EsPrincipal = 1
            WHERE IdTelefonoContacto =
            (
                SELECT TOP (1)
                    IdTelefonoContacto
                FROM dbo.TelefonoContacto
                WHERE IdContacto = @IdContacto
                ORDER BY IdTelefonoContacto ASC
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
    4. PROCEDIMIENTO: sp_TelefonoContacto_ListarPorContacto

    PROPÓSITO:
    Devuelve todos los teléfonos asociados con un contacto. El teléfono
    principal aparece primero.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_TelefonoContacto_ListarPorContacto
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdContacto <= 0
        THROW 50035, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50036, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        SELECT
            t.IdTelefonoContacto,
            t.IdContacto,
            t.Numero,
            t.TipoTelefono,
            t.EsPrincipal,
            t.FechaCreacion
        FROM dbo.TelefonoContacto AS t
        WHERE t.IdContacto = @IdContacto
        ORDER BY
            t.EsPrincipal DESC,
            t.IdTelefonoContacto ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    5. PROCEDIMIENTO: sp_TelefonoContacto_EstablecerPrincipal

    PROPÓSITO:
    Establece un teléfono como principal y desmarca cualquier otro teléfono
    principal perteneciente al mismo contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_TelefonoContacto_EstablecerPrincipal
    @IdTelefonoContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdTelefonoContacto <= 0
        THROW 50037, N'El identificador del teléfono no es válido.', 1;

    DECLARE @IdContacto INT;

    SELECT
        @IdContacto = IdContacto
    FROM dbo.TelefonoContacto
    WHERE IdTelefonoContacto = @IdTelefonoContacto;

    IF @IdContacto IS NULL
        THROW 50038, N'El teléfono indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.TelefonoContacto
        SET EsPrincipal =
            CASE
                WHEN IdTelefonoContacto = @IdTelefonoContacto THEN 1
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

PRINT N'Los 5 procedimientos almacenados del módulo TelefonoContacto fueron creados o actualizados correctamente.';
GO