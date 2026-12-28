using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTaskattachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDifferentPass",
                table: "TaskAttachments");

            migrationBuilder.AddColumn<int>(
                name: "UrlType",
                table: "TaskAttachments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlType",
                table: "TaskAttachments");

            migrationBuilder.AddColumn<bool>(
                name: "IsDifferentPass",
                table: "TaskAttachments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
