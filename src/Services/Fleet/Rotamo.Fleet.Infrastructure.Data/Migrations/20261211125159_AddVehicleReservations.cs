using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rotamo.Fleet.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261211125159_AddVehicleReservations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(
            name: "RowVersion",
            schema: "domain",
            table: "Vehicles",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.CreateTable(
            name: "Reservations",
            schema: "domain",
            columns: table => new
            {
                RideId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reservations", x => x.RideId);
                table.ForeignKey(
                    name: "FK_Reservations_Vehicles_VehicleId",
                    column: x => x.VehicleId,
                    principalSchema: "domain",
                    principalTable: "Vehicles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_Status_ReservedUntil",
            schema: "domain",
            table: "Vehicles",
            columns: new[] { "Status", "ReservedUntil" });

        migrationBuilder.CreateIndex(
            name: "IX_Reservations_VehicleId",
            schema: "domain",
            table: "Reservations",
            column: "VehicleId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Reservations",
            schema: "domain");

        migrationBuilder.DropIndex(
            name: "IX_Vehicles_Status_ReservedUntil",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.DropColumn(
            name: "RowVersion",
            schema: "domain",
            table: "Vehicles");
    }
}
