using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Control.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "control");

            migrationBuilder.CreateTable(
                name: "carga_archivo",
                schema: "control",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    nombre_archivo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    tamano_bytes = table.Column<long>(type: "bigint", nullable: false),
                    usuario = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ruta_archivo = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    fecha_registro = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carga_archivo", x => x.id);
                    table.CheckConstraint("ck_carga_archivo_estado", "estado IN ('Pendiente', 'EnProceso', 'Cargado', 'Finalizado', 'Notificado', 'Rechazada', 'Bloqueada', 'Fallida')");
                });

            migrationBuilder.CreateTable(
                name: "outbox",
                schema: "control",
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
                name: "transicion_permitida",
                schema: "control",
                columns: table => new
                {
                    desde = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    hacia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transicion_permitida", x => new { x.desde, x.hacia });
                });

            migrationBuilder.CreateTable(
                name: "carga_estado_historial",
                schema: "control",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    id_carga = table.Column<long>(type: "bigint", nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    estado_nuevo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    origen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    detalle = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carga_estado_historial", x => x.id);
                    table.ForeignKey(
                        name: "fk_carga_estado_historial_carga_archivo_id_carga",
                        column: x => x.id_carga,
                        principalSchema: "control",
                        principalTable: "carga_archivo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "control",
                table: "transicion_permitida",
                columns: new[] { "desde", "hacia" },
                values: new object[,]
                {
                    { "Cargado", "Fallida" },
                    { "Cargado", "Finalizado" },
                    { "EnProceso", "Bloqueada" },
                    { "EnProceso", "Cargado" },
                    { "EnProceso", "Fallida" },
                    { "EnProceso", "Rechazada" },
                    { "Finalizado", "Notificado" },
                    { "Pendiente", "EnProceso" },
                    { "Pendiente", "Fallida" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_carga_archivo_usuario_fecha_registro",
                schema: "control",
                table: "carga_archivo",
                columns: new[] { "usuario", "fecha_registro" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_carga_estado_historial_id_carga_fecha",
                schema: "control",
                table: "carga_estado_historial",
                columns: new[] { "id_carga", "fecha" });

            migrationBuilder.CreateIndex(
                name: "ix_outbox_creado_en",
                schema: "control",
                table: "outbox",
                column: "creado_en",
                filter: "publicado_en IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "carga_estado_historial",
                schema: "control");

            migrationBuilder.DropTable(
                name: "outbox",
                schema: "control");

            migrationBuilder.DropTable(
                name: "transicion_permitida",
                schema: "control");

            migrationBuilder.DropTable(
                name: "carga_archivo",
                schema: "control");
        }
    }
}
