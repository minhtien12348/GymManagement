using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDAL.Migrations
{
    public partial class AddRoleToAdminAccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "AdminAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AdminAccounts",
                keyColumn: "AdminAccountId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Role" },
                values: new object[] { "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Admin" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "AdminAccounts");

            migrationBuilder.UpdateData(
                table: "AdminAccounts",
                keyColumn: "AdminAccountId",
                keyValue: 1,
                column: "PasswordHash",
                value: "8D969EFF6ECAD3C29A3A629280E6836F0C3F5D5A86AFF3CA12020C923ADC6C92");
        }
    }
}
