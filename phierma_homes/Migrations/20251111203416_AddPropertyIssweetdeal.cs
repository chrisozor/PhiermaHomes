using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace phierma_homes.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyIssweetdeal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSweetDeal",
                table: "Property",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSweetDeal",
                table: "Property");
        }
    }
}
