using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class LootCrateEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Move_Pucks_UsedPuckId",
                table: "Move");

            migrationBuilder.DropTable(
                name: "Pucks");

            migrationBuilder.CreateTable(
                name: "LootCrate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Price = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LootCrate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OwnedPucks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerId = table.Column<int>(type: "integer", nullable: false),
                    PuckDefinitionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnedPucks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnedPucks_PuckDefinitions_PuckDefinitionId",
                        column: x => x.PuckDefinitionId,
                        principalTable: "PuckDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OwnedPucks_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LootCratePucks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OddsTickets = table.Column<int>(type: "integer", nullable: false),
                    LootCrateId = table.Column<int>(type: "integer", nullable: false),
                    PuckDefinitionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LootCratePucks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LootCratePucks_LootCrate_LootCrateId",
                        column: x => x.LootCrateId,
                        principalTable: "LootCrate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LootCratePucks_PuckDefinitions_PuckDefinitionId",
                        column: x => x.PuckDefinitionId,
                        principalTable: "PuckDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LootCratePucks_LootCrateId",
                table: "LootCratePucks",
                column: "LootCrateId");

            migrationBuilder.CreateIndex(
                name: "IX_LootCratePucks_PuckDefinitionId",
                table: "LootCratePucks",
                column: "PuckDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnedPucks_OwnerId",
                table: "OwnedPucks",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnedPucks_PuckDefinitionId",
                table: "OwnedPucks",
                column: "PuckDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Move_OwnedPucks_UsedPuckId",
                table: "Move",
                column: "UsedPuckId",
                principalTable: "OwnedPucks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Move_OwnedPucks_UsedPuckId",
                table: "Move");

            migrationBuilder.DropTable(
                name: "LootCratePucks");

            migrationBuilder.DropTable(
                name: "OwnedPucks");

            migrationBuilder.DropTable(
                name: "LootCrate");

            migrationBuilder.CreateTable(
                name: "Pucks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerId = table.Column<int>(type: "integer", nullable: false),
                    PuckDefinitionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pucks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pucks_PuckDefinitions_PuckDefinitionId",
                        column: x => x.PuckDefinitionId,
                        principalTable: "PuckDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pucks_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_OwnerId",
                table: "Pucks",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_PuckDefinitionId",
                table: "Pucks",
                column: "PuckDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Move_Pucks_UsedPuckId",
                table: "Move",
                column: "UsedPuckId",
                principalTable: "Pucks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
