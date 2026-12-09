using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlanner.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Family" },
                    { 2, "Hard" },
                    { 3, "Accessible" }
                });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "Date", "Description", "Destination", "ImageUrl", "MaxPeople", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2027, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diving day at the coral reef", "Eilat", null, 30, "Eilat Diving", 250m },
                    { 2, new DateTime(2027, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Eilat", null, 20, "Eilat Mountains Hike", 180m },
                    { 3, new DateTime(2027, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Golan", null, 25, "Golan Streams", 320m },
                    { 4, new DateTime(2027, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Jerusalem", null, 40, "Jerusalem Old City", 150m },
                    { 5, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Dead Sea", null, 15, "Dead Sea Day", 200m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "PasswordHash", "Role" },
                values: new object[] { "000000018", "admin", "AQAAAAIAAYagAAAAEJBw4OMB9pCQudH/WnKl/pAxm3E31Mq3HNGtlbmPzihppIi76Q2aHYmbUN5vib7AEw==", "Admin" });

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 3 },
                    { 2, 2 },
                    { 3, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "000000018");

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
