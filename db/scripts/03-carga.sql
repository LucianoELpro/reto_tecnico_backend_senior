DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'carga') THEN
        CREATE SCHEMA carga;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS carga.__ef_migraciones (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migraciones PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'carga') THEN
            CREATE SCHEMA carga;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.carga_periodo (
        id bigint GENERATED ALWAYS AS IDENTITY,
        id_carga bigint NOT NULL,
        periodo character varying(7) NOT NULL,
        estado character varying(12) NOT NULL,
        creado_en timestamp with time zone NOT NULL,
        CONSTRAINT pk_carga_periodo PRIMARY KEY (id),
        CONSTRAINT ck_carga_periodo_estado CHECK (estado IN ('Activa', 'Confirmada', 'Liberada'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.inbox (
        message_id uuid NOT NULL,
        procesado_en timestamp with time zone NOT NULL,
        CONSTRAINT pk_inbox PRIMARY KEY (message_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.outbox (
        id uuid NOT NULL,
        tipo character varying(100) NOT NULL,
        routing_key character varying(100) NOT NULL,
        payload jsonb NOT NULL,
        correlation_id character varying(64) NOT NULL,
        creado_en timestamp with time zone NOT NULL,
        publicado_en timestamp with time zone,
        CONSTRAINT pk_outbox PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.producto (
        id bigint GENERATED ALWAYS AS IDENTITY,
        codigo_producto character varying(50) NOT NULL,
        nombre character varying(200) NOT NULL,
        precio numeric(12,2) NOT NULL,
        periodo character varying(7) NOT NULL,
        id_carga bigint NOT NULL,
        creado_en timestamp with time zone NOT NULL,
        CONSTRAINT pk_producto PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.registro_fallido (
        id bigint GENERATED ALWAYS AS IDENTITY,
        id_carga bigint NOT NULL,
        numero_fila integer NOT NULL,
        motivo character varying(500) NOT NULL,
        datos jsonb NOT NULL,
        CONSTRAINT pk_registro_fallido PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.resumen_carga (
        id_carga bigint NOT NULL,
        leidas integer NOT NULL,
        validas integer NOT NULL,
        invalidas integer NOT NULL,
        vacias integer NOT NULL,
        insertadas integer,
        existentes integer,
        CONSTRAINT pk_resumen_carga PRIMARY KEY (id_carga)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE TABLE carga.staging_fila (
        id_carga bigint NOT NULL,
        numero_fila integer NOT NULL,
        periodo character varying(7) NOT NULL,
        codigo_producto character varying(50) NOT NULL,
        nombre_producto character varying(200) NOT NULL,
        precio numeric(12,2) NOT NULL,
        CONSTRAINT pk_staging_fila PRIMARY KEY (id_carga, numero_fila)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE INDEX ix_carga_periodo_id_carga ON carga.carga_periodo (id_carga);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE UNIQUE INDEX ux_carga_periodo_periodo_vivo ON carga.carga_periodo (periodo) WHERE estado IN ('Activa', 'Confirmada');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE INDEX ix_outbox_creado_en ON carga.outbox (creado_en) WHERE publicado_en IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE UNIQUE INDEX ix_producto_codigo_producto ON carga.producto (codigo_producto);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE INDEX ix_producto_id_carga ON carga.producto (id_carga);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    CREATE UNIQUE INDEX ix_registro_fallido_id_carga_numero_fila ON carga.registro_fallido (id_carga, numero_fila);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175606_Inicial') THEN
    INSERT INTO carga.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206175606_Inicial', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175615_Procedimientos') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175615_Procedimientos') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175615_Procedimientos') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206175615_Procedimientos') THEN
    INSERT INTO carga.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206175615_Procedimientos', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206181159_UsuarioEnResumen') THEN
    ALTER TABLE carga.resumen_carga ADD usuario character varying(254) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM carga.__ef_migraciones WHERE "migration_id" = '20261206181159_UsuarioEnResumen') THEN
    INSERT INTO carga.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206181159_UsuarioEnResumen', '10.0.15');
    END IF;
END $EF$;
COMMIT;

