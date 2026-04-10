using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            SetupGrids();
            LoadStats();
            LoadTopStudents();
            LoadSessionsPerCourse();
            LoadAllAttendance();
        }
        private void SetupGrids()
        {
            // ===== Top Students =====
            ApplyGridStyle(dgvTopStudents);
            dgvTopStudents.Columns.Clear();
            dgvTopStudents.Columns.AddRange(new DataGridViewColumn[]
            {
        MakeCol("FirstName", "First Name"),
        MakeCol("LastName",  "Last Name"),
        MakeCol("AvgGrade",  "Avg Grade"),
        MakeCol("Sessions",  "Sessions")
            });

            // ===== Courses =====
            ApplyGridStyle(dgvCourses);
            dgvCourses.Columns.Clear();
            dgvCourses.Columns.AddRange(new DataGridViewColumn[]
            {
        MakeCol("Course",     "Course"),
        MakeCol("Instructor", "Instructor"),
        MakeCol("Sessions",   "Sessions"),
        MakeCol("Students",   "Students")
            });

            // ===== Attendance =====
            ApplyGridStyle(dgvAttendance);
            dgvAttendance.Columns.Clear();
            dgvAttendance.Columns.AddRange(new DataGridViewColumn[]
            {
        MakeCol("Student",    "Student"),
        MakeCol("Course",     "Course"),
        MakeCol("Session",    "Session"),
        MakeCol("Date",       "Date"),
        MakeCol("Instructor", "Instructor"),
        MakeCol("Grade",      "Grade"),
        MakeCol("Notes",      "Notes")
            });
        }

        private void LoadStats()
        {
            using var db = new AppDbContext();

            lblStudentsVal.Text = db.Students.Count().ToString();
            lblSessionsVal.Text = db.CourseSessions.Count().ToString();
            lblAttendVal.Text = db.CourseSessionAttendances.Count().ToString();

            var avg = db.CourseSessionAttendances
                .Where(a => a.Grade != null)
                .Average(a => (double?)a.Grade);

            lblAvgVal.Text = avg.HasValue ? Math.Round(avg.Value, 1).ToString() : "N/A";
        }

        private void LoadTopStudents()
        {
            using var db = new AppDbContext();

            var raw = db.CourseSessionAttendances
                .Where(a => a.Grade != null)
                .Include(a => a.Student)
                .ToList();

            var data = raw
                .GroupBy(a => new
                {
                    a.StudentID,
                    a.Student.FirstName,
                    a.Student.LastName
                })
                .Select(g => new
                {
                    FirstName = g.Key.FirstName,
                    LastName = g.Key.LastName,
                    AvgGrade = Math.Round(g.Average(a => (double)a.Grade), 1),
                    Sessions = g.Count()
                })
                .OrderByDescending(x => x.AvgGrade)
                .ToList();

            topStudentsBindingSource.DataSource = data;
        }

        private void LoadSessionsPerCourse()
        {
            using var db = new AppDbContext();

            var courses = db.Courses
                .Include(c => c.CourseSessions)
                .Include(c => c.courseStudents)
                .Include(c => c.instructor)
                .ToList();

            var data = courses.Select(c => new
            {
                Course = c.Name,
                Instructor = c.instructor.FirstName + " " + c.instructor.LastName,
                Sessions = c.CourseSessions.Count,
                Students = c.courseStudents.Count
            }).ToList();

            coursesBindingSource.DataSource = data;
        }

        private void LoadAllAttendance()
        {
            using var db = new AppDbContext();

            var raw = db.CourseSessionAttendances
                .Include(a => a.Student)
                .Include(a => a.CourseSession)
                    .ThenInclude(cs => cs.Course)
                .Include(a => a.CourseSession)
                    .ThenInclude(cs => cs.Instructor)
                .ToList();

            var data = raw.Select(a => new
            {
                Student = a.Student.FirstName + " " + a.Student.LastName,
                Course = a.CourseSession.Course.Name,
                Session = a.CourseSession.Title,
                Date = a.CourseSession.dateTime.ToShortDateString(),
                Instructor = a.CourseSession.Instructor.FirstName + " " + a.CourseSession.Instructor.LastName,
                Grade = a.Grade,
                Notes = a.Notes
            })
            .OrderByDescending(a => a.Grade)
            .ToList();

            attendanceBindingSource.DataSource = data;
        }

        private void lblAttendVal_Click(object sender, EventArgs e)
        {

        }
    }
}