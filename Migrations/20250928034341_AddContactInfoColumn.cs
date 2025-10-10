using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WomenPreneur.Migrations
{
    /// <inheritdoc />
    public partial class AddContactInfoColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactInfo",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactInfo",
                table: "Products");
        }
    }
}
