using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SuperHero.Infra.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Heroes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    HeroName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Height = table.Column<float>(type: "real", nullable: false),
                    Weight = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heroes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Superpowers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Superpowers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HeroSuperpowers",
                columns: table => new
                {
                    HeroId = table.Column<int>(type: "int", nullable: false),
                    SuperpowerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeroSuperpowers", x => new { x.HeroId, x.SuperpowerId });
                    table.ForeignKey(
                        name: "FK_HeroSuperpowers_Heroes_HeroId",
                        column: x => x.HeroId,
                        principalTable: "Heroes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HeroSuperpowers_Superpowers_SuperpowerId",
                        column: x => x.SuperpowerId,
                        principalTable: "Superpowers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Heroes",
                columns: new[] { "Id", "BirthDate", "Height", "HeroName", "Name", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(1938, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 191f, "Superman", "Clark Kent", 107f },
                    { 2, new DateTime(1941, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 183f, "Wonder Woman", "Diana Prince", 74f },
                    { 3, new DateTime(1939, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 188f, "Batman", "Bruce Wayne", 95f }
                });

            migrationBuilder.InsertData(
                table: "Superpowers",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Ability to exert extreme physical force", "Super Strength" },
                    { 2, "Ability to fly through the air", "Flight" },
                    { 3, "Ability to become invisible", "Invisibility" },
                    { 4, "Ability to read minds", "Telepathy" },
                    { 5, "Ability to move at incredible speeds", "Super Speed" },
                    { 6, "Ability to heal rapidly from injuries", "Healing Factor" },
                    { 7, "Ability to project energy beams", "Energy Blasts" },
                    { 8, "Ability to change physical form", "Shapeshifting" },
                    { 9, "Ability to move objects with the mind", "Telekinesis" },
                    { 10, "Ability to manipulate time", "Time Manipulation" },
                    { 11, "Exceptional intellectual capacity", "Intelligence" },
                    { 12, "Wealth and resources", "Money" }
                });

            migrationBuilder.InsertData(
                table: "HeroSuperpowers",
                columns: new[] { "HeroId", "SuperpowerId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 1 },
                    { 2, 3 },
                    { 3, 11 },
                    { 3, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Heroes_HeroName",
                table: "Heroes",
                column: "HeroName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HeroSuperpowers_SuperpowerId",
                table: "HeroSuperpowers",
                column: "SuperpowerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HeroSuperpowers");

            migrationBuilder.DropTable(
                name: "Heroes");

            migrationBuilder.DropTable(
                name: "Superpowers");
        }
    }
}
