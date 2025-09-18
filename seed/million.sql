/* =========[ 0) Crear BD (opcional) ]========= */
IF DB_ID(N'million') IS NULL
BEGIN
  PRINT 'Creating database [million]...';
  CREATE DATABASE [million];
END


USE [million];

/* =========[ 1) Tabla: Owner ]========= */
IF OBJECT_ID(N'dbo.Owner', N'U') IS NULL
BEGIN
  CREATE TABLE dbo.[Owner](
      [Id]        UNIQUEIDENTIFIER NOT NULL,
      [Name]      NVARCHAR(200)    NOT NULL,
      [Address]   NVARCHAR(300)    NOT NULL,
      [Photo]     NVARCHAR(500)    NULL,
      [Birthday]  DATE             NOT NULL,
      CONSTRAINT [PK_Owner] PRIMARY KEY ([Id])
  );
END

/* =========[ 2) Tabla: Property ]========= */
IF OBJECT_ID(N'dbo.Property', N'U') IS NULL
BEGIN
  CREATE TABLE dbo.[Property](
      [Id]           UNIQUEIDENTIFIER NOT NULL,
      [Name]         NVARCHAR(200)    NOT NULL,
      [Address]      NVARCHAR(300)    NOT NULL,
      [Price]        DECIMAL(18,2)    NOT NULL,   -- Money.Amount
      [CodeInternal] NVARCHAR(100)    NOT NULL,
      [Year]         INT              NOT NULL,
      [IdOwner]      UNIQUEIDENTIFIER NOT NULL,
      CONSTRAINT [PK_Property] PRIMARY KEY ([Id]),
      -- Reglas de dominio como restricciones de datos:
      CONSTRAINT [CK_Property_Year]  CHECK ([Year] >= 1800 AND [Year] <= (YEAR(GETDATE()) + 1)),
      CONSTRAINT [CK_Property_Price] CHECK ([Price] >= 0)
  );
END

/* FK Property -> Owner */
IF NOT EXISTS (
  SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Property_Owner' AND parent_object_id = OBJECT_ID(N'dbo.Property')
)
BEGIN
  ALTER TABLE dbo.[Property] WITH CHECK
    ADD CONSTRAINT [FK_Property_Owner]
      FOREIGN KEY ([IdOwner]) REFERENCES dbo.[Owner]([Id])
      ON DELETE NO ACTION ON UPDATE NO ACTION;
END

/* Índice único por CodeInternal (con FILLFACTOR) */
IF NOT EXISTS (
  SELECT 1 FROM sys.indexes WHERE name = N'UX_Property_CodeInternal' AND object_id = OBJECT_ID(N'dbo.Property')
)
BEGIN
  CREATE UNIQUE INDEX [UX_Property_CodeInternal] ON dbo.[Property]([CodeInternal])
  WITH (FILLFACTOR = 80);
END

/* Índice por IdOwner */
IF NOT EXISTS (
  SELECT 1 FROM sys.indexes WHERE name = N'IX_Property_IdOwner' AND object_id = OBJECT_ID(N'dbo.Property')
)
BEGIN
  CREATE INDEX [IX_Property_IdOwner] ON dbo.[Property]([IdOwner])
  WITH (FILLFACTOR = 80);
END

/* =========[ 3) Tabla: PropertyImage ]========= */
IF OBJECT_ID(N'dbo.PropertyImage', N'U') IS NULL
BEGIN
  CREATE TABLE dbo.[PropertyImage](
      [Id]         UNIQUEIDENTIFIER NOT NULL,
      [IdProperty] UNIQUEIDENTIFIER NOT NULL,
      [File]       NVARCHAR(500)    NOT NULL,
      [Enabled]    BIT              NOT NULL,
      CONSTRAINT [PK_PropertyImage] PRIMARY KEY ([Id])
  );
END

/* FK PropertyImage -> Property (CASCADE) */
IF NOT EXISTS (
  SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PropertyImage_Property' AND parent_object_id = OBJECT_ID(N'dbo.PropertyImage')
)
BEGIN
  ALTER TABLE dbo.[PropertyImage] WITH CHECK
    ADD CONSTRAINT [FK_PropertyImage_Property]
      FOREIGN KEY ([IdProperty]) REFERENCES dbo.[Property]([Id])
      ON DELETE CASCADE ON UPDATE NO ACTION;
END

/* Índice (IdProperty, Enabled) */
IF NOT EXISTS (
  SELECT 1 FROM sys.indexes WHERE name = N'IX_PropertyImage_IdProperty_Enabled' AND object_id = OBJECT_ID(N'dbo.PropertyImage')
)
BEGIN
  CREATE INDEX [IX_PropertyImage_IdProperty_Enabled]
    ON dbo.[PropertyImage]([IdProperty],[Enabled])
    WITH (FILLFACTOR = 80);
END

/* =========[ 4) Tabla: PropertyTrace ]========= */
IF OBJECT_ID(N'dbo.PropertyTrace', N'U') IS NULL
BEGIN
  CREATE TABLE dbo.[PropertyTrace](
      [Id]         UNIQUEIDENTIFIER NOT NULL,
      [IdProperty] UNIQUEIDENTIFIER NOT NULL,
      [DateSale]   DATE             NOT NULL,
      [Name]       NVARCHAR(200)    NOT NULL,
      [Value]      DECIMAL(18,2)    NOT NULL,   -- Money.Amount
      [Tax]        DECIMAL(18,2)    NOT NULL,
      CONSTRAINT [PK_PropertyTrace] PRIMARY KEY ([Id]),
      CONSTRAINT [CK_PropertyTrace_Value] CHECK ([Value] >= 0),
      CONSTRAINT [CK_PropertyTrace_Tax]   CHECK ([Tax]   >= 0)
  );
END

/* FK PropertyTrace -> Property (CASCADE) */
IF NOT EXISTS (
  SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PropertyTrace_Property' AND parent_object_id = OBJECT_ID(N'dbo.PropertyTrace')
)
BEGIN
  ALTER TABLE dbo.[PropertyTrace] WITH CHECK
    ADD CONSTRAINT [FK_PropertyTrace_Property]
      FOREIGN KEY ([IdProperty]) REFERENCES dbo.[Property]([Id])
      ON DELETE CASCADE ON UPDATE NO ACTION;
END

/* Índices adicionales */
IF NOT EXISTS (
  SELECT 1 FROM sys.indexes WHERE name = N'IX_PropertyTrace_IdProperty' AND object_id = OBJECT_ID(N'dbo.PropertyTrace')
)
BEGIN
  CREATE INDEX [IX_PropertyTrace_IdProperty] ON dbo.[PropertyTrace]([IdProperty])
  WITH (FILLFACTOR = 80);
END

IF NOT EXISTS (
  SELECT 1 FROM sys.indexes WHERE name = N'IX_PropertyTrace_DateSale' AND object_id = OBJECT_ID(N'dbo.PropertyTrace')
)
BEGIN
  CREATE INDEX [IX_PropertyTrace_DateSale] ON dbo.[PropertyTrace]([DateSale])
  WITH (FILLFACTOR = 80);
END

/* =========[ 5) Verificación rápida ]========= */
-- SELECT TOP 5 * FROM dbo.[Owner];
-- SELECT TOP 5 * FROM dbo.[Property];
-- SELECT TOP 5 * FROM dbo.[PropertyImage];
-- SELECT TOP 5 * FROM dbo.[PropertyTrace];

PRINT 'Esquema listo en [million].';
