using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Migrations
{
    public partial class AddUsersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            // Dynamically generate password hashes using PasswordHasher
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<SmartHome.Models.User>();
            var adminUser = new SmartHome.Models.User { Id = 1, Username = "admin", Role = "Admin" };
            var regularUser = new SmartHome.Models.User { Id = 2, Username = "user", Role = "User" };
            
            var adminHash = hasher.HashPassword(adminUser, "Admin123!");
            var userHash = hasher.HashPassword(regularUser, "User123!");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Username", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, "admin", adminHash, "Admin" },
                    { 2, "user", userHash, "User" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
