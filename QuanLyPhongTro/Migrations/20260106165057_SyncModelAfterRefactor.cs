using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyPhongTro.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChiSoDienCu",
                table: "Phongs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChiSoNuocCu",
                table: "Phongs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayUp",
                table: "Anhs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ChiSoDongHos",
                columns: table => new
                {
                    IdChiSo = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    SoPhong = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChiSo = table.Column<int>(type: "int", nullable: false),
                    NgayNhap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiSoDongHos", x => x.IdChiSo);
                    table.ForeignKey(
                        name: "FK_ChiSoDongHos_Phongs_SoPhong",
                        column: x => x.SoPhong,
                        principalTable: "Phongs",
                        principalColumn: "SoPhong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThongBaos",
                columns: table => new
                {
                    IdThongBao = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaDoc = table.Column<bool>(type: "bit", nullable: false),
                    IdUserNhan = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    IdUserTao = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    LoaiThongBao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBaos", x => x.IdThongBao);
                    table.ForeignKey(
                        name: "FK_ThongBaos_Users_IdUserNhan",
                        column: x => x.IdUserNhan,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongBaos_Users_IdUserTao",
                        column: x => x.IdUserTao,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_IdDichVu",
                table: "ThanhToans",
                column: "IdDichVu");

            migrationBuilder.CreateIndex(
                name: "IX_ChiSoDongHos_SoPhong_Loai_NgayNhap",
                table: "ChiSoDongHos",
                columns: new[] { "SoPhong", "Loai", "NgayNhap" });

            migrationBuilder.CreateIndex(
                name: "IX_ThongBaos_IdUserNhan",
                table: "ThongBaos",
                column: "IdUserNhan");

            migrationBuilder.CreateIndex(
                name: "IX_ThongBaos_IdUserTao",
                table: "ThongBaos",
                column: "IdUserTao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiSoDongHos");

            migrationBuilder.DropTable(
                name: "ThongBaos");

            migrationBuilder.DropIndex(
                name: "IX_ThanhToans_IdDichVu",
                table: "ThanhToans");

            migrationBuilder.DropColumn(
                name: "ChiSoDienCu",
                table: "Phongs");

            migrationBuilder.DropColumn(
                name: "ChiSoNuocCu",
                table: "Phongs");

            migrationBuilder.DropColumn(
                name: "NgayUp",
                table: "Anhs");
        }
    }
}
