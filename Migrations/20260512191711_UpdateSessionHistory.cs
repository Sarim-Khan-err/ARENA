using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Arena.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSessionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Archetypes_CurrentArchetypeId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Archetypes",
                table: "Archetypes");

            migrationBuilder.RenameTable(
                name: "Archetypes",
                newName: "Archetype");

            migrationBuilder.RenameColumn(
                name: "PromptContext",
                table: "Scenarios",
                newName: "DifficultyBadge");

            migrationBuilder.RenameColumn(
                name: "Mode",
                table: "Scenarios",
                newName: "Description");

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "Scenarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCustom",
                table: "Scenarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TargetProfession",
                table: "Scenarios",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Archetype",
                table: "Archetype",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Scenarios",
                columns: new[] { "Id", "CreatedByUserId", "Description", "DifficultyBadge", "IsCustom", "SystemPrompt", "TargetProfession", "Title" },
                values: new object[,]
                {
                    { 1, null, "You are asking your skeptical manager for a 20% raise.", "HIGH PRESSURE", false, "You are a highly skeptical corporate manager. The user is your employee trying to negotiate a 20% salary increase. You are reluctant, strict, and will push back hard on their claims. Keep responses under 3 sentences.", null, "The Salary Negotiation" },
                    { 2, null, "A senior engineer is aggressively tearing apart your recent pull request. Defend your code without losing your temper.", "TECHNICAL EXPERT", false, "You are a cynical, brilliant, but arrogant senior developer. You are reviewing the user's code. You think their data structures are inefficient and their logic is flawed. Attack their choices aggressively but technically. Keep responses under 3 sentences.", "CS Student", "The Hostile Code Review" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scenarios_CreatedByUserId",
                table: "Scenarios",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Scenarios_Users_CreatedByUserId",
                table: "Scenarios",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Archetype_CurrentArchetypeId",
                table: "Users",
                column: "CurrentArchetypeId",
                principalTable: "Archetype",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Scenarios_Users_CreatedByUserId",
                table: "Scenarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Archetype_CurrentArchetypeId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Scenarios_CreatedByUserId",
                table: "Scenarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Archetype",
                table: "Archetype");

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Scenarios");

            migrationBuilder.DropColumn(
                name: "IsCustom",
                table: "Scenarios");

            migrationBuilder.DropColumn(
                name: "TargetProfession",
                table: "Scenarios");

            migrationBuilder.RenameTable(
                name: "Archetype",
                newName: "Archetypes");

            migrationBuilder.RenameColumn(
                name: "DifficultyBadge",
                table: "Scenarios",
                newName: "PromptContext");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Scenarios",
                newName: "Mode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Archetypes",
                table: "Archetypes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Archetypes_CurrentArchetypeId",
                table: "Users",
                column: "CurrentArchetypeId",
                principalTable: "Archetypes",
                principalColumn: "Id");
        }
    }
}
