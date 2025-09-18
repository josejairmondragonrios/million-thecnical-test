USE [million];

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

------------------------------------------------------------
-- 1) OWNERS
------------------------------------------------------------
-- Ana Gómez
IF NOT EXISTS (SELECT 1 FROM dbo.[Owner] WHERE Id = '11111111-1111-1111-1111-111111111111')
BEGIN
  INSERT INTO dbo.[Owner] (Id, [Name], [Address], [Photo], [Birthday])
  VALUES ('11111111-1111-1111-1111-111111111111', N'Ana Gómez', N'Calle 10 #5-30', NULL, '1987-03-12');
END

-- Luis Torres
IF NOT EXISTS (SELECT 1 FROM dbo.[Owner] WHERE Id = '22222222-2222-2222-2222-222222222222')
BEGIN
  INSERT INTO dbo.[Owner] (Id, [Name], [Address], [Photo], [Birthday])
  VALUES ('22222222-2222-2222-2222-222222222222', N'Luis Torres', N'Cra 45 #98-22', NULL, '1979-11-02');
END

-- Karen López
IF NOT EXISTS (SELECT 1 FROM dbo.[Owner] WHERE Id = '33333333-3333-3333-3333-333333333333')
BEGIN
  INSERT INTO dbo.[Owner] (Id, [Name], [Address], [Photo], [Birthday])
  VALUES ('33333333-3333-3333-3333-333333333333', N'Karen López', N'Av. 7 #120-50', NULL, '1990-07-25');
END

------------------------------------------------------------
-- 2) PROPERTIES (CodeInternal único)
------------------------------------------------------------
-- P1
IF NOT EXISTS (SELECT 1 FROM dbo.[Property] WHERE [CodeInternal] = N'PR-001')
BEGIN
  INSERT INTO dbo.[Property] (Id, [Name], [Address], [Price], [CodeInternal], [Year], [IdOwner])
  VALUES ('44444444-4444-4444-4444-444444444444', N'Apt. Parque Central', N'Cra 15 #100-20 Apt 501',
          350000000.00, N'PR-001', 2021, '11111111-1111-1111-1111-111111111111');
END

-- P2
IF NOT EXISTS (SELECT 1 FROM dbo.[Property] WHERE [CodeInternal] = N'PR-002')
BEGIN
  INSERT INTO dbo.[Property] (Id, [Name], [Address], [Price], [CodeInternal], [Year], [IdOwner])
  VALUES ('55555555-5555-5555-5555-555555555555', N'Casa Campestre Mirador', N'Km 8 Vía Oeste',
          850000000.00, N'PR-002', 2019, '22222222-2222-2222-2222-222222222222');
END

-- P3
IF NOT EXISTS (SELECT 1 FROM dbo.[Property] WHERE [CodeInternal] = N'PR-003')
BEGIN
  INSERT INTO dbo.[Property] (Id, [Name], [Address], [Price], [CodeInternal], [Year], [IdOwner])
  VALUES ('66666666-6666-6666-6666-666666666666', N'Local Comercial Centro', N'Calle 50 #20-15',
          420000000.00, N'PR-003', 2023, '33333333-3333-3333-3333-333333333333');
END

-- P4
IF NOT EXISTS (SELECT 1 FROM dbo.[Property] WHERE [CodeInternal] = N'PR-004')
BEGIN
  INSERT INTO dbo.[Property] (Id, [Name], [Address], [Price], [CodeInternal], [Year], [IdOwner])
  VALUES ('77777777-7777-7777-7777-777777777777', N'Lote La Pradera', N'Vereda La Pradera',
          120000000.00, N'PR-004', 2018, '11111111-1111-1111-1111-111111111111');
END

------------------------------------------------------------
-- 3) PROPERTY IMAGES
------------------------------------------------------------
-- P1 images
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyImage] WHERE Id = '88888888-8888-8888-8888-888888888881')
BEGIN
  INSERT INTO dbo.[PropertyImage] (Id, IdProperty, [File], [Enabled])
  VALUES ('88888888-8888-8888-8888-888888888881', '44444444-4444-4444-4444-444444444444', N'/img/prop1/front.jpg', 1);
END

IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyImage] WHERE Id = '88888888-8888-8888-8888-888888888882')
BEGIN
  INSERT INTO dbo.[PropertyImage] (Id, IdProperty, [File], [Enabled])
  VALUES ('88888888-8888-8888-8888-888888888882', '44444444-4444-4444-4444-444444444444', N'/img/prop1/living.jpg', 0);
END

-- P2 image
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyImage] WHERE Id = '88888888-8888-8888-8888-888888888883')
BEGIN
  INSERT INTO dbo.[PropertyImage] (Id, IdProperty, [File], [Enabled])
  VALUES ('88888888-8888-8888-8888-888888888883', '55555555-5555-5555-5555-555555555555', N'/img/prop2/front.jpg', 1);
END

-- P3 image
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyImage] WHERE Id = '88888888-8888-8888-8888-888888888884')
BEGIN
  INSERT INTO dbo.[PropertyImage] (Id, IdProperty, [File], [Enabled])
  VALUES ('88888888-8888-8888-8888-888888888884', '66666666-6666-6666-6666-666666666666', N'/img/prop3/front.jpg', 1);
END

-- P4 image
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyImage] WHERE Id = '88888888-8888-8888-8888-888888888885')
BEGIN
  INSERT INTO dbo.[PropertyImage] (Id, IdProperty, [File], [Enabled])
  VALUES ('88888888-8888-8888-8888-888888888885', '77777777-7777-7777-7777-777777777777', N'/img/prop4/lot.jpg', 1);
END

------------------------------------------------------------
-- 4) PROPERTY TRACES
------------------------------------------------------------
-- P1 trace
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyTrace] WHERE Id = '99999999-9999-9999-9999-999999999991')
BEGIN
  INSERT INTO dbo.[PropertyTrace] (Id, IdProperty, DateSale, [Name], [Value], [Tax])
  VALUES ('99999999-9999-9999-9999-999999999991', '44444444-4444-4444-4444-444444444444',
          '2022-01-15', N'Venta inicial', 330000000.00, 12000000.00);
END

-- P2 trace
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyTrace] WHERE Id = '99999999-9999-9999-9999-999999999992')
BEGIN
  INSERT INTO dbo.[PropertyTrace] (Id, IdProperty, DateSale, [Name], [Value], [Tax])
  VALUES ('99999999-9999-9999-9999-999999999992', '55555555-5555-5555-5555-555555555555',
          '2020-06-20', N'Venta casa', 780000000.00, 16000000.00);
END

-- P3 trace
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyTrace] WHERE Id = '99999999-9999-9999-9999-999999999993')
BEGIN
  INSERT INTO dbo.[PropertyTrace] (Id, IdProperty, DateSale, [Name], [Value], [Tax])
  VALUES ('99999999-9999-9999-9999-999999999993', '66666666-6666-6666-6666-666666666666',
          '2024-02-10', N'Cesión contrato', 410000000.00, 8000000.00);
END

-- P4 trace
IF NOT EXISTS (SELECT 1 FROM dbo.[PropertyTrace] WHERE Id = '99999999-9999-9999-9999-999999999994')
BEGIN
  INSERT INTO dbo.[PropertyTrace] (Id, IdProperty, DateSale, [Name], [Value], [Tax])
  VALUES ('99999999-9999-9999-9999-999999999994', '77777777-7777-7777-7777-777777777777',
          '2019-03-05', N'Reserva', 10000000.00, 0.00);
END

COMMIT TRAN;
PRINT 'Seed insert completado.';

-- Verificación rápida:
-- SELECT COUNT(*) Owners FROM dbo.[Owner];
-- SELECT COUNT(*) Properties FROM dbo.[Property];
-- SELECT COUNT(*) Images FROM dbo.[PropertyImage];
-- SELECT COUNT(*) Traces FROM dbo.[PropertyTrace];
