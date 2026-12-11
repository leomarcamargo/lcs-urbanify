using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rotamo.Fleet.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261211112658_AddVehicleStateMachine : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Status",
            schema: "domain",
            table: "Vehicles",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<string>(
            name: "Category",
            schema: "domain",
            table: "Vehicles",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "EnergyType",
            schema: "domain",
            table: "Vehicles",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Model",
            schema: "domain",
            table: "Vehicles",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ReservedUntil",
            schema: "domain",
            table: "Vehicles",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "RideId",
            schema: "domain",
            table: "Vehicles",
            type: "uniqueidentifier",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Category",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.DropColumn(
            name: "EnergyType",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.DropColumn(
            name: "Model",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.DropColumn(
            name: "ReservedUntil",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.DropColumn(
            name: "RideId",
            schema: "domain",
            table: "Vehicles");

        migrationBuilder.AlterColumn<int>(
            name: "Status",
            schema: "domain",
            table: "Vehicles",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);
    }
}
