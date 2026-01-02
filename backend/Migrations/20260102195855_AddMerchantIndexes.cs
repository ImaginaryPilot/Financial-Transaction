using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RUG.WebEng.Group30.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchantIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MerchantState",
                table: "Merchants",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "MerchantCity",
                table: "Merchants",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Merchants_MerchantCity",
                table: "Merchants",
                column: "MerchantCity");

            migrationBuilder.CreateIndex(
                name: "IX_Merchants_MerchantState",
                table: "Merchants",
                column: "MerchantState");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Merchants_MerchantCity",
                table: "Merchants");

            migrationBuilder.DropIndex(
                name: "IX_Merchants_MerchantState",
                table: "Merchants");

            migrationBuilder.AlterColumn<string>(
                name: "MerchantState",
                table: "Merchants",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "MerchantCity",
                table: "Merchants",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
