using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialSystemApp.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddPhoneToOrganizationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Organizations");
        }
    }
}
