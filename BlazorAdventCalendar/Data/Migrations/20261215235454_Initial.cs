using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorAdventCalendar.Data.Migrations;

/// <inheritdoc />
public partial class _20261215235454_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Entries",
            columns: table => new
            {
                Day = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Url = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Entries", x => x.Day);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Entries");
    }
}
