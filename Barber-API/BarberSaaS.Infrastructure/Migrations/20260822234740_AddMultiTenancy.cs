using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberSaaS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiTenancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FilialId",
                table: "ServiceOffers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Filiais",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Filiais",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceOffers_FilialId",
                table: "ServiceOffers",
                column: "FilialId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceOffers_Filiais_FilialId",
                table: "ServiceOffers",
                column: "FilialId",
                principalTable: "Filiais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceOffers_Filiais_FilialId",
                table: "ServiceOffers");

            migrationBuilder.DropIndex(
                name: "IX_ServiceOffers_FilialId",
                table: "ServiceOffers");

            migrationBuilder.DropColumn(
                name: "FilialId",
                table: "ServiceOffers");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Filiais");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Filiais");
        }
    }
}
