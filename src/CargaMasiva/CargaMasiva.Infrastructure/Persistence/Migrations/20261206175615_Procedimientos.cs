using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargaMasiva.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Procedimientos de Carga Masiva: reservar, confirmar y liberar periodos, y consolidar productos.
    /// Todos son idempotentes: si el mismo mensaje llega dos veces, la segunda vez no cambia nada.
    /// </summary>
    public partial class Procedimientos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Reserva TODO O NADA los periodos de una carga.
            //   RESERVADO: quedaron Activa para esta carga (o ya lo estaban: idempotente).
            //   RECHAZADA: algún periodo ya fue cargado con éxito antes (Confirmada).
            //   BLOQUEADA: otra carga está procesando alguno de esos periodos ahora mismo (Activa).
            migrationBuilder.Sql("""
                CREATE OR REPLACE PROCEDURE carga.sp_reservar_periodos(
                    p_id_carga  bigint,
                    p_periodos  text[],
                    INOUT p_resultado text DEFAULT NULL)
                LANGUAGE plpgsql
                SET search_path = carga, pg_temp
                AS $$
                DECLARE
                    v_periodo text;
                BEGIN
                    IF EXISTS (SELECT 1 FROM carga.carga_periodo
                               WHERE id_carga = p_id_carga AND estado IN ('Activa', 'Confirmada')) THEN
                        p_resultado := 'RESERVADO';
                        RETURN;
                    END IF;

                    IF EXISTS (SELECT 1 FROM carga.carga_periodo
                               WHERE periodo = ANY (p_periodos) AND estado = 'Confirmada') THEN
                        p_resultado := 'RECHAZADA';
                        RETURN;
                    END IF;

                    -- Bloque con EXCEPTION = subtransacción: si un INSERT choca, se deshacen TODOS los de este bloque.
                    BEGIN
                        -- Orden fijo: dos cargas con [01, 02] y [02, 01] no se bloquean mutuamente (sin deadlock).
                        FOR v_periodo IN SELECT DISTINCT p FROM unnest(p_periodos) AS p ORDER BY p LOOP
                            -- Si otra carga tiene el periodo Activa, el índice único parcial hace esperar
                            -- este INSERT hasta que la otra termine, y luego lo rechaza con unique_violation.
                            INSERT INTO carga.carga_periodo (id_carga, periodo, estado, creado_en)
                            VALUES (p_id_carga, v_periodo, 'Activa', now());
                        END LOOP;
                    EXCEPTION WHEN unique_violation THEN
                        IF EXISTS (SELECT 1 FROM carga.carga_periodo
                                   WHERE periodo = ANY (p_periodos) AND estado = 'Confirmada') THEN
                            p_resultado := 'RECHAZADA';
                        ELSE
                            p_resultado := 'BLOQUEADA';
                        END IF;
                        RETURN;
                    END;

                    p_resultado := 'RESERVADO';
                END;
                $$;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE PROCEDURE carga.sp_confirmar_periodos(p_id_carga bigint)
                LANGUAGE sql
                SET search_path = carga, pg_temp
                AS $$
                    UPDATE carga.carga_periodo SET estado = 'Confirmada'
                    WHERE id_carga = p_id_carga AND estado = 'Activa';
                $$;

                CREATE OR REPLACE PROCEDURE carga.sp_liberar_periodos(p_id_carga bigint)
                LANGUAGE sql
                SET search_path = carga, pg_temp
                AS $$
                    UPDATE carga.carga_periodo SET estado = 'Liberada'
                    WHERE id_carga = p_id_carga AND estado = 'Activa';
                $$;
                """);

            // Pasa el staging a producto en UNA sentencia por conjuntos (igual de rápido con 200 que con 200 000 filas).
            //   - Si un código se repite en el archivo, gana la primera fila (menor número de fila).
            //   - Si el código ya existía en producto, la fila va a registro_fallido con motivo 'Existente'.
            //   - Idempotente: si la carga ya se consolidó, devuelve los totales guardados sin tocar nada.
            migrationBuilder.Sql("""
                CREATE OR REPLACE PROCEDURE carga.sp_consolidar_carga(
                    p_id_carga bigint,
                    INOUT p_insertadas integer DEFAULT NULL,
                    INOUT p_existentes integer DEFAULT NULL)
                LANGUAGE plpgsql
                SET search_path = carga, pg_temp
                AS $$
                DECLARE
                    v_insertadas integer;
                    v_existentes integer;
                BEGIN
                    -- FOR UPDATE: si dos réplicas consolidan la misma carga a la vez, la segunda espera y luego ve el resultado.
                    SELECT insertadas, existentes INTO v_insertadas, v_existentes
                    FROM carga.resumen_carga
                    WHERE id_carga = p_id_carga
                    FOR UPDATE;

                    IF NOT FOUND THEN
                        RAISE EXCEPTION 'La carga % no tiene staging para consolidar', p_id_carga;
                    END IF;

                    IF v_insertadas IS NOT NULL THEN
                        p_insertadas := v_insertadas;
                        p_existentes := v_existentes;
                        RETURN;
                    END IF;

                    WITH primeras AS (
                        SELECT DISTINCT ON (codigo_producto)
                               numero_fila, codigo_producto, nombre_producto, precio, periodo
                        FROM carga.staging_fila
                        WHERE id_carga = p_id_carga
                        ORDER BY codigo_producto, numero_fila
                    ),
                    insertadas AS (
                        INSERT INTO carga.producto (codigo_producto, nombre, precio, periodo, id_carga, creado_en)
                        SELECT codigo_producto, nombre_producto, precio, periodo, p_id_carga, now()
                        FROM primeras
                        ON CONFLICT (codigo_producto) DO NOTHING
                        RETURNING codigo_producto
                    ),
                    existentes AS (
                        INSERT INTO carga.registro_fallido (id_carga, numero_fila, motivo, datos)
                        SELECT s.id_carga, s.numero_fila, 'Existente',
                               jsonb_build_object(
                                   'periodo', s.periodo,
                                   'codigoProducto', s.codigo_producto,
                                   'nombreProducto', s.nombre_producto,
                                   'precio', s.precio::text)
                        FROM carga.staging_fila s
                        WHERE s.id_carga = p_id_carga
                          AND NOT EXISTS (
                              SELECT 1
                              FROM insertadas i
                              JOIN primeras pr ON pr.codigo_producto = i.codigo_producto
                              WHERE pr.numero_fila = s.numero_fila)
                        RETURNING 1
                    )
                    SELECT (SELECT count(*) FROM insertadas), (SELECT count(*) FROM existentes)
                    INTO v_insertadas, v_existentes;

                    UPDATE carga.resumen_carga
                    SET insertadas = v_insertadas, existentes = v_existentes
                    WHERE id_carga = p_id_carga;

                    p_insertadas := v_insertadas;
                    p_existentes := v_existentes;
                END;
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP PROCEDURE IF EXISTS carga.sp_consolidar_carga(bigint, integer, integer);
                DROP PROCEDURE IF EXISTS carga.sp_liberar_periodos(bigint);
                DROP PROCEDURE IF EXISTS carga.sp_confirmar_periodos(bigint);
                DROP PROCEDURE IF EXISTS carga.sp_reservar_periodos(bigint, text[], text);
                """);
        }
    }
}
