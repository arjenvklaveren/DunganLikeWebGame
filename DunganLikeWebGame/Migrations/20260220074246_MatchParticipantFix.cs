using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class MatchParticipantFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantOneUserId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantTwoUserId",
                table: "Matches");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantOneUserId",
                table: "Matches",
                column: "ParticipantOneUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantTwoUserId",
                table: "Matches",
                column: "ParticipantTwoUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantOneUserId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_ParticipantTwoUserId",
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
        }
    }
}
