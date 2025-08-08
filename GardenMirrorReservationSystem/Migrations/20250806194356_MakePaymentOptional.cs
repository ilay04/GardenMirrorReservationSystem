using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GardenMirrorReservationSystem.Migrations
{
    /// <inheritdoc />
    public partial class MakePaymentOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PaymentProofPath",
                table: "Reservations",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "PaymentProofPath",
                keyValue: null,
                column: "PaymentProofPath",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentProofPath",
                table: "Reservations",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
