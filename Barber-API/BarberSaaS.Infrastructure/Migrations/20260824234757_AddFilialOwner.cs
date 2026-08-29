using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberSaaS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFilialOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Filiais",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Backfill: até aqui o único vínculo Admin↔Filial era User.FilialId — cada
            // Filial existente passa a pertencer ao Admin que hoje aponta pra ela.
            migrationBuilder.Sql(@"
                UPDATE f
                SET f.OwnerId = u.Id
                FROM Filiais f
                INNER JOIN Users u ON u.FilialId = f.Id AND u.Role = 'Admin'
            ");

            // Ajuste pontual pra um dado órfão desta base específica (uma Filial cujo Admin
            // foi apagado antes desta migration existir, sem deixar nenhum vínculo pra
            // recuperar automaticamente) — decidido com o usuário no momento da migration.
            migrationBuilder.Sql("UPDATE Filiais SET OwnerId = 23 WHERE Id = 4 AND OwnerId = 0;");

            migrationBuilder.CreateIndex(
                name: "IX_Filiais_OwnerId",
                table: "Filiais",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Filiais_Users_OwnerId",
                table: "Filiais",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Filiais_Users_OwnerId",
                table: "Filiais");

            migrationBuilder.DropIndex(
                name: "IX_Filiais_OwnerId",
                table: "Filiais");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Filiais");
        }
    }
}
