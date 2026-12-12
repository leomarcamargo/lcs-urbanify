using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rotamo.Rides.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261212001130_RideStateMachineAndActiveIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Status",
            schema: "domain",
            table: "Rides",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "StartedAt",
            schema: "domain",
            table: "Rides",
            type: "datetimeoffset",
            nullable: true,
            oldClrType: typeof(DateTimeOffset),
            oldType: "datetimeoffset");

        migrationBuilder.AddColumn<int>(
            name: "EnergyPercent",
            schema: "domain",
            table: "Rides",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FailureReason",
            schema: "domain",
            table: "Rides",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "OdometerKm",
            schema: "domain",
            table: "Rides",
            type: "decimal(12,3)",
            precision: 12,
            scale: 3,
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "RiderId",
            schema: "domain",
            table: "Rides",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<byte[]>(
            name: "RowVersion",
            schema: "domain",
            table: "Rides",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.CreateIndex(
            name: "IX_Rides_RiderId_Active",
            schema: "domain",
            table: "Rides",
            column: "RiderId",
            unique: true,
            filter: "[Status] IN ('Pending', 'InProgress')");

        migrationBuilder.CreateIndex(
            name: "IX_Rides_VehicleId",
            schema: "domain",
            table: "Rides",
            column: "VehicleId");

        migrationBuilder.CreateIndex(
            name: "IX_Rides_VehicleId_Active",
            schema: "domain",
            table: "Rides",
            column: "VehicleId",
            unique: true,
            filter: "[Status] IN ('Pending', 'InProgress')");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Rides_RiderId_Active",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropIndex(
            name: "IX_Rides_VehicleId",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropIndex(
            name: "IX_Rides_VehicleId_Active",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropColumn(
            name: "EnergyPercent",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropColumn(
            name: "FailureReason",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropColumn(
            name: "OdometerKm",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropColumn(
            name: "RiderId",
            schema: "domain",
            table: "Rides");

        migrationBuilder.DropColumn(
            name: "RowVersion",
            schema: "domain",
            table: "Rides");

        migrationBuilder.AlterColumn<int>(
            name: "Status",
            schema: "domain",
            table: "Rides",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "StartedAt",
            schema: "domain",
            table: "Rides",
            type: "datetimeoffset",
            nullable: false,
            defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
            oldClrType: typeof(DateTimeOffset),
            oldType: "datetimeoffset",
            oldNullable: true);
    }
}
