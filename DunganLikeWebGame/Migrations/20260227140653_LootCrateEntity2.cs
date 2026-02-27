using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class LootCrateEntity2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LootCratePucks_LootCrate_LootCrateId",
                table: "LootCratePucks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LootCrate",
                table: "LootCrate");

            migrationBuilder.RenameTable(
                name: "LootCrate",
                newName: "LootCrates");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LootCrates",
                table: "LootCrates",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LootCratePucks_LootCrates_LootCrateId",
                table: "LootCratePucks",
                column: "LootCrateId",
                principalTable: "LootCrates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LootCratePucks_LootCrates_LootCrateId",
                table: "LootCratePucks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LootCrates",
                table: "LootCrates");

            migrationBuilder.RenameTable(
                name: "LootCrates",
                newName: "LootCrate");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LootCrate",
                table: "LootCrate",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LootCratePucks_LootCrate_LootCrateId",
                table: "LootCratePucks",
                column: "LootCrateId",
                principalTable: "LootCrate",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
