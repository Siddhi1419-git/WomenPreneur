using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WomenPreneur.Migrations
{
    /// <inheritdoc />
    public partial class AddProfessionalTitleToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfessionalTitle",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfessionalTitle",
                table: "Users");
        }
    }
}
