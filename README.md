# Carga masiva de productos — microservicios .NET 10

Un usuario sube un Excel de productos. El archivo se guarda, se procesa de forma asíncrona por una cola
y, al terminar, el usuario recibe un correo con el resultado. Todo corre en Docker con un solo comando.

![Arquitectura](docs/diseno_arquitectura.png)

> El enunciado original del reto está en [`docs/enunciado.md`](docs/enunciado.md).

## Contenido

1. [Arquitectura](#1-arquitectura)
2. [Cómo levantarlo](#2-cómo-levantarlo)
3. [Usuarios de prueba](#3-usuarios-de-prueba)
4. [Endpoints](#4-endpoints)
5. [Flujo de una carga y sus estados](#5-flujo-de-una-carga-y-sus-estados)
6. [Decisiones de diseño](#6-decisiones-de-diseño)
7. [Pruebas](#7-pruebas)
8. [Resiliencia: cómo provocar fallos y verlos](#8-resiliencia-cómo-provocar-fallos-y-verlos)
9. [Mapa de conceptos](#9-mapa-de-conceptos)
10. [Estructura del repositorio](#10-estructura-del-repositorio)
11. [Desarrollo local sin Docker](#11-desarrollo-local-sin-docker)

---

## 1. Arquitectura

| Servicio | Puerto (host) | Qué hace |
|---|---|---|
| **web** (React + nginx) | 3000 | Login, subida, historial y detalle con seguimiento en vivo |
| **gateway** (YARP) | 5000 | Puerta única: valida el JWT, aplica límites de peticiones, propaga el `X-Correlation-Id` y reenvía |
| **auth** | 5001 | Login y refresh. Emite JWT firmados con RS256 (llave privada) |
| **control** | 5002 | Recibe el Excel, lo guarda en SeaweedFS, registra la carga en `Pendiente` y publica `carga.registrada` |
| **carga-masiva** | — (escalable) | Consume `carga.registrada`, limpia y valida filas, aplica la regla de periodos, consolida productos y publica `carga.finalizada` |
| **notificaciones** | — | Consume `carga.finalizada` y envía el correo (MailKit) |
| postgres | 5433 | Una base `reto`, **un esquema y un usuario por servicio** |
| rabbitmq | 5672 / 15672 | Exchange `cargas.topic`, colas `carga_masiva` y `notificaciones` (cada una con cola de reintento y DLQ) |
| seaweedfs | 8888 | Almacenamiento de los archivos (`/cargas/{idCarga}/{archivo}`) |
| mailpit | 8025 | SMTP falso: los correos se ven en su web |

Cada servicio de negocio sigue **arquitectura limpia** en cuatro proyectos:

```
X.Domain          entidades y reglas puras (no depende de nada)
X.Application     casos de uso (CQRS: Commands/ y Queries/) y puertos (Abstractions/)
X.Infrastructure  adaptadores: EF Core, Dapper, RabbitMQ, SeaweedFS, MailKit
X.Api / Worker    composition root: endpoints, DI y arranque
```

Las piezas técnicas compartidas (CQRS propio con decoradores, `Result`, correlación, outbox/inbox,
consumidor RabbitMQ) están en `src/BuildingBlocks` ([detalle](src/BuildingBlocks/README.md)).
Los servicios **no comparten dominio**: solo el formato JSON de los mensajes.

## 2. Cómo levantarlo

**Requisitos:** Docker Desktop, PowerShell y Git (trae `openssl`).

```powershell
# 1. Llaves RSA del JWT (quedan en secrets/, que no se sube al repo)
./scripts/generar-llaves.ps1

# 2. Variables de entorno: copiar la plantilla y poner tus valores
Copy-Item .env.example .env
#    edita .env: contraseñas de PostgreSQL, RabbitMQ y de los usuarios de prueba

# 3. Todo arriba (la primera vez compila las imágenes)
docker compose up -d --build
```

| Qué | Dónde |
|---|---|
| Aplicación web | http://localhost:3000 |
| API (Gateway) | http://localhost:5000 |
| Correos enviados (Mailpit) | http://localhost:8025 |
| Colas (RabbitMQ) | http://localhost:15672 (usuario y clave de tu `.env`) |
| Archivos (SeaweedFS) | http://localhost:8888/cargas/ |

**Escalar el procesamiento a 3 réplicas:** `docker compose up -d --scale carga-masiva=3`.
La regla de periodos se sigue cumpliendo (la garantiza la base de datos, no la memoria de un proceso).

## 3. Usuarios de prueba

Se crean al arrancar Auth si la tabla está vacía. Las contraseñas **no están en el código**: salen de tu `.env`.

| Correo | Contraseña | Permisos |
|---|---|---|
| `cargador@reto.local` | `SEMILLA_PASSWORD_CARGADOR` | `cargas:crear` (puede subir) |
| `lector@reto.local` | `SEMILLA_PASSWORD_LECTOR` | ninguno (solo consulta lo suyo; subir → 403) |

Archivo de ejemplo: [`samples/carga_masiva_productos.xlsx`](samples/carga_masiva_productos.xlsx) (200 filas, 3 periodos).

## 4. Endpoints

Todos por el Gateway (`http://localhost:5000`). Errores en formato **ProblemDetails** con `correlationId`.

| Método y ruta | Servicio | Token | Respuesta |
|---|---|---|---|
| `POST /auth/login` | auth | no | `200` `{ accessToken, refreshToken, expiraEn }` · `401` · `429` |
| `POST /auth/refresh` | auth | no | `200` (rota el refresh) · `401` (reutilizar uno rotado revoca la sesión) |
| `POST /cargas` (multipart, campo `archivo`) | control | `cargas:crear` | `202` `{ idCarga }` + `Location` · `400` (no es Excel o pasa de 10 MB) · `403` · `413` (más de 12 MB) · `503` |
| `GET /cargas?pagina=&tamano=` | control | sí | `200` historial paginado del usuario |
| `GET /cargas/{id}` | control | sí | `200` estado e historial de transiciones · `404` |
| `GET /cargas/{id}/resumen` | carga-masiva | sí | `200` leídas, válidas, inválidas, vacías, insertadas, existentes |
| `GET /cargas/{id}/registros?pagina=&tamano=` | carga-masiva | sí | `200` productos insertados |
| `GET /cargas/{id}/fallidos?pagina=&tamano=` | carga-masiva | sí | `200` filas rechazadas con motivo y datos crudos |

Límites (por minuto): login 5 por IP · subida 10 por usuario · resto 100 por usuario. Al pasarse: `429` con `Retry-After`.

Para probarlos:

- **Postman:** [`postman/`](postman/) — colección con casos positivos y negativos (401, 403, 400, 404, 429).
  Importa la colección y el entorno, y escribe `passwordCargador` y `passwordLector` en el entorno.
- **Visual Studio:** archivos `.http` de cada API (`src/*/*.Api/*.http`). Las contraseñas van en
  `http-client.env.json.user` (raíz del repo, ignorado por git).

## 5. Flujo de una carga y sus estados

```
Web ─► Gateway ─► Control ──(guarda)──► SeaweedFS
                     │  Pendiente + outbox (misma transacción)
                     ▼
              RabbitMQ: carga.registrada ─► Carga Masiva
                                               │ EnProceso → reserva periodos → staging (COPY)
                                               │ → consolida (1 sentencia) → Cargado → Finalizado
                                               ▼
                         RabbitMQ: carga.finalizada ─► Notificaciones ─► correo ─► Notificado
```

```
Pendiente ─► EnProceso ─► Cargado ─► Finalizado ─► Notificado
    │            ├──────► Rechazada  (algún periodo ya fue cargado antes)
    │            ├──────► Bloqueada  (otra carga procesa el mismo periodo ahora)
    └────────────┴──────► Fallida    (archivo mal formado, almacenamiento caído o reintentos agotados)
```

- El estado **solo** cambia con el procedimiento `control.sp_transicionar_estado`. Las transiciones válidas
  son datos (`control.transicion_permitida`), y cada cambio queda en `control.carga_estado_historial`.
- Carga Masiva y Notificaciones **no pueden** hacer `UPDATE` en las tablas de Control: su usuario de base de
  datos solo tiene permiso para ejecutar ese procedimiento.
- Se envía correo en **todo** desenlace; solo `Finalizado` pasa a `Notificado`.

**Reglas de limpieza de filas** (dominio de Carga Masiva, una clase por regla):
fila con las 4 columnas vacías → se ignora · `Periodo` debe ser `AAAA-MM` · `CodigoProducto` obligatorio y en
mayúsculas · `NombreProducto` vacío → `SIN NOMBRE` · `Precio` vacío → `0`, acepta coma o punto, se redondea a
2 decimales, texto o negativo → fila inválida · código ya existente → `Existente` · código repetido en el
archivo → gana la primera fila. Las columnas se buscan **por nombre** (sin importar orden ni mayúsculas).

## 6. Decisiones de diseño

| Decisión | Por qué |
|---|---|
| **Outbox** en Control y Carga Masiva | El mensaje se guarda en la misma transacción que el dato. Un proceso aparte lo publica (con confirmación de RabbitMQ). Nunca queda una carga sin su mensaje ni un mensaje sin su carga. |
| **Inbox** + procedimientos **idempotentes** | RabbitMQ puede entregar un mensaje dos veces. El `MessageId` procesado se registra y cada paso se puede repetir sin duplicar productos ni correos. |
| **Reintentos con cola de espera (TTL 10 s) y DLQ** | Un error transitorio se reintenta; tras agotar los intentos el mensaje va a `*.dlq` y la carga queda `Fallida`. Un error permanente (Excel mal formado) va directo a `Fallida`, sin reintentos. |
| **Índice único parcial** por periodo (`Activa` o `Confirmada`) | La regla "un periodo, una carga" la garantiza PostgreSQL aunque corran varias réplicas. La reserva es todo o nada y en orden fijo (sin deadlocks). |
| **Consolidación por conjuntos** | Un solo `INSERT … SELECT … ON CONFLICT` pasa el staging a `producto`: igual de rápido con 200 que con 200 000 filas. El staging entra con `COPY` binario. |
| **Un esquema y un usuario por servicio** | Mínimo privilegio: un servicio no puede leer ni escribir los datos de otro. Lo impone la base de datos. |
| **JWT RS256** | Solo Auth tiene la llave privada. Gateway, Control y Carga Masiva verifican con la pública (defensa en profundidad: se valida en el Gateway **y** en cada servicio). |
| **Refresh token con rotación** | Cada uso entrega uno nuevo. Reutilizar uno ya rotado se trata como robo y revoca toda la sesión. |
| **Validación de la firma del archivo** | La extensión se falsifica; el contenido no tanto: un `.xlsx` es un ZIP y empieza con `50 4B 03 04`. |
| **CQRS** | Comandos con EF Core (reglas y transacciones); consultas con Dapper (rápidas y con la forma exacta de la pantalla). Despachador y decoradores propios (validación y logging), sin MediatR. |
| **Resiliencia** | SeaweedFS y SMTP con reintentos exponenciales, circuit breaker y timeouts (Polly). Rate limiting en el Gateway. |
| **Trazabilidad** | Un `X-Correlation-Id` acompaña la petición por el Gateway, los servicios, los mensajes (propiedad AMQP) y los logs JSON. |
| **IP real detrás de proxies** | Cada servicio solo acepta `X-Forwarded-For` del proxy que tiene delante (IP fija en la red de Docker): nadie puede inventarse una IP para saltarse los límites. |
| **Token en memoria en la web** | El access token no va a `localStorage` (XSS). El refresh va en `sessionStorage` y se rota en cada uso. La API se sirve bajo `/api` desde el mismo origen (sin CORS). |

## 7. Pruebas

```bash
dotnet test RetoTecnico.slnx
```

Las pruebas de integración levantan **PostgreSQL, RabbitMQ y Mailpit reales** con Testcontainers
(Docker debe estar corriendo). Usan el mismo script `db/init` que docker-compose.

| Riesgo | Prueba que lo cubre |
|---|---|
| El mismo mensaje llega dos veces | `Consumidor_MensajeRepetido_SeProcesaUnaSolaVez`, `Consumidor_MensajeRepetido_EnviaUnSoloCorreo` |
| Dos cargas del mismo periodo a la vez | `Reservar_DosCargasEnParalelo_SoloUnaReserva` |
| Columnas en otro orden o faltantes | `Leer_ColumnasEnOtroOrdenYMayusculas_LeeIgual`, `Leer_SinColumnaCodigoProducto_LanzaFormatoInvalido` |
| Precio escrito como texto | `Procesar_PrecioConComa_LoInterpreta`, `Procesar_PrecioTexto_DevuelveInvalida` |
| Archivo renombrado o solo encabezados | `Subir_RenombradoSinFirmaZip_DevuelveValidation`, `Leer_SoloEncabezados_DevuelveCeroFilas` |
| Error transitorio persistente | `Consumidor_FallaTresVeces_VaADlqYCargaQuedaFallida` |
| Nadie cambia el estado sin el procedimiento | `Transicion_ComoCargaSvc_FuncionaPeroUpdateDirectoFalla` |

Cliente web: `cd web && npm run lint && npm run build`.

## 8. Resiliencia: cómo provocar fallos y verlos

| Escenario | Comando | Qué se observa |
|---|---|---|
| Almacenamiento caído | `docker compose stop seaweedfs` y subir un archivo | Reintentos en los logs de Control, `503` y la carga en `Fallida` |
| SMTP caído y recuperado | `docker compose stop mailpit`, subir, y `docker compose start mailpit` antes de un minuto | Reintentos en Notificaciones; el correo llega y la carga queda `Notificado` |
| Caída del procesador | `docker compose stop carga-masiva` con un mensaje en cola, luego `start` | El mensaje se procesa una sola vez |
| Trazabilidad | `docker compose logs -f` | El mismo `CorrelationId` en Gateway, Control, Carga Masiva y Notificaciones |
| Mensajes muertos | Panel de RabbitMQ → colas `*.dlq` | Mensajes que agotaron sus reintentos, para revisarlos a mano |

## 9. Mapa de conceptos

| Concepto | Dónde se ve |
|---|---|
| SRP | Un handler por caso de uso; Control no procesa, Carga Masiva no notifica |
| OCP | Decoradores del despachador; reglas de fila (`IReglaFila`) y plantillas de correo (`IPlantillaCorreo`) nuevas sin tocar las existentes |
| LSP | Cualquier `IAlmacenamientoArchivos`, `IDescargaArchivos` o `IEnviadorCorreo` es intercambiable, incluidas las falsas de las pruebas |
| ISP | Puertos pequeños: publicar y consumir separados; lectura y escritura separadas |
| DIP | Application define las interfaces; Infrastructure las implementa |
| Arquitectura limpia | Dependencias siempre hacia adentro: Api → Infrastructure → Application → Domain |
| CQRS | Comandos con EF Core, consultas con Dapper |
| Encapsulamiento | Entidades que solo nacen válidas; estado solo por procedimiento; permisos de BD por esquema |
| Consistencia distribuida | Outbox, inbox, idempotencia, DLQ |
| Concurrencia | Índice único parcial de periodo; `SELECT … FOR UPDATE` en la transición |
| Patrones | Decorador, Estrategia, Adaptador, Máquina de estados, Outbox/Inbox |

## 10. Estructura del repositorio

```
src/
  BuildingBlocks/   piezas técnicas compartidas (Application, Web, Persistence, Messaging.RabbitMq)
  Gateway/          Gateway.Api (YARP)
  Auth/             Domain · Application · Infrastructure · Api
  Control/          Domain · Application · Infrastructure · Api
  CargaMasiva/      Domain · Application · Infrastructure · Api
  Notificaciones/   Domain · Application · Infrastructure · Worker
tests/              una suite por servicio + TestSupport (contenedores compartidos)
web/                cliente React (Vite + TypeScript), servido por nginx
db/init/            esquemas y usuarios (lo ejecuta PostgreSQL al crear el volumen)
db/scripts/         copia legible del esquema de cada servicio
postman/            colección y entorno
samples/            Excel de ejemplo
scripts/            generación de llaves
```

## 11. Desarrollo local sin Docker

Con la infraestructura en Docker (`docker compose up -d postgres rabbitmq seaweedfs mailpit`), cada
servicio se puede ejecutar con F5 en Visual Studio. Los secretos van en *user-secrets* (nunca en el repo):

```powershell
dotnet user-secrets set "ConnectionStrings:Control" "Host=localhost;Port=5433;Database=reto;Username=control_svc;Password=<tu clave>;Gss Encryption Mode=Disable" --project src/Control/Control.Api
dotnet user-secrets set "RabbitMq:Usuario" "<usuario>" --project src/Control/Control.Api
dotnet user-secrets set "RabbitMq:Password" "<clave>" --project src/Control/Control.Api
```

Lo mismo para `Auth.Api` (`ConnectionStrings:Auth`, `Semilla:*`), `CargaMasiva.Api` (`ConnectionStrings:Carga`)
y `Notificaciones.Worker` (`ConnectionStrings:Notificaciones`). Puertos en local: Auth 5001, Control 5002,
Carga Masiva 5003, Notificaciones 5004, Gateway 5000 y web 3000 (`cd web && npm install && npm run dev`).
