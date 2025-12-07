using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupMemberDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedAt",
                table: "GroupMembers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "GroupMembers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 24, 2, 858, DateTimeKind.Utc).AddTicks(8430), "$2a$11$V2BAtx99A5EN31ELY2IKuu/YQevfUQXn7wpge71sZIrerT/CSVek." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 24, 3, 17, DateTimeKind.Utc).AddTicks(1153), "$2a$11$nhxvWMuq/ksITOwnYchMIe3I3miFEifbDRwi27HYHF7zAK0BN/ki6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 24, 3, 172, DateTimeKind.Utc).AddTicks(6276), "$2a$11$aLF91EGttPvcI8xoHyJtOuMdL0O4aMz17zjga8JPaKagRrZgcjuhG" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinedAt",
                table: "GroupMembers");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "GroupMembers");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 12, 48, 26, 562, DateTimeKind.Utc).AddTicks(6347), "$2a$11$F9SorbCYq3bXYY1F3Iy/3uUWVod.jIIWHcocJlG4conZg78gm.2U6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 12, 48, 26, 728, DateTimeKind.Utc).AddTicks(7603), "$2a$11$yuhud17sUtFDZv3eRlX/cuApagaEMJZvm1PCo4kW.H3hrs3/iWLa6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 12, 48, 26, 885, DateTimeKind.Utc).AddTicks(2595), "$2a$11$lngwv7g9MEcDZrIRhyr6y.z/3KoVsb1KukqAQ.U63ikgbOogkMb1m" });
        }
    }
}
