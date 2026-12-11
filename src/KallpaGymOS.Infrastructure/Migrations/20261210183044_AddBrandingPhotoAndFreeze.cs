using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KallpaGymOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBrandingPhotoAndFreeze : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Socios",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DiasCongeladosAcumulados",
                table: "Membresias",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaCongelacion",
                table: "Membresias",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConfiguracionesGimnasio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreGimnasio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ruc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MaxDiasCongelamiento = table.Column<int>(type: "int", nullable: false),
                    PlantillaWhatsApp = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MensajePieRecibo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesGimnasio", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionesGimnasio");

            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Socios");

            migrationBuilder.DropColumn(
                name: "DiasCongeladosAcumulados",
                table: "Membresias");

            migrationBuilder.DropColumn(
                name: "FechaCongelacion",
                table: "Membresias");
        }
    }
}
