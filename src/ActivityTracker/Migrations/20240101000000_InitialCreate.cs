using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ActivityTracker.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Entries",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    EntryDate = table.Column<DateOnly>(nullable: false),
                    Category = table.Column<string>(maxLength: 50, nullable: false),
                    Productivity = table.Column<string>(maxLength: 20, nullable: true),
                    Note = table.Column<string>(maxLength: 2000, nullable: true),
                    ReasonUnwell = table.Column<bool>(nullable: false, defaultValue: false),
                    ReasonHospital = table.Column<bool>(nullable: false, defaultValue: false),
                    ReasonHousehold = table.Column<bool>(nullable: false, defaultValue: false),
                    ReasonGuests = table.Column<bool>(nullable: false, defaultValue: false),
                    ReasonOther = table.Column<bool>(nullable: false, defaultValue: false),
                    ReasonOtherText = table.Column<string>(maxLength: 500, nullable: true),
                    Links = table.Column<string>(maxLength: 4000, nullable: true),
                    ImageUrls = table.Column<string>(maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table => table.PrimaryKey("PK_Entries", x => x.Id));

            migrationBuilder.CreateIndex(name: "IX_Entries_EntryDate", table: "Entries", column: "EntryDate");
            migrationBuilder.CreateIndex(name: "IX_Entries_EntryDate_Category", table: "Entries", columns: new[] { "EntryDate", "Category" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Entries");
        }
    }
}
