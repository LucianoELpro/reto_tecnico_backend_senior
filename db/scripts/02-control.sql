DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'control') THEN
        CREATE SCHEMA control;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS control.__ef_migraciones (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migraciones PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'control') THEN
            CREATE SCHEMA control;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE TABLE control.carga_archivo (
        id bigint GENERATED ALWAYS AS IDENTITY,
        nombre_archivo character varying(255) NOT NULL,
        tamano_bytes bigint NOT NULL,
        usuario character varying(254) NOT NULL,
        estado character varying(20) NOT NULL,
        ruta_archivo character varying(1024),
        fecha_registro timestamp with time zone NOT NULL,
        fecha_fin timestamp with time zone,
        CONSTRAINT pk_carga_archivo PRIMARY KEY (id),
        CONSTRAINT ck_carga_archivo_estado CHECK (estado IN ('Pendiente', 'EnProceso', 'Cargado', 'Finalizado', 'Notificado', 'Rechazada', 'Bloqueada', 'Fallida'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE TABLE control.outbox (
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
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE TABLE control.transicion_permitida (
        desde character varying(20) NOT NULL,
        hacia character varying(20) NOT NULL,
        CONSTRAINT pk_transicion_permitida PRIMARY KEY (desde, hacia)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE TABLE control.carga_estado_historial (
        id bigint GENERATED ALWAYS AS IDENTITY,
        id_carga bigint NOT NULL,
        estado_anterior character varying(20) NOT NULL,
        estado_nuevo character varying(20) NOT NULL,
        origen character varying(50) NOT NULL,
        detalle character varying(2000),
        fecha timestamp with time zone NOT NULL,
        CONSTRAINT pk_carga_estado_historial PRIMARY KEY (id),
        CONSTRAINT fk_carga_estado_historial_carga_archivo_id_carga FOREIGN KEY (id_carga) REFERENCES control.carga_archivo (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('Cargado', 'Fallida');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('Cargado', 'Finalizado');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('EnProceso', 'Bloqueada');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('EnProceso', 'Cargado');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('EnProceso', 'Fallida');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('EnProceso', 'Rechazada');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('Finalizado', 'Notificado');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('Pendiente', 'EnProceso');
    INSERT INTO control.transicion_permitida (desde, hacia)
    VALUES ('Pendiente', 'Fallida');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE INDEX ix_carga_archivo_usuario_fecha_registro ON control.carga_archivo (usuario, fecha_registro DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE INDEX ix_carga_estado_historial_id_carga_fecha ON control.carga_estado_historial (id_carga, fecha);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    CREATE INDEX ix_outbox_creado_en ON control.outbox (creado_en) WHERE publicado_en IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206173945_Inicial') THEN
    INSERT INTO control.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206173945_Inicial', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206174005_ProcedimientoTransicion') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206174005_ProcedimientoTransicion') THEN
    REVOKE ALL ON PROCEDURE control.sp_transicionar_estado(bigint, text, text, text, text) FROM PUBLIC;
    GRANT USAGE ON SCHEMA control TO carga_svc, notificacion_svc;
    GRANT EXECUTE ON PROCEDURE control.sp_transicionar_estado(bigint, text, text, text, text)
        TO carga_svc, notificacion_svc;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM control.__ef_migraciones WHERE "migration_id" = '20261206174005_ProcedimientoTransicion') THEN
    INSERT INTO control.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206174005_ProcedimientoTransicion', '10.0.15');
    END IF;
END $EF$;
COMMIT;

