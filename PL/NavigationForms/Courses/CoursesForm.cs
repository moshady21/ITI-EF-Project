using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class CoursesForm : Form
    {
        public CoursesForm()
        {
            InitializeComponent();
        }

        private void CoursesForm_Load(object sender, EventArgs e)
        {
            LoadCourse();
        }

        private void LoadCourse()
        {
            using var db = new AppDbContext();

            var data = db.Courses
                .Include(c => c.instructor)
                .Include(c => c.Department)
                .Select(s => new
                {
                    Number = s.CourseId,
                    Name = s.Name,
                    Duration = s.Duration,
                    Department = s.Department.Name,
                    Instructor = s.instructor.FirstName + " " + s.instructor.LastName
                }).ToList();

            label3.Text = "Total: " + data.Count;
            instructorBindingSource1.DataSource = data;
            dataGridView1.DataSource = instructorBindingSource1;
        }

        // ===== Add =====
        private void button1_Click_1(object sender, EventArgs e)
        {
            var dialog = new CourseDialog(); // Add Mode
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadCourse();
        }

        // ===== Edit =====
        private void button2_Click_1(object sender, EventArgs e)
        {
            var dialog = new CourseDialog(); // Edit Mode - هيكتب الـ ID
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadCourse();
        }

        // ===== Delete =====
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Course ID to delete:",
                    "Delete Course", ""),
                out int id))
            {
                MessageBox.Show("Invalid ID!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete Course ID {id}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var course = db.Courses.Find(id);

            if (course == null)
            {
                MessageBox.Show("Course not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Courses.Remove(course);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadCourse();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}