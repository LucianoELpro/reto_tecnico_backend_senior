# Scripts de base de datos

Copia legible del esquema de cada servicio, generada desde las migraciones de EF Core con:

```bash
dotnet ef migrations script --idempotent --project src/<Servicio>/<Servicio>.Infrastructure -o db/scripts/<archivo>.sql
```

Los servicios aplican sus migraciones solos al arrancar (con `pg_advisory_lock`, una réplica a la vez).
Estos scripts sirven para revisar el modelo o para crear la base a mano.

| Orden | Script | Se ejecuta como | Contenido |
|---|---|---|---|
| 0 | `db/init/01-esquemas-y-usuarios.sh` | `postgres` | Base `reto`, un esquema y un usuario por servicio |
| 1 | `01-auth.sql` | `auth_svc` | `usuario`, `refresh_token` |
| 2 | `02-control.sql` | `control_svc` | `carga_archivo`, `carga_estado_historial`, `transicion_permitida`, `outbox` y `sp_transicionar_estado` |
| 3 | `03-carga.sql` | `carga_svc` | `carga_periodo`, `producto`, `staging_fila`, `registro_fallido`, `resumen_carga`, `inbox`, `outbox` y los procedimientos de reserva y consolidación |
| 4 | `04-notificaciones.sql` | `notificacion_svc` | `inbox`, `notificacion_enviada` |

Los scripts son idempotentes: se pueden ejecutar más de una vez sin error.
