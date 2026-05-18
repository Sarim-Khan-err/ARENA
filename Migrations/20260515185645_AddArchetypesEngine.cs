using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arena.Migrations
{
    /// <inheritdoc />
    public partial class AddArchetypesEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Archetype_CurrentArchetypeId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Archetype",
                table: "Archetype");

            migrationBuilder.DropColumn(
                name: "Faction",
                table: "Archetype");

            migrationBuilder.RenameTable(
                name: "Archetype",
                newName: "Archetypes");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Archetypes",
                newName: "BadgeColor");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "BadgeColor",
                table: "Archetype",
                newName: "ImageUrl");

            migrationBuilder.AddColumn<string>(
                name: "Faction",
                table: "Archetype",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Archetype",
                table: "Archetype",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Archetype_CurrentArchetypeId",
                table: "Users",
                column: "CurrentArchetypeId",
                principalTable: "Archetype",
                principalColumn: "Id");
        }
    }
}
