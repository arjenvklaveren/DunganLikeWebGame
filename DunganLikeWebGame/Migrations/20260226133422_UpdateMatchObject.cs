using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMatchObject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParticipantOneScore",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "ParticipantTwoScore",
                table: "Matches");

            migrationBuilder.AddColumn<bool>(
                name: "Concluded",
                table: "Matches",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Concluded",
                table: "Matches");

            migrationBuilder.AddColumn<int>(
                name: "ParticipantOneScore",
                table: "Matches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ParticipantTwoScore",
                table: "Matches",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
