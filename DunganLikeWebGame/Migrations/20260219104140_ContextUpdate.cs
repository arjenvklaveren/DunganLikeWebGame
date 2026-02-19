using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class ContextUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Users_ParticipantUserOneId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Users_ParticipantUserTwoId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantUserOneId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantUserTwoId",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "ParticipantUserOneId",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "ParticipantUserTwoId",
                table: "Matches");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantOneUserId",
                table: "Matches",
                column: "ParticipantOneUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantTwoUserId",
                table: "Matches",
                column: "ParticipantTwoUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Users_ParticipantOneUserId",
                table: "Matches",
                column: "ParticipantOneUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Users_ParticipantTwoUserId",
                table: "Matches",
                column: "ParticipantTwoUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Users_ParticipantOneUserId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Users_ParticipantTwoUserId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantOneUserId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantTwoUserId",
                table: "Matches");

            migrationBuilder.AddColumn<int>(
                name: "ParticipantUserOneId",
                table: "Matches",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParticipantUserTwoId",
                table: "Matches",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantUserOneId",
                table: "Matches",
                column: "ParticipantUserOneId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantUserTwoId",
                table: "Matches",
                column: "ParticipantUserTwoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Users_ParticipantUserOneId",
                table: "Matches",
                column: "ParticipantUserOneId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Users_ParticipantUserTwoId",
                table: "Matches",
                column: "ParticipantUserTwoId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
