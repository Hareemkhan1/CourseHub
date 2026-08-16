using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseHub.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignmentRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Assignments");

            migrationBuilder.RenameColumn(
                name: "Completed",
                table: "Assignments",
                newName: "IsCompleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsCompleted",
                table: "Assignments",
                newName: "Completed");

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "Assignments",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
