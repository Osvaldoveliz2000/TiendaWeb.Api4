# TiendaWeb.Api – checklist rápido de ejecución

## 1) Arranque de la API

- Ejecuta: `dotnet run`
- Por configuración actual (HTTP), escucha en:
  - `http://localhost:5224`

> Si necesitas `https://localhost:5001`, habilita HTTPS en `Properties/launchSettings.json` (agregando un `sslPort`) o configura `ASPNETCORE_URLS`.

## 2) PostgreSQL (VM)

- Host: `10.12.13.131`
- Port: `5432`
- Database: `catalogo`
- Username: `osvaldo`
- Password: `12345`

## 3) Requisitos de seguridad para consumir la API

Actualmente la API exige **2 cosas** en la mayoría de endpoints:

1. Header `X-API-KEY: tienda-mvc`
2. JWT Bearer: `Authorization: Bearer <token>`

### Login (obtener token)

`POST /api/auth/login?user=admin&pass=admin123`

Debe incluir:
- `X-API-KEY: tienda-mvc`

Respuesta:
- `{ "token": "..." }`

### Productos (Admin para escribir)

- `GET /api/productos` -> requiere JWT válido
- `POST/PUT/DELETE /api/productos` -> requiere JWT con rol `Admin`

### Carrito

- `POST /api/carrito/agregar?clienteId=1&productoId=2&cantidad=1`
- `GET /api/carrito/1`
- `DELETE /api/carrito/10`

### Pedidos

- `POST /api/pedidos/confirmar?clienteId=1`

### Pagos

- `POST /api/pagos/pagar?pedidoId=1&metodo=Tarjeta`

## 4) CORS (si hay problemas)

Si el navegador bloquea por CORS, habilitar en `Program.cs`:

- `builder.Services.AddCors();`
- `app.UseCors(x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());`

