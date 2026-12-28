using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAssigment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskReferrals_TaskAssignments_TaskAssignmentId",
                table: "TaskReferrals");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaskAssignmentId",
                table: "TaskReferrals",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskReferrals_TaskAssignments_TaskAssignmentId",
                table: "TaskReferrals",
                column: "TaskAssignmentId",
                principalTable: "TaskAssignments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskReferrals_TaskAssignments_TaskAssignmentId",
                table: "TaskReferrals");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaskAssignmentId",
                table: "TaskReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskReferrals_TaskAssignments_TaskAssignmentId",
                table: "TaskReferrals",
                column: "TaskAssignmentId",
                principalTable: "TaskAssignments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
