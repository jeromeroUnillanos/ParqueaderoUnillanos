using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parqueadero.Migrations.Auto_AddImageBlobs
{
    /// <inheritdoc />
    public partial class AddImageBlobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OriginalContentType",
                table: "OcrJobs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "OriginalImageData",
                table: "OcrJobs",
                type: "bytea",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecognizerUsed",
                table: "OcrJobs",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "FilteredImages",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "FilteredImages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Data",
                table: "FilteredImages",
                type: "bytea",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "FilteredImages",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalContentType",
                table: "OcrJobs");

            migrationBuilder.DropColumn(
                name: "OriginalImageData",
                table: "OcrJobs");

            migrationBuilder.DropColumn(
                name: "RecognizerUsed",
                table: "OcrJobs");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "FilteredImages");

            migrationBuilder.DropColumn(
                name: "Data",
                table: "FilteredImages");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "FilteredImages");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "FilteredImages",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
