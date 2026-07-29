using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
//Add InstructorId column, Create an index on InstructorId, Add the foreign key constraint, Drop the AssignedCourseName column.

//Dropping AssignedCourseName

//copy the data before drpping the column

//FK_Courses_Instructors_InstructorId
namespace StudentPortalConsole.Migrations
{
    /// <inheritdoc />
    public partial class AddInstructorCourseRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Instructors_InstructorId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "AssignedCourseName",
                table: "Instructors");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Instructors_InstructorId",
                table: "Courses",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Instructors_InstructorId",
                table: "Courses");

            migrationBuilder.AddColumn<string>(
                name: "AssignedCourseName",
                table: "Instructors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Instructors_InstructorId",
                table: "Courses",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
