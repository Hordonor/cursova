using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeviceLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    DeviceName = table.Column<string>(type: "TEXT", nullable: false),
                    ActionDescription = table.Column<string>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SmartDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    IsOn = table.Column<bool>(type: "INTEGER", nullable: false),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                    DeviceType = table.Column<int>(type: "INTEGER", nullable: false),
                    Brightness = table.Column<int>(type: "INTEGER", nullable: true),
                    TargetTemperature = table.Column<double>(type: "REAL", nullable: true),
                    CurrentTemperature = table.Column<double>(type: "REAL", nullable: true),
                    IsLocked = table.Column<bool>(type: "INTEGER", nullable: true),
                    Speed = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmartDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmartDevices_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SmartDevices_RoomId",
                table: "SmartDevices",
                column: "RoomId");

            // Seed Rooms
            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Вітальня" },
                    { 2, "Кухня" },
                    { 3, "Спальня" }
                });

            // Seed Devices
            // 0 - Light, 1 - Thermostat, 2 - Lock, 3 - Fan
            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "Brightness" },
                values: new object[] { 1, "Основне світло вітальні", true, 1, 0, 80 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "TargetTemperature", "CurrentTemperature" },
                values: new object[] { 2, "Термостат вітальні", true, 1, 1, 22.0, 21.5 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "IsLocked" },
                values: new object[] { 3, "Замок вхідних дверей", true, 1, 2, true });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "Speed" },
                values: new object[] { 4, "Вентилятор вітальні", false, 1, 3, 1 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "Brightness" },
                values: new object[] { 5, "Освітлення робочої зони", false, 2, 0, 100 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "Speed" },
                values: new object[] { 6, "Витяжка кухні", true, 2, 3, 2 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "Brightness" },
                values: new object[] { 7, "Нічник спальні", true, 3, 0, 30 });

            migrationBuilder.InsertData(
                table: "SmartDevices",
                columns: new[] { "Id", "Name", "IsOn", "RoomId", "DeviceType", "TargetTemperature", "CurrentTemperature" },
                values: new object[] { 8, "Термостат спальні", true, 3, 1, 20.0, 19.8 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmartDevices");

            migrationBuilder.DropTable(
                name: "DeviceLogs");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
