#!/bin/sh
# Se ejecuta solo la primera vez que PostgreSQL crea el volumen.
# Una base "reto", un esquema por servicio y un usuario dueño solo de su esquema.
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" \
  -v auth_pass="$AUTH_DB_PASSWORD" \
  -v control_pass="$CONTROL_DB_PASSWORD" \
  -v carga_pass="$CARGA_DB_PASSWORD" \
  -v notificacion_pass="$NOTIFICACION_DB_PASSWORD" <<'EOSQL'
CREATE DATABASE reto;
\connect reto

REVOKE ALL ON DATABASE reto FROM PUBLIC;
REVOKE ALL ON SCHEMA public FROM PUBLIC;

CREATE ROLE auth_svc         LOGIN PASSWORD :'auth_pass';
CREATE ROLE control_svc      LOGIN PASSWORD :'control_pass';
CREATE ROLE carga_svc        LOGIN PASSWORD :'carga_pass';
CREATE ROLE notificacion_svc LOGIN PASSWORD :'notificacion_pass';

GRANT CONNECT ON DATABASE reto TO auth_svc, control_svc, carga_svc, notificacion_svc;

CREATE SCHEMA auth         AUTHORIZATION auth_svc;
CREATE SCHEMA control      AUTHORIZATION control_svc;
CREATE SCHEMA carga        AUTHORIZATION carga_svc;
CREATE SCHEMA notificacion AUTHORIZATION notificacion_svc;
EOSQL
