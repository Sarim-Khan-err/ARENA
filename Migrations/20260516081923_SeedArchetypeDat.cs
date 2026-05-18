using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Arena.Migrations
{
    /// <inheritdoc />
    public partial class SeedArchetypeDat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Archetypes",
                columns: new[] { "Id", "BadgeColor", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "bg-dark text-warning border border-warning", "You are perfectly balanced. You hold your ground, never lose your cool, and communicate flawlessly.", "The Mastermind" },
                    { 2, "bg-primary", "High Control, High Clarity. You stay completely calm under pressure and communicate clearly.", "The Diplomat" },
                    { 3, "bg-danger", "High Confidence, Low Control. You push back hard, but you tend to get aggressive under pressure.", "The Bulldozer" },
                    { 4, "bg-info text-dark", "High Clarity, Low Confidence. Your arguments are logical, but you back down when pressed.", "The Analyst" },
                    { 5, "bg-secondary", "Still finding your footing in high-pressure communications.", "The Rookie" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
