using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestConsole1.database.Migrations
{
    /// <inheritdoc />
    public partial class WeightAddedToPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "Persons",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Weight",
                table: "Persons");
        }
    }
}
