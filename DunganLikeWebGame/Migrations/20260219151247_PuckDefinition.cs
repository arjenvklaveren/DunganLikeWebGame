using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class PuckDefinition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PowerLevel",
                table: "Pucks");

            migrationBuilder.RenameColumn(
                name: "PuckType",
                table: "Pucks",
                newName: "DefinitionId");

            migrationBuilder.CreateTable(
                name: "PuckDefinition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    PuckType = table.Column<int>(type: "integer", nullable: false),
                    PowerLevel = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PuckDefinition", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks",
                column: "DefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_PuckDefinition_DefinitionId",
                table: "Pucks",
                column: "DefinitionId",
                principalTable: "PuckDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_PuckDefinition_DefinitionId",
                table: "Pucks");

            migrationBuilder.DropTable(
                name: "PuckDefinition");

            migrationBuilder.DropIndex(
                name: "IX_Pucks_DefinitionId",
                table: "Pucks");

            migrationBuilder.RenameColumn(
                name: "DefinitionId",
                table: "Pucks",
                newName: "PuckType");

            migrationBuilder.AddColumn<int>(
                name: "PowerLevel",
                table: "Pucks",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
