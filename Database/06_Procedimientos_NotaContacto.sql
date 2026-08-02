/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    ARCHIVO: 06_Procedimientos_NotaContacto.sql
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Crea o actualiza los cuatro procedimientos almacenados correspondientes
    al módulo de notas de contacto.

    PROCEDIMIENTOS:
        1. dbo.sp_NotaContacto_Insertar
        2. dbo.sp_NotaContacto_Actualizar
        3. dbo.sp_NotaContacto_Eliminar
        4. dbo.sp_NotaContacto_ListarPorContacto
==============================================================================*/

USE AgendaElectronica2DB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NotaContacto_Insertar
    @IdContacto INT,
    @Titulo NVARCHAR(150),
    @Contenido NVARCHAR(MAX),
    @IdNotaContacto INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Titulo = LTRIM(RTRIM(@Titulo));
    SET @Contenido = LTRIM(RTRIM(@Contenido));

    IF @IdContacto<=0 THROW 50079,N'El identificador del contacto no es válido.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.Contacto WHERE IdContacto=@IdContacto)
        THROW 50080,N'El contacto indicado no existe.',1;
    IF @Titulo IS NULL OR @Titulo=N''
        THROW 50081,N'El título de la nota es obligatorio.',1;
    IF @Contenido IS NULL OR @Contenido=N''
        THROW 50082,N'El contenido de la nota es obligatorio.',1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.NotaContacto(IdContacto,Titulo,Contenido)
        VALUES(@IdContacto,@Titulo,@Contenido);

        SET @IdNotaContacto=CONVERT(INT,SCOPE_IDENTITY());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NotaContacto_Actualizar
    @IdNotaContacto INT,
    @Titulo NVARCHAR(150),
    @Contenido NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Titulo=LTRIM(RTRIM(@Titulo));
    SET @Contenido=LTRIM(RTRIM(@Contenido));

    IF @IdNotaContacto<=0 THROW 50083,N'El identificador de la nota no es válido.',1;
    IF @Titulo IS NULL OR @Titulo=N''
        THROW 50084,N'El título de la nota es obligatorio.',1;
    IF @Contenido IS NULL OR @Contenido=N''
        THROW 50085,N'El contenido de la nota es obligatorio.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.NotaContacto WHERE IdNotaContacto=@IdNotaContacto)
        THROW 50086,N'La nota indicada no existe.',1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.NotaContacto
        SET Titulo=@Titulo,
            Contenido=@Contenido,
            FechaModificacion=SYSDATETIME()
        WHERE IdNotaContacto=@IdNotaContacto;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NotaContacto_Eliminar
    @IdNotaContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdNotaContacto<=0
        THROW 50087,N'El identificador de la nota no es válido.',1;

    IF NOT EXISTS(SELECT 1 FROM dbo.NotaContacto WHERE IdNotaContacto=@IdNotaContacto)
        THROW 50088,N'La nota indicada no existe.',1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.NotaContacto
        WHERE IdNotaContacto=@IdNotaContacto;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NotaContacto_ListarPorContacto
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdContacto<=0
        THROW 50089,N'El identificador del contacto no es válido.',1;

    IF NOT EXISTS(SELECT 1 FROM dbo.Contacto WHERE IdContacto=@IdContacto)
        THROW 50090,N'El contacto indicado no existe.',1;

    BEGIN TRY
        SELECT
            IdNotaContacto,
            IdContacto,
            Titulo,
            Contenido,
            FechaCreacion,
            FechaModificacion
        FROM dbo.NotaContacto
        WHERE IdContacto=@IdContacto
        ORDER BY
            FechaModificacion DESC,
            FechaCreacion DESC,
            IdNotaContacto DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

PRINT N'Los 4 procedimientos almacenados del módulo NotaContacto fueron creados o actualizados correctamente.';
GO