using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDAL.Migrations
{
    public partial class AddMembershipIdToTrainingSession : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MembershipId",
                table: "TrainingSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_MembershipId",
                table: "TrainingSessions",
                column: "MembershipId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Memberships_MembershipId",
                table: "TrainingSessions",
                column: "MembershipId",
                principalTable: "Memberships",
                principalColumn: "MembershipId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Memberships_MembershipId",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_TrainingSessions_MembershipId",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "MembershipId",
                table: "TrainingSessions");
        }
    }
}
