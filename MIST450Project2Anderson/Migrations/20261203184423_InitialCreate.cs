using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MIST450Project2Anderson.Migrations
{
   
    public partial class InitialCreate : Migration
    {
       
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SkiTrips",
                columns: table => new
                {
                    SkiTripId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TripName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TripDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Guests = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkiTrips", x => x.SkiTripId);
                });

            migrationBuilder.InsertData(
                table: "SkiTrips",
                columns: new[] { "SkiTripId", "City", "Guests", "ResortName", "TripDate", "TripName" },
                values: new object[,]
                {
                    { 1, "Snowshoe", 4, "Snowshoe Mountain", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "WVU Weekend Trip" },
                    { 2, "Seven Springs", 2, "Seven Springs", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pittsburgh Day Trip" },
                    { 3, "Vail", 3, "Vail", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Colorado Powder Week" },
                    { 4, "Park City", 2, "Park City Mountain", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Utah Trip" },
                    { 5, "Killington", 5, "Killington", new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vermont Holiday Trip" }
                });
        }

       
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SkiTrips");
        }
    }
}
