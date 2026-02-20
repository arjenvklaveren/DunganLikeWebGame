using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class PuckOwnerRelationship2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pucks_Users_UserId",
                table: "Pucks");

            migrationBuilder.DropIndex(
                name: "IX_Pucks_UserId",
                table: "Pucks");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Pucks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Pucks",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pucks_UserId",
                table: "Pucks",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pucks_Users_UserId",
                table: "Pucks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
