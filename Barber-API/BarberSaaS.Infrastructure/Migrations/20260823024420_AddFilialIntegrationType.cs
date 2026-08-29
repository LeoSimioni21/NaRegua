using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberSaaS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFilialIntegrationType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExternalBookingUrl",
                table: "Filiais",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IntegrationType",
                table: "Filiais",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Interna");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalBookingUrl",
                table: "Filiais");

            migrationBuilder.DropColumn(
                name: "IntegrationType",
                table: "Filiais");
        }
    }
}
