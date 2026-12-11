using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KallpaGymOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClientSubscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaFinLicencia",
                table: "ConfiguracionesGimnasio",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaInicioLicencia",
                table: "ConfiguracionesGimnasio",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "TipoSuscripcion",
                table: "ConfiguracionesGimnasio",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaFinLicencia",
                table: "ConfiguracionesGimnasio");

            migrationBuilder.DropColumn(
                name: "FechaInicioLicencia",
                table: "ConfiguracionesGimnasio");

            migrationBuilder.DropColumn(
                name: "TipoSuscripcion",
                table: "ConfiguracionesGimnasio");
        }
    }
}
