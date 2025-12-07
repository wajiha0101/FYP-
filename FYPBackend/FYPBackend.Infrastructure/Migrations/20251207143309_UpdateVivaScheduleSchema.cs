using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVivaScheduleSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "VivaSchedules");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "VivaSchedules",
                newName: "VivaType");

            migrationBuilder.RenameColumn(
                name: "ScheduleDate",
                table: "VivaSchedules",
                newName: "ScheduledDateTime");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "VivaSchedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 33, 9, 168, DateTimeKind.Utc).AddTicks(695), "$2a$11$T5PdfBQ.PN5DD90/BpFAcOPeniJt5WtWN4WpkRqFnvey2jh3Rfo.i" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 33, 9, 326, DateTimeKind.Utc).AddTicks(1662), "$2a$11$LFi5pUMmnyfusROgh65NbOnnqliZTQyH1Nqu2pDki6kfUzdd5kwmO" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 33, 9, 484, DateTimeKind.Utc).AddTicks(1225), "$2a$11$RdCpwdQD7pUfusXTBsFML.mIeGo8UeQunpqRYyXemgfY3k5NDnSUq" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "VivaSchedules");

            migrationBuilder.RenameColumn(
                name: "VivaType",
                table: "VivaSchedules",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "ScheduledDateTime",
                table: "VivaSchedules",
                newName: "ScheduleDate");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "VivaSchedules",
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
    }
}
