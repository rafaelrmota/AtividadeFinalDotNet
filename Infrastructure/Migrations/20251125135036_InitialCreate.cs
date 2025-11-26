using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Developer = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Games_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9521), "Jogos de ação e aventura", true, "Ação", null },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9523), "Jogos de interpretação de papéis", true, "RPG", null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9523), "Jogos esportivos", true, "Esportes", null }
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Developer", "ImageUrl", "IsActive", "Price", "Publisher", "ReleaseDate", "Stock", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9561), "Explore um vasto mundo aberto em uma aventura épica", "Nintendo", "https://placeholder.svg?height=300&width=200&query=zelda+breath+of+the+wild", true, 299.90m, "Nintendo", new DateTime(2017, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 50, "The Legend of Zelda: Breath of the Wild", null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9564), "Um RPG de ação desafiador em um mundo sombrio", "FromSoftware", "https://placeholder.svg?height=300&width=200&query=elden+ring", true, 249.90m, "Bandai Namco", new DateTime(2022, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, "Elden Ring", null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 11, 25, 13, 50, 35, 18, DateTimeKind.Utc).AddTicks(9567), "O melhor jogo de futebol do ano", "EA Sports", "https://placeholder.svg?height=300&width=200&query=fifa+24", true, 299.90m, "Electronic Arts", new DateTime(2023, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 100, "FIFA 24", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_CategoryId",
                table: "Games",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
