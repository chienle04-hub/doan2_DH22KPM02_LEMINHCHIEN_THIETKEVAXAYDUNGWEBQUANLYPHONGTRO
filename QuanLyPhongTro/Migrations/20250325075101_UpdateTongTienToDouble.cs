using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyPhongTro.Migrations
{
    public partial class UpdateTongTienToDouble : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "TongTien",
                table: "ThanhToan",
                type: "float", // kiểu của double trong SQL Server
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "TongTien",
                table: "ThanhToan",
                type: "real", // kiểu của float trong SQL Server
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
