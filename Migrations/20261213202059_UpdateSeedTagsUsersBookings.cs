using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlanner.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedTagsUsersBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 2, 3 },
                    { 3, 1 }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 4, "City Break" },
                    { 5, "Nature" },
                    { 6, "Food and Culture" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "000000018",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxANp4+93PXfT/SQWNeE8DIHH1UAOSD4CXxkHscqzrtGyQ==");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { "111111118", "sara_cohen", "AQAAAAIAAYagAAAAEBESExQVFhcYGRobHB0eHyC9LKqreygSsJIJTtQRqJr1m6wC/UhI0Q1efXvmv52UbQ==", "User" },
                    { "222222226", "dana_levi", "AQAAAAIAAYagAAAAECEiIyQlJicoKSorLC0uLzCM75fGIQw0X2G+PCsImtG/wHO5+u6z1gitNrOC5JI67w==", "User" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CreatedAt", "People", "TripId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "111111118" },
                    { 2, new DateTime(2026, 11, 25, 18, 30, 0, 0, DateTimeKind.Unspecified), 3, 2, "111111118" },
                    { 3, new DateTime(2025, 12, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, "111111118" }
                });

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 4, 1 },
                    { 4, 2 },
                    { 4, 5 },
                    { 5, 3 },
                    { 5, 4 },
                    { 6, 2 },
                    { 6, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 6, 4 });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "222222226");

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "111111118");

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 1, 3 },
                    { 2, 2 },
                    { 3, 4 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "000000018",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJBw4OMB9pCQudH/WnKl/pAxm3E31Mq3HNGtlbmPzihppIi76Q2aHYmbUN5vib7AEw==");
        }
    }
}
