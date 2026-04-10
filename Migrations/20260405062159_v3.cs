using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WinFormsApp1.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseId", "DepartmentId", "Duration", "Name", "instructorId" },
                values: new object[,]
                {
                    { 1, 1, 40f, "C# Programming", 1 },
                    { 2, 1, 30f, "Database Design", 2 },
                    { 3, 2, 45f, "Calculus I", 3 },
                    { 4, 3, 35f, "Physics Basics", 4 },
                    { 5, 4, 50f, "Organic Chemistry", 5 },
                    { 6, 5, 40f, "Cell Biology", 6 },
                    { 7, 6, 45f, "Circuit Analysis", 7 },
                    { 8, 7, 40f, "Thermodynamics", 8 },
                    { 9, 8, 35f, "Structural Engineering", 9 },
                    { 10, 9, 30f, "Business Management", 10 }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentID", "FirstName", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, "Omar", "Tarek", "01001111111" },
                    { 2, "Layla", "Mahmoud", "01002222222" },
                    { 3, "Youssef", "Samy", "01003333333" },
                    { 4, "Dina", "Fathy", "01004444444" },
                    { 5, "Karim", "Nabil", "01005555555" },
                    { 6, "Mariam", "Saad", "01006666666" },
                    { 7, "Fares", "Adel", "01007777777" },
                    { 8, "Nadia", "Ramzy", "01008888888" },
                    { 9, "Hassan", "Mostafa", "01009999999" },
                    { 10, "Salma", "Wagdy", "01000000000" }
                });

            migrationBuilder.InsertData(
                table: "CourseSessions",
                columns: new[] { "CourseSessionId", "CourseId", "InstructorId", "Title", "dateTime" },
                values: new object[,]
                {
                    { 1, 1, 1, "Intro to C#", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, 1, "OOP Concepts", new DateTime(2024, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, 2, "ER Diagrams", new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 2, 2, "Normalization", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 3, 3, "Limits & Derivatives", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 4, 4, "Newton's Laws", new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 5, 5, "Hydrocarbons", new DateTime(2024, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 6, 6, "Cell Structure", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 7, 7, "Ohm's Law", new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 8, 8, "Heat Transfer", new DateTime(2024, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "CourseStudents",
                columns: new[] { "CourseId", "StudentId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 3 },
                    { 2, 4 },
                    { 3, 5 },
                    { 3, 6 },
                    { 4, 7 },
                    { 5, 8 },
                    { 6, 9 },
                    { 7, 10 }
                });

            migrationBuilder.InsertData(
                table: "CourseSessionAttendances",
                columns: new[] { "Id", "CourseSessionId", "Grade", "Notes", "StudentID" },
                values: new object[,]
                {
                    { 1, 1, 90, "Excellent", 1 },
                    { 2, 1, 85, "Very Good", 2 },
                    { 3, 2, 92, "Excellent", 1 },
                    { 4, 2, 78, "Good", 2 },
                    { 5, 3, 88, "Very Good", 3 },
                    { 6, 3, 72, "Good", 4 },
                    { 7, 4, 95, "Excellent", 3 },
                    { 8, 5, 70, "Pass", 5 },
                    { 9, 6, 83, "Very Good", 7 },
                    { 10, 7, 77, "Good", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CourseSessionAttendances",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 4, 7 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 5, 8 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 6, 9 });

            migrationBuilder.DeleteData(
                table: "CourseStudents",
                keyColumns: new[] { "CourseId", "StudentId" },
                keyValues: new object[] { 7, 10 });

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CourseSessions",
                keyColumn: "CourseSessionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 5);
        }
    }
}
