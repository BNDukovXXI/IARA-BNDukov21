using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IaraSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class CompleteIaraSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Permits_People_CaptainId",
                table: "Permits");

            migrationBuilder.AddColumn<string>(
                name: "AgeCategory",
                table: "Tickets",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "Tickets",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PurchaseMethod",
                table: "Tickets",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TELKNumber",
                table: "Tickets",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CallSign",
                table: "Ships",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CaptainId",
                table: "Ships",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InternationalNumber",
                table: "Ships",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FishingGearDetails",
                table: "Permits",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SuspensionDate",
                table: "Permits",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SuspensionReason",
                table: "Permits",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActNumber",
                table: "Inspections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionType",
                table: "Inspections",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TicketId",
                table: "Inspections",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "FishingTrips",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "CaptainId",
                table: "FishingTrips",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FishingGear",
                table: "FishingTrips",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "FishingTrips",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "StoreInspections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InspectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    StoreName = table.Column<string>(type: "TEXT", nullable: false),
                    StoreAddress = table.Column<string>(type: "TEXT", nullable: false),
                    FishType = table.Column<string>(type: "TEXT", nullable: false),
                    QuantityKg = table.Column<double>(type: "REAL", nullable: false),
                    HasProperDocumentation = table.Column<bool>(type: "INTEGER", nullable: false),
                    DocumentationNotes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreInspections_Inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalTable: "Inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnloadingRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FishingTripId = table.Column<int>(type: "INTEGER", nullable: false),
                    UnloadingDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: false),
                    FishType = table.Column<string>(type: "TEXT", nullable: false),
                    QuantityKg = table.Column<double>(type: "REAL", nullable: false),
                    BuyerName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnloadingRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnloadingRecords_FishingTrips_FishingTripId",
                        column: x => x.FishingTripId,
                        principalTable: "FishingTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FishTransportRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UnloadingRecordId = table.Column<int>(type: "INTEGER", nullable: false),
                    VehicleNumber = table.Column<string>(type: "TEXT", nullable: false),
                    DriverName = table.Column<string>(type: "TEXT", nullable: false),
                    FromLocation = table.Column<string>(type: "TEXT", nullable: false),
                    ToLocation = table.Column<string>(type: "TEXT", nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    QuantityKg = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishTransportRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FishTransportRecords_UnloadingRecords_UnloadingRecordId",
                        column: x => x.UnloadingRecordId,
                        principalTable: "UnloadingRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ships_CaptainId",
                table: "Ships",
                column: "CaptainId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_TicketId",
                table: "Inspections",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_FishingTrips_CaptainId",
                table: "FishingTrips",
                column: "CaptainId");

            migrationBuilder.CreateIndex(
                name: "IX_FishTransportRecords_UnloadingRecordId",
                table: "FishTransportRecords",
                column: "UnloadingRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInspections_InspectionId",
                table: "StoreInspections",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_UnloadingRecords_FishingTripId",
                table: "UnloadingRecords",
                column: "FishingTripId");

            migrationBuilder.AddForeignKey(
                name: "FK_FishingTrips_People_CaptainId",
                table: "FishingTrips",
                column: "CaptainId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Inspections_Tickets_TicketId",
                table: "Inspections",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Permits_People_CaptainId",
                table: "Permits",
                column: "CaptainId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ships_People_CaptainId",
                table: "Ships",
                column: "CaptainId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FishingTrips_People_CaptainId",
                table: "FishingTrips");

            migrationBuilder.DropForeignKey(
                name: "FK_Inspections_Tickets_TicketId",
                table: "Inspections");

            migrationBuilder.DropForeignKey(
                name: "FK_Permits_People_CaptainId",
                table: "Permits");

            migrationBuilder.DropForeignKey(
                name: "FK_Ships_People_CaptainId",
                table: "Ships");

            migrationBuilder.DropTable(
                name: "FishTransportRecords");

            migrationBuilder.DropTable(
                name: "StoreInspections");

            migrationBuilder.DropTable(
                name: "UnloadingRecords");

            migrationBuilder.DropIndex(
                name: "IX_Ships_CaptainId",
                table: "Ships");

            migrationBuilder.DropIndex(
                name: "IX_Inspections_TicketId",
                table: "Inspections");

            migrationBuilder.DropIndex(
                name: "IX_FishingTrips_CaptainId",
                table: "FishingTrips");

            migrationBuilder.DropColumn(
                name: "AgeCategory",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "PurchaseMethod",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "TELKNumber",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "CallSign",
                table: "Ships");

            migrationBuilder.DropColumn(
                name: "CaptainId",
                table: "Ships");

            migrationBuilder.DropColumn(
                name: "InternationalNumber",
                table: "Ships");

            migrationBuilder.DropColumn(
                name: "FishingGearDetails",
                table: "Permits");

            migrationBuilder.DropColumn(
                name: "SuspensionDate",
                table: "Permits");

            migrationBuilder.DropColumn(
                name: "SuspensionReason",
                table: "Permits");

            migrationBuilder.DropColumn(
                name: "ActNumber",
                table: "Inspections");

            migrationBuilder.DropColumn(
                name: "InspectionType",
                table: "Inspections");

            migrationBuilder.DropColumn(
                name: "TicketId",
                table: "Inspections");

            migrationBuilder.DropColumn(
                name: "CaptainId",
                table: "FishingTrips");

            migrationBuilder.DropColumn(
                name: "FishingGear",
                table: "FishingTrips");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "FishingTrips");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "FishingTrips",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Permits_People_CaptainId",
                table: "Permits",
                column: "CaptainId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
