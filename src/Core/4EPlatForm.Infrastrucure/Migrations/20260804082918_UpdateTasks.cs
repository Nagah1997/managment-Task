using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "taskFinishType",
                table: "Tasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TransactionAttachmentNoteId",
                table: "TaskAttachments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TransactionAttachmentNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    taskAttachmentType = table.Column<int>(type: "int", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionAttachmentNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionAttachmentNotes_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskAttachments_TransactionAttachmentNoteId",
                table: "TaskAttachments",
                column: "TransactionAttachmentNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionAttachmentNotes_TaskId",
                table: "TransactionAttachmentNotes",
                column: "TaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskAttachments_TransactionAttachmentNotes_TransactionAttachmentNoteId",
                table: "TaskAttachments",
                column: "TransactionAttachmentNoteId",
                principalTable: "TransactionAttachmentNotes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskAttachments_TransactionAttachmentNotes_TransactionAttachmentNoteId",
                table: "TaskAttachments");

            migrationBuilder.DropTable(
                name: "TransactionAttachmentNotes");

            migrationBuilder.DropIndex(
                name: "IX_TaskAttachments_TransactionAttachmentNoteId",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "taskFinishType",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "TransactionAttachmentNoteId",
                table: "TaskAttachments");
        }
    }
}
