using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DunganLikeWebGame.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedMatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParticipantOneScore = table.Column<int>(type: "integer", nullable: false),
                    ParticipantTwoScore = table.Column<int>(type: "integer", nullable: false),
                    MatchType = table.Column<int>(type: "integer", nullable: false),
                    ParticipantOneUserId = table.Column<int>(type: "integer", nullable: false),
                    ParticipantTwoUserId = table.Column<int>(type: "integer", nullable: true),
                    ParticipantUserOneId = table.Column<int>(type: "integer", nullable: true),
                    ParticipantUserTwoId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_Users_ParticipantUserOneId",
                        column: x => x.ParticipantUserOneId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Matches_Users_ParticipantUserTwoId",
                        column: x => x.ParticipantUserTwoId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Move",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MatchId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    UsedPuckId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Move", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Move_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Move_Pucks_UsedPuckId",
                        column: x => x.UsedPuckId,
                        principalTable: "Pucks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Move_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantUserOneId",
                table: "Matches",
                column: "ParticipantUserOneId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ParticipantUserTwoId",
                table: "Matches",
                column: "ParticipantUserTwoId");

            migrationBuilder.CreateIndex(
                name: "IX_Move_MatchId",
                table: "Move",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Move_UsedPuckId",
                table: "Move",
                column: "UsedPuckId");

            migrationBuilder.CreateIndex(
                name: "IX_Move_UserId",
                table: "Move",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Move");

            migrationBuilder.DropTable(
                name: "Matches");
        }
    }
}
