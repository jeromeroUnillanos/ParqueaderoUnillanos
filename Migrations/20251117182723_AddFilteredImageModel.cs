using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Parqueadero.Migrations
{
    /// <inheritdoc />
    public partial class AddFilteredImageModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FilteredImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OcrJobId = table.Column<int>(type: "integer", nullable: false),
                    FilterType = table.Column<int>(type: "integer", nullable: false),
                    ImagePath = table.Column<string>(type: "text", nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FilteredImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FilteredImages_OcrJobs_OcrJobId",
                        column: x => x.OcrJobId,
                        principalTable: "OcrJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FilteredImages_FilterType",
                table: "FilteredImages",
                column: "FilterType");

            migrationBuilder.CreateIndex(
                name: "IX_FilteredImages_OcrJobId",
                table: "FilteredImages",
                column: "OcrJobId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FilteredImages");
        }
    }
}
