using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class PuckDefinition3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_PuckDefinition_DefinitionId",
                table: "Pucks");

            migrationBuilder.DropIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks");

            migrationBuilder.RenameColumn(
                name: "DefinitionId",
                table: "Pucks",
                newName: "PuckDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_PuckDefinitionId",
                table: "Pucks",
                column: "PuckDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_PuckDefinition_PuckDefinitionId",
                table: "Pucks",
                column: "PuckDefinitionId",
                principalTable: "PuckDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_PuckDefinition_PuckDefinitionId",
                table: "Pucks");

            migrationBuilder.DropIndex(
                name: "IX_Pucks_PuckDefinitionId",
                table: "Pucks");

            migrationBuilder.RenameColumn(
                name: "PuckDefinitionId",
                table: "Pucks",
                newName: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks",
                column: "DefinitionId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_PuckDefinition_DefinitionId",
                table: "Pucks",
                column: "DefinitionId",
                principalTable: "PuckDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
