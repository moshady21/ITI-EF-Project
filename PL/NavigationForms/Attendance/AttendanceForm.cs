using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class AttendanceForm : Form
    {
        public AttendanceForm()
        {
            InitializeComponent();
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            SetupGrid(); // ✅ أضيف الـ Columns الأول
            LoadAttendance();
        }

        private void SetupGrid()
        {
            btnAdd.Text = "+ Add";
            btnEdit.Text = "Edit";
            btnDelete.Text = "Delete";

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                MakeCol("ID",      "ID"),
                MakeCol("Student", "Student"),
                MakeCol("Session", "Session"),
                MakeCol("Grade",   "Grade"),
                MakeCol("Notes",   "Notes")
            });
        }

        

        private void LoadAttendance()
        {
            using var db = new AppDbContext();

            var data = db.CourseSessionAttendances
                .Include(a => a.Student)
                .Include(a => a.CourseSession)
                .ToList()
                .Select(a => new
                {
                    ID = a.Id,
                    Student = a.Student.FirstName + " " + a.Student.LastName,
                    Session = a.CourseSession.Title,
                    Grade = a.Grade,
                    Notes = a.Notes
                }).ToList();

            attendanceBindingSource.DataSource = data;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var dialog = new AttendanceDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadAttendance();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var dialog = new AttendanceDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadAttendance();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Attendance ID to delete:", "Delete Attendance", ""),
                out int id)) return;

            var confirm = MessageBox.Show(
                $"Delete Attendance ID {id}?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var att = db.CourseSessionAttendances.Find(id);

            if (att == null)
            {
                MessageBox.Show("Not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.CourseSessionAttendances.Remove(att);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadAttendance();
        }
    }
}