using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace phierma_homes.Migrations
{
    /// <inheritdoc />
    public partial class addpasswordhash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "UserProfile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "UserProfile",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "UserProfile");
        }
    }
}
