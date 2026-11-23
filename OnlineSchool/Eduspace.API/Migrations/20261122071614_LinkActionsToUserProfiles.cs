using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduSpace.API.Migrations
{
    /// <inheritdoc />
    public partial class LinkActionsToUserProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserActions_AspNetUsers_UserId",
                table: "UserActions");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "UserActions",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_UserActions_Users_UserId",
                table: "UserActions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserActions_Users_UserId",
                table: "UserActions");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "UserActions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_UserActions_AspNetUsers_UserId",
                table: "UserActions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
