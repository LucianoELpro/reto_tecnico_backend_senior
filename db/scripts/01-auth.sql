DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'auth') THEN
        CREATE SCHEMA auth;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS auth.__ef_migraciones (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migraciones PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'auth') THEN
            CREATE SCHEMA auth;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE TABLE auth.usuario (
        id bigint GENERATED ALWAYS AS IDENTITY,
        correo character varying(254) NOT NULL,
        password_hash text NOT NULL,
        permisos text[] NOT NULL,
        CONSTRAINT pk_usuario PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE TABLE auth.refresh_token (
        id bigint GENERATED ALWAYS AS IDENTITY,
        token_hash character varying(64) NOT NULL,
        usuario_id bigint NOT NULL,
        familia_id uuid NOT NULL,
        creado_en timestamp with time zone NOT NULL,
        expira_en timestamp with time zone NOT NULL,
        revocado_en timestamp with time zone,
        reemplazado_por character varying(64),
        CONSTRAINT pk_refresh_token PRIMARY KEY (id),
        CONSTRAINT fk_refresh_token_usuarios_usuario_id FOREIGN KEY (usuario_id) REFERENCES auth.usuario (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE INDEX ix_refresh_token_familia_id ON auth.refresh_token (familia_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE UNIQUE INDEX ix_refresh_token_token_hash ON auth.refresh_token (token_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE INDEX ix_refresh_token_usuario_id ON auth.refresh_token (usuario_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    CREATE UNIQUE INDEX ix_usuario_correo ON auth.usuario (correo);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM auth.__ef_migraciones WHERE "migration_id" = '20261205175439_Inicial') THEN
    INSERT INTO auth.__ef_migraciones (migration_id, product_version)
    VALUES ('20261205175439_Inicial', '10.0.15');
    END IF;
END $EF$;
COMMIT;

