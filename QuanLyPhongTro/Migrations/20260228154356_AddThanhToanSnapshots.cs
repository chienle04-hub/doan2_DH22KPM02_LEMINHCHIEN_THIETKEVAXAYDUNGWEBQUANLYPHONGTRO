using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyPhongTro.Migrations
{
    /// <inheritdoc />
    public partial class AddThanhToanSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DonGiaDienSnapshot",
                table: "ThanhToans",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DonGiaNuocSnapshot",
                table: "ThanhToans",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GiaPhongSnapshot",
                table: "ThanhToans",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TienDichVuKhacSnapshot",
                table: "ThanhToans",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonGiaDienSnapshot",
                table: "ThanhToans");

            migrationBuilder.DropColumn(
                name: "DonGiaNuocSnapshot",
                table: "ThanhToans");

            migrationBuilder.DropColumn(
                name: "GiaPhongSnapshot",
                table: "ThanhToans");

            migrationBuilder.DropColumn(
                name: "TienDichVuKhacSnapshot",
                table: "ThanhToans");
        }
    }
}
