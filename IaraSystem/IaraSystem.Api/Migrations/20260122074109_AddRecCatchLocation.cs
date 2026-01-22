using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IaraSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRecCatchLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "RecCatches",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "RecCatches");
        }
    }
}
