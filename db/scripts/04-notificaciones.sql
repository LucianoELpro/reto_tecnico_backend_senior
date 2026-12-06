DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'notificacion') THEN
        CREATE SCHEMA notificacion;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS notificacion.__ef_migraciones (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migraciones PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM notificacion.__ef_migraciones WHERE "migration_id" = '20261206181802_Inicial') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'notificacion') THEN
            CREATE SCHEMA notificacion;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM notificacion.__ef_migraciones WHERE "migration_id" = '20261206181802_Inicial') THEN
    CREATE TABLE notificacion.inbox (
        message_id uuid NOT NULL,
        procesado_en timestamp with time zone NOT NULL,
        CONSTRAINT pk_inbox PRIMARY KEY (message_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM notificacion.__ef_migraciones WHERE "migration_id" = '20261206181802_Inicial') THEN
    CREATE TABLE notificacion.notificacion_enviada (
        message_id uuid NOT NULL,
        id_carga bigint NOT NULL,
        para character varying(254) NOT NULL,
        asunto character varying(300) NOT NULL,
        enviado_en timestamp with time zone NOT NULL,
        CONSTRAINT pk_notificacion_enviada PRIMARY KEY (message_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM notificacion.__ef_migraciones WHERE "migration_id" = '20261206181802_Inicial') THEN
    CREATE INDEX ix_notificacion_enviada_id_carga ON notificacion.notificacion_enviada (id_carga);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM notificacion.__ef_migraciones WHERE "migration_id" = '20261206181802_Inicial') THEN
    INSERT INTO notificacion.__ef_migraciones (migration_id, product_version)
    VALUES ('20261206181802_Inicial', '10.0.15');
    END IF;
END $EF$;
COMMIT;

