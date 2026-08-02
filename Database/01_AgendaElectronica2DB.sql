/*==============================================================================
    PROYECTO: Agenda Electrónica
    BASE DE DATOS: AgendaElectronica2DB
    MOTOR: SQL Server

    DESCRIPCIÓN:
    Script inicial para crear la base de datos, sus tablas, relaciones,
    restricciones e índices.

    TABLAS:
        1. Contacto
        2. Categoria
        3. TelefonoContacto
        4. CorreoContacto
        5. NotaContacto
        6. ContactoCategoria
==============================================================================*/


/*==============================================================================
    1. CREACIÓN DE LA BASE DE DATOS
==============================================================================*/

USE master;
GO

IF DB_ID(N'AgendaElectronica2DB') IS NULL
BEGIN
    CREATE DATABASE AgendaElectronica2DB;
END;
GO

USE AgendaElectronica2DB;
GO


/*==============================================================================
    2. TABLA CONTACTO
==============================================================================*/

IF OBJECT_ID(N'dbo.Contacto', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contacto
    (
        IdContacto INT IDENTITY(1,1) NOT NULL,
		Nombres NVARCHAR(80) NOT NULL,
		Apellidos NVARCHAR(80) NOT NULL,
		FechaNacimiento DATE NULL,
		Empresa NVARCHAR(100) NULL,
		Cargo NVARCHAR(100) NULL,
		Direccion NVARCHAR(250) NULL,

		EsFavorito BIT NOT NULL
			CONSTRAINT DF_Contacto_EsFavorito DEFAULT (0),

		RutaFotografia NVARCHAR(500) NULL,

		FechaCreacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_Contacto_FechaCreacion DEFAULT (SYSDATETIME()),

		FechaModificacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_Contacto_FechaModificacion DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_Contacto
			PRIMARY KEY CLUSTERED (IdContacto),

		CONSTRAINT CK_Contacto_Nombres
			CHECK (LEN(LTRIM(RTRIM(Nombres))) > 0),

		CONSTRAINT CK_Contacto_Apellidos
			CHECK (LEN(LTRIM(RTRIM(Apellidos))) > 0),

		CONSTRAINT CK_Contacto_FechaNacimiento
			CHECK
			(
				FechaNacimiento IS NULL
				OR FechaNacimiento <= CAST(GETDATE() AS DATE)
			)
    );
END;
GO


/*==============================================================================
    3. TABLA CATEGORIA
==============================================================================*/

IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categoria
    (
        IdCategoria INT IDENTITY(1,1) NOT NULL,
		Nombre NVARCHAR(50) NOT NULL,
		Descripcion NVARCHAR(200) NULL,
		ColorHexadecimal CHAR(7) NULL,

		FechaCreacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_Categoria_FechaCreacion DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_Categoria
			PRIMARY KEY CLUSTERED (IdCategoria),

		CONSTRAINT UQ_Categoria_Nombre
			UNIQUE (Nombre),

		CONSTRAINT CK_Categoria_Nombre
			CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),

		CONSTRAINT CK_Categoria_ColorHexadecimal
			CHECK
			(
				ColorHexadecimal IS NULL
				OR ColorHexadecimal LIKE
					'#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'
			)
    );
END;
GO


/*==============================================================================
    4. TABLA TELEFONOCONTACTO
==============================================================================*/

IF OBJECT_ID(N'dbo.TelefonoContacto', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TelefonoContacto
    (
        IdTelefonoContacto INT IDENTITY(1,1) NOT NULL,
		IdContacto INT NOT NULL,
		Numero NVARCHAR(30) NOT NULL,
		TipoTelefono NVARCHAR(20) NOT NULL,

		EsPrincipal BIT NOT NULL
			CONSTRAINT DF_TelefonoContacto_EsPrincipal DEFAULT (0),

		FechaCreacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_TelefonoContacto_FechaCreacion DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_TelefonoContacto
			PRIMARY KEY CLUSTERED (IdTelefonoContacto),

		CONSTRAINT FK_TelefonoContacto_Contacto
			FOREIGN KEY (IdContacto)
			REFERENCES dbo.Contacto (IdContacto)
			ON DELETE CASCADE,

		CONSTRAINT UQ_TelefonoContacto_ContactoNumero
			UNIQUE (IdContacto, Numero),

		CONSTRAINT CK_TelefonoContacto_Numero
			CHECK (LEN(LTRIM(RTRIM(Numero))) > 0),

		CONSTRAINT CK_TelefonoContacto_TipoTelefono
			CHECK
			(
				TipoTelefono IN
				(
					N'Móvil',
					N'Casa',
					N'Trabajo',
					N'Otro'
				)
			)
    );
END;
GO


/*==============================================================================
    5. TABLA CORREOCONTACTO
==============================================================================*/

IF OBJECT_ID(N'dbo.CorreoContacto', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CorreoContacto
    (
		IdCorreoContacto INT IDENTITY(1,1) NOT NULL,
		IdContacto INT NOT NULL,
		CorreoElectronico NVARCHAR(254) NOT NULL,
		TipoCorreo NVARCHAR(20) NOT NULL,

		EsPrincipal BIT NOT NULL
			CONSTRAINT DF_CorreoContacto_EsPrincipal DEFAULT (0),

		FechaCreacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_CorreoContacto_FechaCreacion DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_CorreoContacto
			PRIMARY KEY CLUSTERED (IdCorreoContacto),

		CONSTRAINT FK_CorreoContacto_Contacto
			FOREIGN KEY (IdContacto)
			REFERENCES dbo.Contacto (IdContacto)
			ON DELETE CASCADE,

		CONSTRAINT UQ_CorreoContacto_ContactoCorreo
			UNIQUE (IdContacto, CorreoElectronico),

		CONSTRAINT CK_CorreoContacto_CorreoElectronico
			CHECK
			(
				LEN(LTRIM(RTRIM(CorreoElectronico))) > 0
				AND CorreoElectronico LIKE N'%_@_%._%'
				AND CorreoElectronico NOT LIKE N'% %'
			),

		CONSTRAINT CK_CorreoContacto_TipoCorreo
			CHECK
			(
				TipoCorreo IN
				(
					N'Personal',
					N'Trabajo',
					N'Académico',
					N'Otro'
				)
			)
    );
END;
GO


/*==============================================================================
    6. TABLA NOTACONTACTO
==============================================================================*/

IF OBJECT_ID(N'dbo.NotaContacto', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NotaContacto
    (
        IdNotaContacto INT IDENTITY(1,1) NOT NULL,
		IdContacto INT NOT NULL,
		Titulo NVARCHAR(100) NULL,
		Contenido NVARCHAR(1000) NOT NULL,

		FechaCreacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_NotaContacto_FechaCreacion DEFAULT (SYSDATETIME()),

		FechaModificacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_NotaContacto_FechaModificacion DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_NotaContacto
			PRIMARY KEY CLUSTERED (IdNotaContacto),

		CONSTRAINT FK_NotaContacto_Contacto
			FOREIGN KEY (IdContacto)
			REFERENCES dbo.Contacto (IdContacto)
			ON DELETE CASCADE,

		CONSTRAINT CK_NotaContacto_Titulo
			CHECK
			(
				Titulo IS NULL
				OR LEN(LTRIM(RTRIM(Titulo))) > 0
			),

		CONSTRAINT CK_NotaContacto_Contenido
			CHECK (LEN(LTRIM(RTRIM(Contenido))) > 0)
    );
END;
GO


/*==============================================================================
    7. TABLA CONTACTOCATEGORIA
==============================================================================*/

IF OBJECT_ID(N'dbo.ContactoCategoria', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactoCategoria
    (
        IdContacto INT NOT NULL,
		IdCategoria INT NOT NULL,

		FechaAsignacion DATETIME2(0) NOT NULL
			CONSTRAINT DF_ContactoCategoria_FechaAsignacion
			DEFAULT (SYSDATETIME()),

		CONSTRAINT PK_ContactoCategoria
			PRIMARY KEY CLUSTERED
			(
				IdContacto,
				IdCategoria
			),

		CONSTRAINT FK_ContactoCategoria_Contacto
			FOREIGN KEY (IdContacto)
			REFERENCES dbo.Contacto (IdContacto)
			ON DELETE CASCADE,

		CONSTRAINT FK_ContactoCategoria_Categoria
			FOREIGN KEY (IdCategoria)
			REFERENCES dbo.Categoria (IdCategoria)
			ON DELETE CASCADE
    );
END;
GO


/*==============================================================================
    8. ÍNDICES DE LA TABLA CONTACTO
==============================================================================*/

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Contacto_ApellidosNombres'
      AND object_id = OBJECT_ID(N'dbo.Contacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Contacto_ApellidosNombres
        ON dbo.Contacto
        (
            Apellidos,
            Nombres
        )
        INCLUDE
        (
            FechaNacimiento,
            Empresa,
            Cargo,
            EsFavorito,
            FechaCreacion
        );
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Contacto_NombresApellidos'
      AND object_id = OBJECT_ID(N'dbo.Contacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Contacto_NombresApellidos
        ON dbo.Contacto
        (
            Nombres,
            Apellidos
        );
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Contacto_Favoritos'
      AND object_id = OBJECT_ID(N'dbo.Contacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Contacto_Favoritos
        ON dbo.Contacto
        (
            EsFavorito
        )
        INCLUDE
        (
            Nombres,
            Apellidos,
            FechaNacimiento,
            Empresa
        )
        WHERE EsFavorito = 1;
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Contacto_FechaNacimiento'
      AND object_id = OBJECT_ID(N'dbo.Contacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Contacto_FechaNacimiento
        ON dbo.Contacto (FechaNacimiento)
        WHERE FechaNacimiento IS NOT NULL;
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Contacto_FechaCreacion'
      AND object_id = OBJECT_ID(N'dbo.Contacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Contacto_FechaCreacion
        ON dbo.Contacto (FechaCreacion DESC);
END;
GO


/*==============================================================================
    9. ÍNDICES DE LA TABLA TELEFONOCONTACTO
==============================================================================*/

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_TelefonoContacto_Numero'
      AND object_id = OBJECT_ID(N'dbo.TelefonoContacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_TelefonoContacto_Numero
        ON dbo.TelefonoContacto (Numero)
        INCLUDE
        (
            IdContacto,
            TipoTelefono,
            EsPrincipal
        );
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_TelefonoContacto_Principal'
      AND object_id = OBJECT_ID(N'dbo.TelefonoContacto')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_TelefonoContacto_Principal
        ON dbo.TelefonoContacto (IdContacto)
        WHERE EsPrincipal = 1;
END;
GO


/*==============================================================================
    10. ÍNDICES DE LA TABLA CORREOCONTACTO
==============================================================================*/

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_CorreoContacto_CorreoElectronico'
      AND object_id = OBJECT_ID(N'dbo.CorreoContacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_CorreoContacto_CorreoElectronico
        ON dbo.CorreoContacto (CorreoElectronico)
        INCLUDE
        (
            IdContacto,
            TipoCorreo,
            EsPrincipal
        );
END;
GO


IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_CorreoContacto_Principal'
      AND object_id = OBJECT_ID(N'dbo.CorreoContacto')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_CorreoContacto_Principal
        ON dbo.CorreoContacto (IdContacto)
        WHERE EsPrincipal = 1;
END;
GO


/*==============================================================================
    11. ÍNDICES DE LA TABLA NOTACONTACTO
==============================================================================*/

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_NotaContacto_IdContacto'
      AND object_id = OBJECT_ID(N'dbo.NotaContacto')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_NotaContacto_IdContacto
        ON dbo.NotaContacto
        (
            IdContacto,
            FechaCreacion DESC
        )
        INCLUDE
        (
            Titulo,
            FechaModificacion
        );
END;
GO


/*==============================================================================
    12. ÍNDICES DE LA TABLA CONTACTOCATEGORIA
==============================================================================*/

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ContactoCategoria_IdCategoria'
      AND object_id = OBJECT_ID(N'dbo.ContactoCategoria')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_ContactoCategoria_IdCategoria
        ON dbo.ContactoCategoria
        (
            IdCategoria,
            IdContacto
        );
END;
GO


/*==============================================================================
    13. CONFIRMACIÓN
==============================================================================*/

PRINT N'La estructura inicial de AgendaElectronica2DB fue creada correctamente.';
GO

