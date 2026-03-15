using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyPhongTro.Migrations
{
    /// <inheritdoc />
    public partial class TaoDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DichVus",
                columns: table => new
                {
                    IdDichVu = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TenDv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DonVi = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Gia = table.Column<double>(type: "float", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DichVus", x => x.IdDichVu);
                });

            migrationBuilder.CreateTable(
                name: "Phongs",
                columns: table => new
                {
                    SoPhong = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    GiaPhong = table.Column<double>(type: "float", nullable: false),
                    TinhTrang = table.Column<bool>(type: "bit", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phongs", x => x.SoPhong);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    IdRole = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TenRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.IdRole);
                });

            migrationBuilder.CreateTable(
                name: "Anhs",
                columns: table => new
                {
                    IdAnh = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    SoPhong = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anhs", x => x.IdAnh);
                    table.ForeignKey(
                        name: "FK_Anhs_Phongs_SoPhong",
                        column: x => x.SoPhong,
                        principalTable: "Phongs",
                        principalColumn: "SoPhong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Sdt = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    HashPassword = table.Column<byte[]>(type: "VARBINARY(64)", nullable: false),
                    Salt = table.Column<byte[]>(type: "VARBINARY(16)", nullable: false),
                    NgayBd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cccd = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    IdRole = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    SoPhong = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_Users_Phongs_SoPhong",
                        column: x => x.SoPhong,
                        principalTable: "Phongs",
                        principalColumn: "SoPhong",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Roles_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Roles",
                        principalColumn: "IdRole",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SuDungs",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    IdDichVu = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    TuNgay = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuDungs", x => new { x.IdUser, x.IdDichVu });
                    table.ForeignKey(
                        name: "FK_SuDungs_DichVus_IdDichVu",
                        column: x => x.IdDichVu,
                        principalTable: "DichVus",
                        principalColumn: "IdDichVu",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuDungs_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThanhToans",
                columns: table => new
                {
                    IdThanhToan = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TongTien = table.Column<double>(type: "float", nullable: false),
                    NgayTt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Pttt = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TuNgay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DenNgay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaThanhToan = table.Column<bool>(type: "bit", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    SoPhong = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    IdDichVu = table.Column<string>(type: "nvarchar(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhToans", x => x.IdThanhToan);
                    table.ForeignKey(
                        name: "FK_ThanhToans_Phongs_SoPhong",
                        column: x => x.SoPhong,
                        principalTable: "Phongs",
                        principalColumn: "SoPhong",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThanhToans_SuDungs_IdUser_IdDichVu",
                        columns: x => new { x.IdUser, x.IdDichVu },
                        principalTable: "SuDungs",
                        principalColumns: new[] { "IdUser", "IdDichVu" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Anhs_SoPhong",
                table: "Anhs",
                column: "SoPhong");

            migrationBuilder.CreateIndex(
                name: "IX_SuDungs_IdDichVu",
                table: "SuDungs",
                column: "IdDichVu");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_IdUser_IdDichVu",
                table: "ThanhToans",
                columns: new[] { "IdUser", "IdDichVu" });

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToans_SoPhong",
                table: "ThanhToans",
                column: "SoPhong");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdRole",
                table: "Users",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_Users_SoPhong",
                table: "Users",
                column: "SoPhong");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Anhs");

            migrationBuilder.DropTable(
                name: "ThanhToans");

            migrationBuilder.DropTable(
                name: "SuDungs");

            migrationBuilder.DropTable(
                name: "DichVus");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Phongs");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
