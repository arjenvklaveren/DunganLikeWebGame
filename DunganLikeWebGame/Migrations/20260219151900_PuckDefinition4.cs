using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class PuckDefinition4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_PuckDefinition_PuckDefinitionId",
                table: "Pucks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PuckDefinition",
                table: "PuckDefinition");

            migrationBuilder.RenameTable(
                name: "PuckDefinition",
                newName: "PuckDefinitions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PuckDefinitions",
                table: "PuckDefinitions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_PuckDefinitions_PuckDefinitionId",
                table: "Pucks",
                column: "PuckDefinitionId",
                principalTable: "PuckDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_PuckDefinitions_PuckDefinitionId",
                table: "Pucks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PuckDefinitions",
                table: "PuckDefinitions");

            migrationBuilder.RenameTable(
                name: "PuckDefinitions",
                newName: "PuckDefinition");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PuckDefinition",
                table: "PuckDefinition",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_PuckDefinition_PuckDefinitionId",
                table: "Pucks",
                column: "PuckDefinitionId",
                principalTable: "PuckDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
