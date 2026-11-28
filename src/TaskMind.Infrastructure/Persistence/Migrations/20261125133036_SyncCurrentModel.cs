using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskMind.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncCurrentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // InitialCreate already seeds these names with legacy IDs.
            // Preserve those IDs and any task references; insert only missing categories.
            migrationBuilder.Sql("""
                INSERT INTO categories (id, name, color) VALUES
                    ('10000000-0000-0000-0000-000000000001', 'Design', 'Blue'),
                    ('10000000-0000-0000-0000-000000000002', 'Development', 'Green'),
                    ('10000000-0000-0000-0000-000000000003', 'Analytics', 'Purple'),
                    ('10000000-0000-0000-0000-000000000004', 'Mobile', 'Orange'),
                    ('10000000-0000-0000-0000-000000000005', 'Backend', 'Indigo'),
                    ('10000000-0000-0000-0000-000000000006', 'Thesis', 'Red'),
                    ('10000000-0000-0000-0000-000000000007', 'Classes', 'Yellow'),
                    ('10000000-0000-0000-0000-000000000008', 'Sport', 'Teal')
                ON CONFLICT (name) DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"));
        }
    }
}
