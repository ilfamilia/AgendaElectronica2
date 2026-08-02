/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    ARCHIVO: 02_Procedimientos_Contacto.sql
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Crea o actualiza los diez procedimientos almacenados correspondientes
	al módulo de contactos.

    PROCEDIMIENTOS:
        1. dbo.sp_Contacto_Insertar
        2. dbo.sp_Contacto_Actualizar
        3. dbo.sp_Contacto_Eliminar
        4. dbo.sp_Contacto_ObtenerDetalle
        5. dbo.sp_Contacto_Listar
        6. dbo.sp_Contacto_Buscar
        7. dbo.sp_Contacto_CambiarFavorito
        8. dbo.sp_Contacto_ListarCumpleanosProximos
        9. dbo.sp_Contacto_ObtenerContadores
		10. dbo.sp_Contacto_ListarActividadReciente

    CONSIDERACIONES:
        - Todos los accesos se realizan mediante procedimientos almacenados.
        - Se utiliza CREATE OR ALTER para permitir la reejecución del script.
        - Los procedimientos de escritura usan transacciones y manejo de errores.
        - No se utiliza SELECT *.
==============================================================================*/

USE AgendaElectronica2DB;
GO


/*==============================================================================
    1. PROCEDIMIENTO: sp_Contacto_Insertar

    PROPÓSITO:
    Registra un nuevo contacto y devuelve el identificador generado mediante
    el parámetro de salida @IdContacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_Insertar
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @FechaNacimiento DATE = NULL,
    @Empresa NVARCHAR(100) = NULL,
    @Cargo NVARCHAR(100) = NULL,
    @Direccion NVARCHAR(250) = NULL,
    @EsFavorito BIT = 0,
    @RutaFotografia NVARCHAR(500) = NULL,
    @IdContacto INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Nombres = LTRIM(RTRIM(@Nombres));
    SET @Apellidos = LTRIM(RTRIM(@Apellidos));
    SET @Empresa = NULLIF(LTRIM(RTRIM(@Empresa)), N'');
    SET @Cargo = NULLIF(LTRIM(RTRIM(@Cargo)), N'');
    SET @Direccion = NULLIF(LTRIM(RTRIM(@Direccion)), N'');
    SET @RutaFotografia = NULLIF(LTRIM(RTRIM(@RutaFotografia)), N'');

    IF @Nombres IS NULL OR @Nombres = N''
        THROW 50001, N'Los nombres del contacto son obligatorios.', 1;

    IF @Apellidos IS NULL OR @Apellidos = N''
        THROW 50002, N'Los apellidos del contacto son obligatorios.', 1;

    IF @FechaNacimiento IS NOT NULL
       AND @FechaNacimiento > CAST(SYSDATETIME() AS DATE)
        THROW 50003, N'La fecha de nacimiento no puede estar en el futuro.', 1;

    IF @FechaNacimiento IS NOT NULL
       AND DATEADD(YEAR, 120, @FechaNacimiento) < CAST(SYSDATETIME() AS DATE)
        THROW 50004, N'La fecha de nacimiento no puede representar una edad mayor de 120 años.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Contacto
        (
            Nombres,
            Apellidos,
            FechaNacimiento,
            Empresa,
            Cargo,
            Direccion,
            EsFavorito,
            RutaFotografia
        )
        VALUES
        (
            @Nombres,
            @Apellidos,
            @FechaNacimiento,
            @Empresa,
            @Cargo,
            @Direccion,
            @EsFavorito,
            @RutaFotografia
        );

        SET @IdContacto = CONVERT(INT, SCOPE_IDENTITY());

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
    2. PROCEDIMIENTO: sp_Contacto_Actualizar

    PROPÓSITO:
    Modifica los datos principales de un contacto existente y actualiza
    automáticamente su fecha de modificación.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_Actualizar
    @IdContacto INT,
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @FechaNacimiento DATE = NULL,
    @Empresa NVARCHAR(100) = NULL,
    @Cargo NVARCHAR(100) = NULL,
    @Direccion NVARCHAR(250) = NULL,
    @EsFavorito BIT = 0,
    @RutaFotografia NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Nombres = LTRIM(RTRIM(@Nombres));
    SET @Apellidos = LTRIM(RTRIM(@Apellidos));
    SET @Empresa = NULLIF(LTRIM(RTRIM(@Empresa)), N'');
    SET @Cargo = NULLIF(LTRIM(RTRIM(@Cargo)), N'');
    SET @Direccion = NULLIF(LTRIM(RTRIM(@Direccion)), N'');
    SET @RutaFotografia = NULLIF(LTRIM(RTRIM(@RutaFotografia)), N'');

    IF @IdContacto <= 0
        THROW 50005, N'El identificador del contacto no es válido.', 1;

    IF @Nombres IS NULL OR @Nombres = N''
        THROW 50006, N'Los nombres del contacto son obligatorios.', 1;

    IF @Apellidos IS NULL OR @Apellidos = N''
        THROW 50007, N'Los apellidos del contacto son obligatorios.', 1;

    IF @FechaNacimiento IS NOT NULL
       AND @FechaNacimiento > CAST(SYSDATETIME() AS DATE)
        THROW 50008, N'La fecha de nacimiento no puede estar en el futuro.', 1;

    IF @FechaNacimiento IS NOT NULL
       AND DATEADD(YEAR, 120, @FechaNacimiento) < CAST(SYSDATETIME() AS DATE)
        THROW 50009, N'La fecha de nacimiento no puede representar una edad mayor de 120 años.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50010, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Contacto
        SET
            Nombres = @Nombres,
            Apellidos = @Apellidos,
            FechaNacimiento = @FechaNacimiento,
            Empresa = @Empresa,
            Cargo = @Cargo,
            Direccion = @Direccion,
            EsFavorito = @EsFavorito,
            RutaFotografia = @RutaFotografia,
            FechaModificacion = SYSDATETIME()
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
    3. PROCEDIMIENTO: sp_Contacto_Eliminar

    PROPÓSITO:
    Elimina un contacto. Las relaciones dependientes se eliminan mediante
    las claves foráneas configuradas con ON DELETE CASCADE.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_Eliminar
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdContacto <= 0
        THROW 50011, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50012, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.Contacto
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
    4. PROCEDIMIENTO: sp_Contacto_ObtenerDetalle

    PROPÓSITO:
    Devuelve toda la información de un contacto en cinco conjuntos de resultados:
        1. Datos generales.
        2. Teléfonos.
        3. Correos electrónicos.
        4. Categorías.
        5. Notas.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_ObtenerDetalle
    @IdContacto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdContacto <= 0
        THROW 50013, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50014, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        SELECT
            c.IdContacto,
            c.Nombres,
            c.Apellidos,
            CONCAT(c.Nombres, N' ', c.Apellidos) AS NombreCompleto,
            c.FechaNacimiento,
            c.Empresa,
            c.Cargo,
            c.Direccion,
            c.EsFavorito,
            c.RutaFotografia,
            c.FechaCreacion,
            c.FechaModificacion
        FROM dbo.Contacto AS c
        WHERE c.IdContacto = @IdContacto;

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

        SELECT
            co.IdCorreoContacto,
            co.IdContacto,
            co.CorreoElectronico,
            co.TipoCorreo,
            co.EsPrincipal,
            co.FechaCreacion
        FROM dbo.CorreoContacto AS co
        WHERE co.IdContacto = @IdContacto
        ORDER BY
            co.EsPrincipal DESC,
            co.IdCorreoContacto ASC;

        SELECT
            ca.IdCategoria,
            ca.Nombre,
            ca.Descripcion,
            ca.ColorHexadecimal,
            cc.FechaAsignacion
        FROM dbo.ContactoCategoria AS cc
        INNER JOIN dbo.Categoria AS ca
            ON ca.IdCategoria = cc.IdCategoria
        WHERE cc.IdContacto = @IdContacto
        ORDER BY ca.Nombre ASC;

        SELECT
            n.IdNotaContacto,
            n.IdContacto,
            n.Titulo,
            n.Contenido,
            n.FechaCreacion,
            n.FechaModificacion
        FROM dbo.NotaContacto AS n
        WHERE n.IdContacto = @IdContacto
        ORDER BY
            n.FechaModificacion DESC,
            n.IdNotaContacto DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    5. PROCEDIMIENTO: sp_Contacto_Listar

    PROPÓSITO:
    Devuelve el listado resumido de contactos para las tarjetas de la interfaz.

    CRITERIOS DE ORDENAMIENTO:
        - NombreAscendente
        - NombreDescendente
        - MasRecientes
        - MasAntiguos
        - Cumpleanos
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_Listar
    @IdCategoria INT = NULL,
    @SoloFavoritos BIT = NULL,
    @CriterioOrden NVARCHAR(30) = N'NombreAscendente'
AS
BEGIN
    SET NOCOUNT ON;

    SET @CriterioOrden = NULLIF(LTRIM(RTRIM(@CriterioOrden)), N'');

    IF @CriterioOrden IS NULL
        SET @CriterioOrden = N'NombreAscendente';

    IF @IdCategoria IS NOT NULL
       AND NOT EXISTS
       (
           SELECT 1
           FROM dbo.Categoria
           WHERE IdCategoria = @IdCategoria
       )
        THROW 50015, N'La categoría indicada no existe.', 1;

    IF @CriterioOrden NOT IN
    (
        N'NombreAscendente',
        N'NombreDescendente',
        N'MasRecientes',
        N'MasAntiguos',
        N'Cumpleanos'
    )
        THROW 50016, N'El criterio de ordenamiento no es válido.', 1;

    BEGIN TRY
        SELECT
            c.IdContacto,
            c.Nombres,
            c.Apellidos,
            CONCAT(c.Nombres, N' ', c.Apellidos) AS NombreCompleto,
            c.FechaNacimiento,
            c.Empresa,
            c.Cargo,
            c.EsFavorito,
            c.RutaFotografia,
            telefono.Numero AS TelefonoPrincipal,
            correo.CorreoElectronico AS CorreoPrincipal,
            c.FechaCreacion,
            c.FechaModificacion
        FROM dbo.Contacto AS c
        OUTER APPLY
        (
            SELECT TOP (1)
                t.Numero
            FROM dbo.TelefonoContacto AS t
            WHERE t.IdContacto = c.IdContacto
            ORDER BY
                t.EsPrincipal DESC,
                t.IdTelefonoContacto ASC
        ) AS telefono
        OUTER APPLY
        (
            SELECT TOP (1)
                co.CorreoElectronico
            FROM dbo.CorreoContacto AS co
            WHERE co.IdContacto = c.IdContacto
            ORDER BY
                co.EsPrincipal DESC,
                co.IdCorreoContacto ASC
        ) AS correo
        WHERE
            (@SoloFavoritos IS NULL OR c.EsFavorito = @SoloFavoritos)
            AND
            (
                @IdCategoria IS NULL
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.ContactoCategoria AS cc
                    WHERE cc.IdContacto = c.IdContacto
                      AND cc.IdCategoria = @IdCategoria
                )
            )
        ORDER BY
            CASE
                WHEN @CriterioOrden = N'NombreAscendente'
                    THEN c.Apellidos
            END ASC,
            CASE
                WHEN @CriterioOrden = N'NombreAscendente'
                    THEN c.Nombres
            END ASC,
            CASE
                WHEN @CriterioOrden = N'NombreDescendente'
                    THEN c.Apellidos
            END DESC,
            CASE
                WHEN @CriterioOrden = N'NombreDescendente'
                    THEN c.Nombres
            END DESC,
            CASE
                WHEN @CriterioOrden = N'MasRecientes'
                    THEN c.FechaCreacion
            END DESC,
            CASE
                WHEN @CriterioOrden = N'MasAntiguos'
                    THEN c.FechaCreacion
            END ASC,
            CASE
                WHEN @CriterioOrden = N'Cumpleanos'
                    THEN MONTH(c.FechaNacimiento)
            END ASC,
            CASE
                WHEN @CriterioOrden = N'Cumpleanos'
                    THEN DAY(c.FechaNacimiento)
            END ASC,
            c.IdContacto ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    6. PROCEDIMIENTO: sp_Contacto_Buscar

    PROPÓSITO:
    Realiza la búsqueda de contactos por nombres, apellidos, empresa, cargo,
    teléfonos, correos electrónicos o categorías.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_Buscar
    @TextoBusqueda NVARCHAR(150),
    @IdCategoria INT = NULL,
    @SoloFavoritos BIT = NULL,
    @CriterioOrden NVARCHAR(30) = N'NombreAscendente'
AS
BEGIN
    SET NOCOUNT ON;

    SET @TextoBusqueda = ISNULL(LTRIM(RTRIM(@TextoBusqueda)), N'');
    SET @CriterioOrden = NULLIF(LTRIM(RTRIM(@CriterioOrden)), N'');

    IF @CriterioOrden IS NULL
        SET @CriterioOrden = N'NombreAscendente';

    IF @IdCategoria IS NOT NULL
       AND NOT EXISTS
       (
           SELECT 1
           FROM dbo.Categoria
           WHERE IdCategoria = @IdCategoria
       )
        THROW 50017, N'La categoría indicada no existe.', 1;

    IF @CriterioOrden NOT IN
    (
        N'NombreAscendente',
        N'NombreDescendente',
        N'MasRecientes',
        N'MasAntiguos',
        N'Cumpleanos'
    )
        THROW 50018, N'El criterio de ordenamiento no es válido.', 1;

    DECLARE @PatronBusqueda NVARCHAR(304);

    SET @PatronBusqueda = N'%' + @TextoBusqueda + N'%';

    BEGIN TRY
        SELECT
            c.IdContacto,
            c.Nombres,
            c.Apellidos,
            CONCAT(c.Nombres, N' ', c.Apellidos) AS NombreCompleto,
            c.FechaNacimiento,
            c.Empresa,
            c.Cargo,
            c.EsFavorito,
            c.RutaFotografia,
            telefono.Numero AS TelefonoPrincipal,
            correo.CorreoElectronico AS CorreoPrincipal,
            c.FechaCreacion,
            c.FechaModificacion
        FROM dbo.Contacto AS c
        OUTER APPLY
        (
            SELECT TOP (1)
                t.Numero
            FROM dbo.TelefonoContacto AS t
            WHERE t.IdContacto = c.IdContacto
            ORDER BY
                t.EsPrincipal DESC,
                t.IdTelefonoContacto ASC
        ) AS telefono
        OUTER APPLY
        (
            SELECT TOP (1)
                co.CorreoElectronico
            FROM dbo.CorreoContacto AS co
            WHERE co.IdContacto = c.IdContacto
            ORDER BY
                co.EsPrincipal DESC,
                co.IdCorreoContacto ASC
        ) AS correo
        WHERE
            (@SoloFavoritos IS NULL OR c.EsFavorito = @SoloFavoritos)
            AND
            (
                @IdCategoria IS NULL
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.ContactoCategoria AS ccFiltro
                    WHERE ccFiltro.IdContacto = c.IdContacto
                      AND ccFiltro.IdCategoria = @IdCategoria
                )
            )
            AND
            (
                c.Nombres LIKE @PatronBusqueda
                OR c.Apellidos LIKE @PatronBusqueda
                OR CONCAT(c.Nombres, N' ', c.Apellidos) LIKE @PatronBusqueda
                OR ISNULL(c.Empresa, N'') LIKE @PatronBusqueda
                OR ISNULL(c.Cargo, N'') LIKE @PatronBusqueda
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.TelefonoContacto AS tBusqueda
                    WHERE tBusqueda.IdContacto = c.IdContacto
                      AND tBusqueda.Numero LIKE @PatronBusqueda
                )
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.CorreoContacto AS coBusqueda
                    WHERE coBusqueda.IdContacto = c.IdContacto
                      AND coBusqueda.CorreoElectronico LIKE @PatronBusqueda
                )
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.ContactoCategoria AS ccBusqueda
                    INNER JOIN dbo.Categoria AS caBusqueda
                        ON caBusqueda.IdCategoria = ccBusqueda.IdCategoria
                    WHERE ccBusqueda.IdContacto = c.IdContacto
                      AND caBusqueda.Nombre LIKE @PatronBusqueda
                )
            )
        ORDER BY
            CASE
                WHEN @CriterioOrden = N'NombreAscendente'
                    THEN c.Apellidos
            END ASC,
            CASE
                WHEN @CriterioOrden = N'NombreAscendente'
                    THEN c.Nombres
            END ASC,
            CASE
                WHEN @CriterioOrden = N'NombreDescendente'
                    THEN c.Apellidos
            END DESC,
            CASE
                WHEN @CriterioOrden = N'NombreDescendente'
                    THEN c.Nombres
            END DESC,
            CASE
                WHEN @CriterioOrden = N'MasRecientes'
                    THEN c.FechaCreacion
            END DESC,
            CASE
                WHEN @CriterioOrden = N'MasAntiguos'
                    THEN c.FechaCreacion
            END ASC,
            CASE
                WHEN @CriterioOrden = N'Cumpleanos'
                    THEN MONTH(c.FechaNacimiento)
            END ASC,
            CASE
                WHEN @CriterioOrden = N'Cumpleanos'
                    THEN DAY(c.FechaNacimiento)
            END ASC,
            c.IdContacto ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    7. PROCEDIMIENTO: sp_Contacto_CambiarFavorito

    PROPÓSITO:
    Cambia únicamente el estado de favorito de un contacto.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_CambiarFavorito
    @IdContacto INT,
    @EsFavorito BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IdContacto <= 0
        THROW 50019, N'El identificador del contacto no es válido.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Contacto
        WHERE IdContacto = @IdContacto
    )
        THROW 50020, N'El contacto indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Contacto
        SET
            EsFavorito = @EsFavorito,
            FechaModificacion = SYSDATETIME()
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
    8. PROCEDIMIENTO: sp_Contacto_ListarCumpleanosProximos

    PROPÓSITO:
    Devuelve los contactos cuyo próximo cumpleaños ocurrirá dentro del número
    de días indicado.

    NOTA:
    Los nacimientos del 29 de febrero se ajustan al último día de febrero
    en los años no bisiestos.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_ListarCumpleanosProximos
    @CantidadDias INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    IF @CantidadDias < 0 OR @CantidadDias > 366
        THROW 50021, N'La cantidad de días debe estar entre 0 y 366.', 1;

    DECLARE @FechaActual DATE = CAST(SYSDATETIME() AS DATE);

    BEGIN TRY
        ;WITH ContactosConNacimiento AS
        (
            SELECT
                c.IdContacto,
                c.Nombres,
                c.Apellidos,
                c.FechaNacimiento,
                c.RutaFotografia
            FROM dbo.Contacto AS c
            WHERE c.FechaNacimiento IS NOT NULL
        ),
        CumpleanosAnioActual AS
        (
            SELECT
                c.IdContacto,
                c.Nombres,
                c.Apellidos,
                c.FechaNacimiento,
                c.RutaFotografia,
                DATEFROMPARTS
                (
                    YEAR(@FechaActual),
                    MONTH(c.FechaNacimiento),
                    CASE
                        WHEN DAY(c.FechaNacimiento) >
                             DAY(EOMONTH(DATEFROMPARTS
                             (
                                 YEAR(@FechaActual),
                                 MONTH(c.FechaNacimiento),
                                 1
                             )))
                        THEN DAY(EOMONTH(DATEFROMPARTS
                             (
                                 YEAR(@FechaActual),
                                 MONTH(c.FechaNacimiento),
                                 1
                             )))
                        ELSE DAY(c.FechaNacimiento)
                    END
                ) AS FechaCumpleanosAnioActual
            FROM ContactosConNacimiento AS c
        ),
        ProximoCumpleanos AS
        (
            SELECT
                c.IdContacto,
                c.Nombres,
                c.Apellidos,
                c.FechaNacimiento,
                c.RutaFotografia,
                CASE
                    WHEN c.FechaCumpleanosAnioActual >= @FechaActual
                        THEN c.FechaCumpleanosAnioActual
                    ELSE
                        DATEFROMPARTS
                        (
                            YEAR(@FechaActual) + 1,
                            MONTH(c.FechaNacimiento),
                            CASE
                                WHEN DAY(c.FechaNacimiento) >
                                     DAY(EOMONTH(DATEFROMPARTS
                                     (
                                         YEAR(@FechaActual) + 1,
                                         MONTH(c.FechaNacimiento),
                                         1
                                     )))
                                THEN DAY(EOMONTH(DATEFROMPARTS
                                     (
                                         YEAR(@FechaActual) + 1,
                                         MONTH(c.FechaNacimiento),
                                         1
                                     )))
                                ELSE DAY(c.FechaNacimiento)
                            END
                        )
                END AS FechaProximoCumpleanos
            FROM CumpleanosAnioActual AS c
        )
        SELECT
            c.IdContacto,
            c.Nombres,
            c.Apellidos,
            CONCAT(c.Nombres, N' ', c.Apellidos) AS NombreCompleto,
            c.FechaNacimiento,
            c.FechaProximoCumpleanos,
            DATEDIFF(DAY, @FechaActual, c.FechaProximoCumpleanos) AS DiasRestantes,
            telefono.Numero AS TelefonoPrincipal,
            correo.CorreoElectronico AS CorreoPrincipal,
            c.RutaFotografia
        FROM ProximoCumpleanos AS c
        OUTER APPLY
        (
            SELECT TOP (1)
                t.Numero
            FROM dbo.TelefonoContacto AS t
            WHERE t.IdContacto = c.IdContacto
            ORDER BY
                t.EsPrincipal DESC,
                t.IdTelefonoContacto ASC
        ) AS telefono
        OUTER APPLY
        (
            SELECT TOP (1)
                co.CorreoElectronico
            FROM dbo.CorreoContacto AS co
            WHERE co.IdContacto = c.IdContacto
            ORDER BY
                co.EsPrincipal DESC,
                co.IdCorreoContacto ASC
        ) AS correo
        WHERE DATEDIFF(DAY, @FechaActual, c.FechaProximoCumpleanos)
              BETWEEN 0 AND @CantidadDias
        ORDER BY
            DiasRestantes ASC,
            c.Apellidos ASC,
            c.Nombres ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    9. PROCEDIMIENTO: sp_Contacto_ObtenerContadores

    PROPÓSITO:
    Devuelve en una sola fila los contadores generales del panel principal.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_ObtenerContadores
    @DiasCumpleanosProximos INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    IF @DiasCumpleanosProximos < 0 OR @DiasCumpleanosProximos > 366
        THROW 50022, N'La cantidad de días para cumpleaños debe estar entre 0 y 366.', 1;

    DECLARE @FechaActual DATE = CAST(SYSDATETIME() AS DATE);
    DECLARE @InicioMes DATE = DATEFROMPARTS
    (
        YEAR(@FechaActual),
        MONTH(@FechaActual),
        1
    );
    DECLARE @InicioMesSiguiente DATE = DATEADD(MONTH, 1, @InicioMes);

    BEGIN TRY
        ;WITH ContactosConNacimiento AS
        (
            SELECT
                c.IdContacto,
                c.FechaNacimiento
            FROM dbo.Contacto AS c
            WHERE c.FechaNacimiento IS NOT NULL
        ),
        CumpleanosAnioActual AS
        (
            SELECT
                c.IdContacto,
                c.FechaNacimiento,
                DATEFROMPARTS
                (
                    YEAR(@FechaActual),
                    MONTH(c.FechaNacimiento),
                    CASE
                        WHEN DAY(c.FechaNacimiento) >
                             DAY(EOMONTH(DATEFROMPARTS
                             (
                                 YEAR(@FechaActual),
                                 MONTH(c.FechaNacimiento),
                                 1
                             )))
                        THEN DAY(EOMONTH(DATEFROMPARTS
                             (
                                 YEAR(@FechaActual),
                                 MONTH(c.FechaNacimiento),
                                 1
                             )))
                        ELSE DAY(c.FechaNacimiento)
                    END
                ) AS FechaCumpleanosAnioActual
            FROM ContactosConNacimiento AS c
        ),
        ProximosCumpleanos AS
        (
            SELECT
                c.IdContacto,
                CASE
                    WHEN c.FechaCumpleanosAnioActual >= @FechaActual
                        THEN c.FechaCumpleanosAnioActual
                    ELSE
                        DATEFROMPARTS
                        (
                            YEAR(@FechaActual) + 1,
                            MONTH(c.FechaNacimiento),
                            CASE
                                WHEN DAY(c.FechaNacimiento) >
                                     DAY(EOMONTH(DATEFROMPARTS
                                     (
                                         YEAR(@FechaActual) + 1,
                                         MONTH(c.FechaNacimiento),
                                         1
                                     )))
                                THEN DAY(EOMONTH(DATEFROMPARTS
                                     (
                                         YEAR(@FechaActual) + 1,
                                         MONTH(c.FechaNacimiento),
                                         1
                                     )))
                                ELSE DAY(c.FechaNacimiento)
                            END
                        )
                END AS FechaProximoCumpleanos
            FROM CumpleanosAnioActual AS c
        )
        SELECT
            (SELECT COUNT_BIG(*) FROM dbo.Contacto) AS TotalContactos,
            (
                SELECT COUNT_BIG(*)
                FROM dbo.Contacto
                WHERE EsFavorito = 1
            ) AS TotalFavoritos,
            (SELECT COUNT_BIG(*) FROM dbo.Categoria) AS TotalCategorias,
            (
                SELECT COUNT_BIG(*)
                FROM ProximosCumpleanos
                WHERE DATEDIFF(DAY, @FechaActual, FechaProximoCumpleanos)
                      BETWEEN 0 AND @DiasCumpleanosProximos
            ) AS CumpleanosProximos,
            (
                SELECT COUNT_BIG(*)
                FROM dbo.Contacto
                WHERE FechaCreacion >= @InicioMes
                  AND FechaCreacion < @InicioMesSiguiente
            ) AS ContactosCreadosMesActual;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO

/*==============================================================================
    10. PROCEDIMIENTO: sp_Contacto_ListarActividadReciente

    PROPÓSITO:
    Devuelve los contactos creados o modificados más recientemente para
    mostrarlos en la sección de actividad reciente del dashboard.

    CONSIDERACIÓN:
    Cuando la fecha de creación y la fecha de modificación son iguales,
    la actividad se considera un registro nuevo. En caso contrario, se
    considera una actualización.
==============================================================================*/

CREATE OR ALTER PROCEDURE dbo.sp_Contacto_ListarActividadReciente
    @CantidadRegistros INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    IF @CantidadRegistros <= 0
       OR @CantidadRegistros > 20
        THROW 50023,
            N'La cantidad de registros debe estar entre 1 y 20.',
            1;

    BEGIN TRY
        SELECT TOP (@CantidadRegistros)
            c.IdContacto,

            CONCAT(
                c.Nombres,
                N' ',
                c.Apellidos
            ) AS Contacto,

            CASE
                WHEN c.FechaCreacion =
                     c.FechaModificacion
                    THEN N'Agregado'
                ELSE N'Actualizado'
            END AS Actividad,

            CASE
                WHEN c.FechaCreacion =
                     c.FechaModificacion
                    THEN N'Nuevo contacto registrado'
                ELSE N'Información del contacto modificada'
            END AS Descripcion,

            CASE
                WHEN c.FechaCreacion >
                     c.FechaModificacion
                    THEN c.FechaCreacion
                ELSE c.FechaModificacion
            END AS Fecha
        FROM dbo.Contacto AS c
        ORDER BY
            CASE
                WHEN c.FechaCreacion >
                     c.FechaModificacion
                    THEN c.FechaCreacion
                ELSE c.FechaModificacion
            END DESC,
            c.IdContacto DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO


/*==============================================================================
    CONFIRMACIÓN
==============================================================================*/

PRINT N'Los 10 procedimientos almacenados del módulo de contactos fueron creados o actualizados correctamente.';
GO