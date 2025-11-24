using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGameCharacterAPI.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "DateCreated", "Description", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), "A nimble rogue with a mysterious past and unmatched lockpicking skills.", "Aria Stormwind" },
                    { 2, new DateTime(2024, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), "A stoic paladin sworn to protect the realm, wielding a flaming greatsword.", "Thorne Ironhart" },
                    { 3, new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), "An elven archmage specializing in illusion and time-bending spells.", "Zyla Moonshadow" },
                    { 4, new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc), "A hulking orc berserker with a heart of gold and a love for poetry.", "Grok the Unbroken" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Characters");
        }
    }
}
