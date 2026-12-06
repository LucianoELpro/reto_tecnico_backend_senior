# BuildingBlocks

Piezas **técnicas** compartidas por todos los microservicios. Cero lógica de negocio.

## Regla de lectura

- `Abstractions/` → **contratos** (interfaces). Es lo único que usan los servicios.
- Resto de carpetas → **implementaciones** `internal`. Nadie fuera de aquí las ve.
- `DependencyInjection/` → la **única puerta**: un método de extensión registra todo.

## BuildingBlocks.Application (no sabe nada de HTTP)

| Carpeta | Qué contiene |
|---|---|
| `Abstractions/Cqrs` | `ICommand`, `IQuery`, sus handlers e `IDispatcher` |
| `Abstractions/Messaging` | `MessageEnvelope`, `IMessagePublisher`, `IMessageHandler`, `IMessageExhaustedHandler`, `IOutbox` |
| `Abstractions/Correlation` | `ICorrelationContext` |
| `Results` | `Result`, `Result<T>`, `Error`, `ErrorType` |
| `Cqrs` | `Dispatcher` (internal) |
| `Cqrs/Decorators` | Validación y logging para comandos y consultas (internal) |
| `DependencyInjection` | `AddCqrs(assembly)` |

## BuildingBlocks.Web (solo para APIs)

| Carpeta | Qué contiene |
|---|---|
| `Correlation` | Middleware `X-Correlation-Id` (internal) y el nombre del header |
| `ExceptionHandling` | `GlobalExceptionHandler`: 500 en ProblemDetails (internal) |
| `Results` | `ToHttpResult()`: `Result` → 200/400/401/403/404/409/503 |
| `Security` | Verificación del JWT con la llave pública y lectura de claims (`ObtenerCorreo`) |
| `DependencyInjection` | `AddBuildingBlocksWeb()`, `UseBuildingBlocks()`, `AddSerilogJson()`, `AddJwtVerificacion()` |

## BuildingBlocks.Persistence (EF Core relacional)

| Carpeta | Qué contiene |
|---|---|
| `Migrations` | `MigrarConCandadoAsync()`: migra al arrancar con `pg_advisory_lock`, una sola réplica a la vez |
| `Outbox` / `Inbox` | Tablas `outbox` e `inbox` en el esquema de cada servicio; `IOutbox` sobre EF Core |
| `Dapper` | `DapperPostgres.Configurar()`: timestamptz → `DateTimeOffset` |
| `DependencyInjection` | `AddOutbox<TContext>()`, `ConfigurarOutbox()`, `ConfigurarInbox()` |

## BuildingBlocks.Messaging.RabbitMq

| Carpeta | Qué contiene |
|---|---|
| `Conexion` | Una conexión por proceso, topología (exchange `cargas.topic`, colas, reintento y DLQ) y health check |
| `Publicacion` | `RabbitMqPublisher`: publica con confirmación y `mandatory` |
| `Outbox` | `OutboxPublisherService<TContext>`: publica los pendientes con `FOR UPDATE SKIP LOCKED` |
| `Consumo` | `RabbitMqConsumerService<T, TContext>`: ack manual, inbox, reintento con TTL y DLQ |
| `DependencyInjection` | `AddRabbitMq()`, `AddOutboxPublisher<TContext>()`, `AddConsumidor<T, TContext>()` |

## Uso en un servicio

```csharp
builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddCqrs(typeof(AlgunHandler).Assembly);

app.UseBuildingBlocks();
```

## Flujo de una petición

```
HTTP → CorrelationIdMiddleware → Endpoint → IDispatcher
     → LoggingDecorator → ValidationDecorator → Handler → Result
     → ToHttpResult() → HTTP
(excepción inesperada en cualquier punto → GlobalExceptionHandler → 500)
```
