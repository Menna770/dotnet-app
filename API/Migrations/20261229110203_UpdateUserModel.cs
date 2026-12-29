using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations;

/// <inheritdoc />
public partial class _20261229110203_UpdateUserModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Price",
            table: "Users");

        migrationBuilder.AddColumn<string>(
            name: "Title",
            table: "Users",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Title",
            table: "Users");

        migrationBuilder.AddColumn<decimal>(
            name: "Price",
            table: "Users",
            type: "TEXT",
            nullable: false,
            defaultValue: 0m);
    }
}
