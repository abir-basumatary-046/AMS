using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeAssetAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    AssetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetTag = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PurchaseCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.AssetId);
                    table.CheckConstraint("CK_Assets_PurchaseCost_NonNegative", "[PurchaseCost] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                });

            migrationBuilder.CreateTable(
                name: "AssetAssignments",
                columns: table => new
                {
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAssignments", x => x.AssignmentId);
                    table.ForeignKey(
                        name: "FK_AssetAssignments_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "AssetId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "AssetId", "AssetName", "AssetTag", "AssetType", "Condition", "PurchaseCost", "PurchaseDate", "Status" },
                values: new object[,]
                {
                    { 1, "Dell XPS 13", "AT-1001", "Laptop", "Good", 1200m, new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available" },
                    { 2, "HP Monitor 24", "AT-1002", "Monitor", "Good", 200m, new DateTime(2022, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available" },
                    { 3, "iPhone 13", "AT-1003", "Mobile", "Good", 800m, new DateTime(2022, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available" },
                    { 4, "iPad Air", "AT-1004", "Tablet", "Fair", 600m, new DateTime(2021, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "UnderRepair" },
                    { 5, "Lenovo ThinkPad", "AT-1005", "Laptop", "Good", 900m, new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Assigned" },
                    { 6, "Samsung Galaxy S21", "AT-1006", "Mobile", "Good", 700m, new DateTime(2021, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available" },
                    { 7, "Dell UltraSharp", "AT-1007", "Monitor", "Damaged", 300m, new DateTime(2019, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retired" },
                    { 8, "Generic Keyboard", "AT-1008", "Other", "New", 25m, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Department", "Email", "EmployeeCode", "IsActive", "JoiningDate", "Name" },
                values: new object[,]
                {
                    { 1, "IT", "alice@example.com", "E001", true, new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alice Nguyen" },
                    { 2, "HR", "bob@example.com", "E002", true, new DateTime(2019, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bob Singh" },
                    { 3, "Finance", "carol@example.com", "E003", true, new DateTime(2021, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carol Lee" },
                    { 4, "Operations", "david@example.com", "E004", true, new DateTime(2018, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "David Park" },
                    { 5, "IT", "eva@example.com", "E005", true, new DateTime(2022, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eva Gomez" }
                });

            migrationBuilder.InsertData(
                table: "AssetAssignments",
                columns: new[] { "AssignmentId", "AssetId", "AssignedDate", "EmployeeId", "Notes", "ReturnedDate" },
                values: new object[] { 1, 5, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Issued for project work", null });

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssignments_AssetId",
                table: "AssetAssignments",
                column: "AssetId",
                unique: true,
                filter: "[ReturnedDate] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssignments_AssignedDate",
                table: "AssetAssignments",
                column: "AssignedDate");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssignments_EmployeeId",
                table: "AssetAssignments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetTag",
                table: "Assets",
                column: "AssetTag",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetType",
                table: "Assets",
                column: "AssetType");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_Status",
                table: "Assets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeCode",
                table: "Employees",
                column: "EmployeeCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetAssignments");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }
    }
}
