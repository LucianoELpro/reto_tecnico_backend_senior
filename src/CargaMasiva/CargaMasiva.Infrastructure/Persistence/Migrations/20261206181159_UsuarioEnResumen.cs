using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargaMasiva.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UsuarioEnResumen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "usuario",
                schema: "carga",
                table: "resumen_carga",
                type: "character varying(254)",
                maxLength: 254,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "usuario",
                schema: "carga",
                table: "resumen_carga");
        }
    }
}
