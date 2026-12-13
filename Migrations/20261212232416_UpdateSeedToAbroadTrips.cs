using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripPlanner.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedToAbroadTrips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2027, 3, 15, 6, 30, 0, 0, DateTimeKind.Unspecified), "Four days in London: Tower Bridge, museums and markets", "London, UK", "London City Break", 2400m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Date", "Description", "Destination", "MaxPeople", "Name", "Price" },
                values: new object[] { new DateTime(2027, 4, 20, 9, 15, 0, 0, DateTimeKind.Unspecified), "Ancient Rome, the Colosseum and Italian food", "Rome, Italy", 25, "Rome Classic Tour", 2100m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Date", "Description", "Destination", "MaxPeople", "Name", "Price" },
                values: new object[] { new DateTime(2027, 5, 10, 7, 0, 0, 0, DateTimeKind.Unspecified), "A week of mountain trails, lakes and cable cars", "Zurich, Switzerland", 20, "Swiss Alps Hiking", 4800m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2027, 6, 1, 22, 45, 0, 0, DateTimeKind.Unspecified), "Milan city tour and a day trip to Lake Como", "Milan, Italy", "Milan and Lake Como", 2900m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2026, 1, 10, 5, 50, 0, 0, DateTimeKind.Unspecified), "A short weekend in Paris", "Paris, France", "Paris Weekend", 1900m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2027, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diving day at the coral reef", "Eilat", "Eilat Diving", 250m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Date", "Description", "Destination", "MaxPeople", "Name", "Price" },
                values: new object[] { new DateTime(2027, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Eilat", 20, "Eilat Mountains Hike", 180m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Date", "Description", "Destination", "MaxPeople", "Name", "Price" },
                values: new object[] { new DateTime(2027, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Golan", 25, "Golan Streams", 320m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2027, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Jerusalem", "Jerusalem Old City", 150m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Date", "Description", "Destination", "Name", "Price" },
                values: new object[] { new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Dead Sea", "Dead Sea Day", 200m });
        }
    }
}
