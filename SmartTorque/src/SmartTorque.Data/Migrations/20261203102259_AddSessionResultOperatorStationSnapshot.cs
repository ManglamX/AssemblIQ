using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartTorque.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSessionResultOperatorStationSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecordedByWorkerId",
                table: "SessionResults",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecordedLineAndStation",
                table: "SessionResults",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecordedOperator",
                table: "SessionResults",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecordedByWorkerId",
                table: "SessionResults");

            migrationBuilder.DropColumn(
                name: "RecordedLineAndStation",
                table: "SessionResults");

            migrationBuilder.DropColumn(
                name: "RecordedOperator",
                table: "SessionResults");
        }
    }
}
