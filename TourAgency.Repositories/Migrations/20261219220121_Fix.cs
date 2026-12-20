using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourAgency.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class Fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "Tour",
                newName: "MaxParticipants");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Tourist",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Tourist",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "TourCity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "TourCity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "VisitOrder",
                table: "TourCity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Tour",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Tour",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Tour",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Tour",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Hotels",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Country",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Country",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "City",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "City",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExtraService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraService", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelExtraService",
                columns: table => new
                {
                    ExtraServiceId = table.Column<int>(type: "int", nullable: false),
                    HotelId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelExtraService", x => new { x.HotelId, x.ExtraServiceId });
                    table.ForeignKey(
                        name: "FK_HotelExtraService_ExtraService_ExtraServiceId",
                        column: x => x.ExtraServiceId,
                        principalTable: "ExtraService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HotelExtraService_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "HotelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TourCity_TourId_VisitOrder",
                table: "TourCity",
                columns: new[] { "TourId", "VisitOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HotelExtraService_ExtraServiceId",
                table: "HotelExtraService",
                column: "ExtraServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HotelExtraService");

            migrationBuilder.DropTable(
                name: "ExtraService");

            migrationBuilder.DropIndex(
                name: "IX_TourCity_TourId_VisitOrder",
                table: "TourCity");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Tourist");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Tourist");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "TourCity");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "TourCity");

            migrationBuilder.DropColumn(
                name: "VisitOrder",
                table: "TourCity");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Tour");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Tour");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Tour");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Tour");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Country");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Country");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "City");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "City");

            migrationBuilder.RenameColumn(
                name: "MaxParticipants",
                table: "Tour",
                newName: "Duration");
        }
    }
}
