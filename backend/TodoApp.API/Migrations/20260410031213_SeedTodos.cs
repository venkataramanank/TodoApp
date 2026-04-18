using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApp.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedTodos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Todos",
                columns: new[] { "TodoId", "CreatedAt", "Description", "DueDate", "IsComplete", "Priority", "Title", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000011"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Complete the backend and frontend implementation with list, create, update, and delete flows.", new DateTime(2026, 4, 30, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Finish the Todo app", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000012"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Verify that filtering, pagination, and mutation feedback work smoothly in the UI.", new DateTime(2026, 5, 5, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Review UX interactions", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000013"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Document each major change and keep the project history easy to inspect.", new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), true, 0, "Write descriptive commit messages", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000001") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Todos",
                keyColumn: "TodoId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Todos",
                keyColumn: "TodoId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Todos",
                keyColumn: "TodoId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000013"));
        }
    }
}
