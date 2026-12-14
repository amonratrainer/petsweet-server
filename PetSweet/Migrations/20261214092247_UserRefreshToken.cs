using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetSweet.Migrations;

/// <inheritdoc />
public partial class _20261214092247_UserRefreshToken : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "RefreshToken",
            table: "Users",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "RefreshToken",
            table: "Users");
    }
}
