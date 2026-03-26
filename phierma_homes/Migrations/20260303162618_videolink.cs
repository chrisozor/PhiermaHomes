using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace phierma_homes.Migrations
{
    /// <inheritdoc />
    public partial class videolink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "videolink",
                table: "Property",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "videolink",
                table: "Property");
        }
    }
}
