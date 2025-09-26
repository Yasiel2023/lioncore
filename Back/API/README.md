# LionCore API

Una API REST moderna construida con .NET 8 y Clean Architecture.

## 🏗️ Arquitectura

Esta API implementa Clean Architecture con las siguientes capas:

- **API**: Capa de presentación (Controllers, Middleware)
- **Application**: Lógica de aplicación (CQRS, DTOs, Validators)
- **Domain**: Entidades y reglas de negocio
- **Infrastructure**: Acceso a datos y servicios externos

## 🚀 Características

- ✅ Clean Architecture
- ✅ CQRS Pattern con MediatR
- ✅ Entity Framework Core
- ✅ AutoMapper
- ✅ FluentValidation
- ✅ Serilog para logging
- ✅ Swagger/OpenAPI
- ✅ Soft Delete
- ✅ Value Objects
- ✅ Repository Pattern
- ✅ Unit of Work

## 🛠️ Tecnologías

- .NET 8
- Entity Framework Core 8
- MediatR
- AutoMapper
- FluentValidation
- Serilog
- Swagger/OpenAPI

## 📋 Endpoints

### Users
- `GET /api/users` - Obtener todos los usuarios
- `GET /api/users/{id}` - Obtener usuario por ID
- `POST /api/users` - Crear nuevo usuario
- `PUT /api/users/{id}` - Actualizar usuario
- `DELETE /api/users/{id}` - Eliminar usuario

### Products
- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto

## 🗄️ Base de Datos

La API utiliza SQL Server LocalDB por defecto. La cadena de conexión se encuentra en `appsettings.json`.

Para crear la base de datos, ejecuta:
```bash
dotnet ef database update --project Back/Infrastructure --startup-project Back/API
```

## 🚀 Ejecutar la aplicación

1. Restaura los paquetes NuGet:
```bash
dotnet restore
```

2. Ejecuta la aplicación:
```bash
dotnet run --project Back/API
```

3. Abre tu navegador en `https://localhost:7000` para ver la documentación de Swagger.

## 📝 Ejemplo de uso

### Crear un usuario
```json
POST /api/users
{
  "firstName": "Juan",
  "lastName": "Pérez",
  "email": "juan.perez@example.com",
  "password": "password123"
}
```

### Obtener todos los usuarios
```
GET /api/users
```

