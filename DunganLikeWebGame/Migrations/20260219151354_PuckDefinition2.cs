using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class PuckDefinition2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks");

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks",
                column: "DefinitionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks");

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks",
                column: "DefinitionId");
        }
    }
}
