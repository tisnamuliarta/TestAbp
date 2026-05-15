using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAbp.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppEmployees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppEmployees", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_ConcurrencyStamp",
                table: "AppEmployees",
                column: "ConcurrencyStamp");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_CreationTime",
                table: "AppEmployees",
                column: "CreationTime");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_CreatorId",
                table: "AppEmployees",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_DeleterId",
                table: "AppEmployees",
                column: "DeleterId");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_IsDeleted",
                table: "AppEmployees",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_LastModificationTime",
                table: "AppEmployees",
                column: "LastModificationTime");

            migrationBuilder.CreateIndex(
                name: "IX_AppEmployees_LastModifierId",
                table: "AppEmployees",
                column: "LastModifierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppEmployees");
        }
    }
}
