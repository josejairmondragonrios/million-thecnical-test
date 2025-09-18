# Million Property – Technical Test

Proyecto .NET 9 con arquitectura por capas (Domain, Infrastructure, Applications y WebAPI). Incluye un SQL Server en Docker, endpoints REST minimal API y pruebas unitarias con NUnit.

## Requisitos

- Docker y Docker Compose
- .NET SDK 9.0
- Postman (o compatible con colecciones .json)

## Levantar base de datos (Docker Compose)

1) Desde la carpeta `thecnical-test`:

```
docker compose up -d
```

Esto levanta SQL Server en `sqlserver:1433` (contraseña `MyPassword123SA`). Si usas la API en el mismo compose, ya está configurada para usar ese host. Si la API corre local (fuera de Docker), la conexión por defecto en `appsettings.json` usa `localhost,1433`.

## Crear esquema y cargar semillas

El script de la BD `seed/million.sql` y semillas en `seed/inserts.sql`. Asegúrate de que el nombre de la base de datos sea consistente:

- El script usa `USE [million]`.
- La API por defecto usa `million` (ver `microservices/million-property-webapi/appsettings.json`).

Ejecutar el script dentro del contenedor:

```
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U SA -P "MyPassword123SA" \
  -Q "IF DB_ID('million') IS NULL CREATE DATABASE million;"

docker exec -i sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U SA -P "MyPassword123SA" \
  -d million -i /var/opt/mssql/seed/million.sql

docker exec -i sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U SA -P "MyPassword123SA" \
  -d million -i /var/opt/mssql/seed/inserts.sql
```

> Importante: Este repo no incluye migraciones EF. Si prefieres crear el esquema por migraciones, agrega una migración en `million-property-infrastructure` y aplica `dotnet ef database update` antes de sembrar.

## Ejecutar la Web API

Ejecutar local:

```
cd thecnical-test/microservices/million-property-webapi
dotnet run
```

Endpoints expuestos (ejemplos):

- Dummy: `GET http://localhost:8081/api/dummy`
- Propiedades:
  - Crear: `POST /api/properties`
  - Listar por dueño: `GET /api/properties/owners/{ownerId}`
  - Buscar por filtros: `GET /api/properties/search?ownerId=...&priceMin=...&priceMax=...&name=...&address=...&codeInternal=...&year=...`
  - Agregar imágenes (1..N): `POST /api/properties/{propertyId}/images`
  - Cambiar precio: `PATCH /api/properties/{propertyId}/price`
  - Actualizar (PUT): `PUT /api/properties/{propertyId}`

## Postman

Importa la colección `thecnical-test/million-property-webapi - v1.postman_collection.json` en Postman y apunta la variable de entorno `baseUrl` a `http://localhost:8081`.

## Pruebas unitarias (NUnit)

Ejecuta las pruebas:

```
cd thecnical-test/microservices/million-property-test
dotnet test
```

Incluyen pruebas para reglas de dominio en `PropertyService` (creación, duplicidad de `CodeInternal`, cambio de precio, manejo de imágenes).

## Estructura de carpetas

- `microservices/million-property-domain`: Entidades, Value Objects y servicios de dominio.
- `microservices/million-property-infrastructure`: EF Core, DbContext, Repositorios.
- `microservices/million-property-applications`: DTOs y casos de uso.
- `microservices/million-property-webapi`: Endpoints minimal API.
- `microservices/million-property-test`: Pruebas unitarias (NUnit).
- `seed`: Script SQL con datos iniciales.

