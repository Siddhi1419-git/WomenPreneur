using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WomenPreneur.Migrations
{
    /// <inheritdoc />
    public partial class CleanupNullValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update NULL values in Products table
            migrationBuilder.Sql("UPDATE Products SET Name = 'Unknown Product' WHERE Name IS NULL");
            migrationBuilder.Sql("UPDATE Products SET Description = 'No description available' WHERE Description IS NULL");
            migrationBuilder.Sql("UPDATE Products SET ContactInfo = 'Contact information not provided' WHERE ContactInfo IS NULL");
            
            // Update NULL values in Users table
            migrationBuilder.Sql("UPDATE Users SET Name = 'Unknown User' WHERE Name IS NULL");
            migrationBuilder.Sql("UPDATE Users SET Email = 'unknown@example.com' WHERE Email IS NULL");
            migrationBuilder.Sql("UPDATE Users SET PasswordHash = '' WHERE PasswordHash IS NULL");
            migrationBuilder.Sql("UPDATE Users SET Role = 'Buyer' WHERE Role IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
