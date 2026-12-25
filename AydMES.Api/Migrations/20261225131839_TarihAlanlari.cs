using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AydMES.Api.Migrations
{
    /// <inheritdoc />
    public partial class TarihAlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tarih",
                table: "KaliteOnaylari",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tarih",
                table: "DurusKayitlari",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tarih",
                table: "DefektKayitlari",
                type: "TEXT",
                nullable: true);

            // Mevcut kayıtların gerçek tarihi bilinmiyor; tarih filtresinde kaybolmamaları için güncelleme günü yazılır
            foreach (var tablo in new[] { "KaliteOnaylari", "DurusKayitlari", "DefektKayitlari" })
                migrationBuilder.Sql($"UPDATE {tablo} SET Tarih = date('now', 'localtime') WHERE Tarih IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tarih",
                table: "KaliteOnaylari");

            migrationBuilder.DropColumn(
                name: "Tarih",
                table: "DurusKayitlari");

            migrationBuilder.DropColumn(
                name: "Tarih",
                table: "DefektKayitlari");
        }
    }
}
