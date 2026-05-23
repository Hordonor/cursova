using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Migrations
{
    /// <inheritdoc />
    public partial class AddAutomationRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"AutomationRules\";");

            migrationBuilder.CreateTable(
                name: "AutomationRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TriggerDeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Condition = table.Column<string>(type: "TEXT", nullable: false),
                    ThresholdValue = table.Column<double>(type: "REAL", nullable: false),
                    ActionDeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    ActionToPerform = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutomationRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AutomationRules_SmartDevices_ActionDeviceId",
                        column: x => x.ActionDeviceId,
                        principalTable: "SmartDevices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AutomationRules_SmartDevices_TriggerDeviceId",
                        column: x => x.TriggerDeviceId,
                        principalTable: "SmartDevices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AutomationRules",
                columns: new[] { "Id", "ActionDeviceId", "ActionToPerform", "Condition", "IsActive", "Name", "ThresholdValue", "TriggerDeviceId" },
                values: new object[] { 1, 4, "TurnOn", "Above", true, "Охолодження", 25.0, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_AutomationRules_ActionDeviceId",
                table: "AutomationRules",
                column: "ActionDeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_AutomationRules_TriggerDeviceId",
                table: "AutomationRules",
                column: "TriggerDeviceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutomationRules");
        }
    }
}
