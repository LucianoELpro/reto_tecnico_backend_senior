using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CargaMasiva.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "carga");

            migrationBuilder.CreateTable(
                name: "carga_periodo",
                schema: "carga",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    periodo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    estado = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    creado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carga_periodo", x => x.id);
                    table.CheckConstraint("ck_carga_periodo_estado", "estado IN ('Activa', 'Confirmada', 'Liberada')");
                });

            migrationBuilder.CreateTable(
                name: "inbox",
                schema: "carga",
                columns: table => new
                {
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    procesado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox", x => x.message_id);
                });

            migrationBuilder.CreateTable(
                name: "outbox",
                schema: "carga",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    routing_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    correlation_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    creado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    publicado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "producto",
                schema: "carga",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    codigo_producto = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    precio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    periodo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    creado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_producto", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "registro_fallido",
                schema: "carga",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    numero_fila = table.Column<int>(type: "integer", nullable: false),
                    motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    datos = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_registro_fallido", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "resumen_carga",
                schema: "carga",
                columns: table => new
                {
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    leidas = table.Column<int>(type: "integer", nullable: false),
                    validas = table.Column<int>(type: "integer", nullable: false),
                    invalidas = table.Column<int>(type: "integer", nullable: false),
                    vacias = table.Column<int>(type: "integer", nullable: false),
                    insertadas = table.Column<int>(type: "integer", nullable: true),
                    existentes = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resumen_carga", x => x.id_carga);
                });

            migrationBuilder.CreateTable(
                name: "staging_fila",
                schema: "carga",
                columns: table => new
                {
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    numero_fila = table.Column<int>(type: "integer", nullable: false),
                    periodo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    codigo_producto = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre_producto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    precio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_staging_fila", x => new { x.id_carga, x.numero_fila });
                });

            migrationBuilder.CreateIndex(
                name: "ix_carga_periodo_id_carga",
                schema: "carga",
                table: "carga_periodo",
                column: "id_carga");

            migrationBuilder.CreateIndex(
                name: "ux_carga_periodo_periodo_vivo",
                schema: "carga",
                table: "carga_periodo",
                column: "periodo",
                unique: true,
                filter: "estado IN ('Activa', 'Confirmada')");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_creado_en",
                schema: "carga",
                table: "outbox",
                column: "creado_en",
                filter: "publicado_en IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_producto_codigo_producto",
                schema: "carga",
                table: "producto",
                column: "codigo_producto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_producto_id_carga",
                schema: "carga",
                table: "producto",
                column: "id_carga");

            migrationBuilder.CreateIndex(
                name: "ix_registro_fallido_id_carga_numero_fila",
                schema: "carga",
                table: "registro_fallido",
                columns: new[] { "id_carga", "numero_fila" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "carga_periodo",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "inbox",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "outbox",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "producto",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "registro_fallido",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "resumen_carga",
                schema: "carga");

            migrationBuilder.DropTable(
                name: "staging_fila",
                schema: "carga");
        }
    }
}
