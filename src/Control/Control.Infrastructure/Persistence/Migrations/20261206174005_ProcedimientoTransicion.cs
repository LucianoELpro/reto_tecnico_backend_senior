using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Control.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// La única puerta para cambiar el estado de una carga. Nadie hace UPDATE directo:
    /// Carga Masiva y Notificaciones solo pueden ejecutar este procedimiento.
    /// </summary>
    public partial class ProcedimientoTransicion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE PROCEDURE control.sp_transicionar_estado(
                    p_id_carga     bigint,
                    p_estado_nuevo text,
                    p_origen       text,
                    p_detalle      text,
                    INOUT p_resultado text DEFAULT NULL)
                LANGUAGE plpgsql
                -- Corre con los permisos del dueño (control_svc): quien lo llama no necesita permisos sobre las tablas.
                SECURITY DEFINER
                -- Fija el search_path para que nadie pueda colar sus propias tablas o funciones.
                SET search_path = control, pg_temp
                AS $$
                DECLARE
                    v_actual text;
                BEGIN
                    -- FOR UPDATE: bloquea la fila hasta terminar; dos transiciones a la vez se ponen en fila.
                    SELECT estado INTO v_actual
                    FROM control.carga_archivo
                    WHERE id = p_id_carga
                    FOR UPDATE;

                    IF NOT FOUND THEN
                        p_resultado := 'NO_EXISTE';
                        RETURN;
                    END IF;

                    -- Idempotente: un mensaje repetido pide el estado en que ya está y no pasa nada.
                    IF v_actual = p_estado_nuevo THEN
                        p_resultado := 'SIN_CAMBIO';
                        RETURN;
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM control.transicion_permitida
                        WHERE desde = v_actual AND hacia = p_estado_nuevo) THEN
                        p_resultado := 'TRANSICION_INVALIDA';
                        RETURN;
                    END IF;

                    UPDATE control.carga_archivo
                    SET estado = p_estado_nuevo,
                        fecha_fin = CASE
                            WHEN p_estado_nuevo IN ('Finalizado', 'Rechazada', 'Bloqueada', 'Fallida') THEN now()
                            ELSE fecha_fin
                        END
                    WHERE id = p_id_carga;

                    INSERT INTO control.carga_estado_historial (id_carga, estado_anterior, estado_nuevo, origen, detalle, fecha)
                    VALUES (p_id_carga, v_actual, p_estado_nuevo, p_origen, p_detalle, now());

                    p_resultado := 'OK';
                END;
                $$;
                """);

            // Por defecto PUBLIC puede ejecutar cualquier procedimiento: se cierra y se abre solo a quien lo necesita.
            migrationBuilder.Sql("""
                REVOKE ALL ON PROCEDURE control.sp_transicionar_estado(bigint, text, text, text, text) FROM PUBLIC;
                GRANT USAGE ON SCHEMA control TO carga_svc, notificacion_svc;
                GRANT EXECUTE ON PROCEDURE control.sp_transicionar_estado(bigint, text, text, text, text)
                    TO carga_svc, notificacion_svc;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP PROCEDURE IF EXISTS control.sp_transicionar_estado(bigint, text, text, text, text);
                REVOKE USAGE ON SCHEMA control FROM carga_svc, notificacion_svc;
                """);
        }
    }
}
