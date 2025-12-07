using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProposalFilePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProposalFilePath",
                table: "Groups",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 35, 59, 985, DateTimeKind.Utc).AddTicks(2661), "$2a$11$48ROyf8/qObQfBD.WkpMn.JJgZk.dVqzk3nvzmB4hONzJ97Ik1jWu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 36, 0, 429, DateTimeKind.Utc).AddTicks(566), "$2a$11$G5Mm6ZrDbkl.eW/Bd0kWdeeG3XNEYGQXa4ilwUluz8gieH0BSLqsS" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 7, 14, 36, 0, 842, DateTimeKind.Utc).AddTicks(444), "$2a$11$kw19Agh3puZ0/2ClW.u.WuV2iStbm/8P6AHZ5xfj3gJBdq8Z5gNfe" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProposalFilePath",
                table: "Groups");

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
    }
}
