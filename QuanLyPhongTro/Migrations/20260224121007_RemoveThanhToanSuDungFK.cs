using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyPhongTro.Migrations
{
    /// <inheritdoc />
    public partial class RemoveThanhToanSuDungFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThanhToans_SuDungs_IdUser_IdDichVu",
                table: "ThanhToans");

            migrationBuilder.DropIndex(
                name: "IX_ThanhToans_IdDichVu",
                table: "ThanhToans");

            migrationBuilder.DropIndex(
                name: "IX_ThanhToans_IdUser_IdDichVu",
                table: "ThanhToans");

            migrationBuilder.DropColumn(
                name: "IdDichVu",
                table: "ThanhToans");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_IdUser",
                table: "ThanhToans",
                column: "IdUser");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ThanhToans_IdUser",
                table: "ThanhToans");

            migrationBuilder.AddColumn<string>(
                name: "IdDichVu",
                table: "ThanhToans",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_IdDichVu",
                table: "ThanhToans",
                column: "IdDichVu");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_IdUser_IdDichVu",
                table: "ThanhToans",
                columns: new[] { "IdUser", "IdDichVu" });

            migrationBuilder.AddForeignKey(
                name: "FK_ThanhToans_DichVus_IdDichVu",
                table: "ThanhToans",
                column: "IdDichVu",
                principalTable: "DichVus",
                principalColumn: "IdDichVu",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThanhToans_SuDungs_IdUser_IdDichVu",
                table: "ThanhToans",
                columns: new[] { "IdUser", "IdDichVu" },
                principalTable: "SuDungs",
                principalColumns: new[] { "IdUser", "IdDichVu" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
