using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class StudentsForm : Form
    {
        public StudentsForm()
        {
            InitializeComponent();
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents(string search = "")
        {
            using var db = new AppDbContext();
            var query = db.Students
                .Include(s => s.CourseStudents)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s =>
                    s.FirstName.Contains(search) ||
                    s.LastName.Contains(search) ||
                    s.Phone.Contains(search));

            var data = query.Select(s => new
            {
                StudentID = s.StudentID,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Phone = s.Phone,
                CourseStudents = s.CourseStudents.Count,
                Attendances = s.Attendances.Count
            }).ToList();
            label3.Text = "Total: " + db.Students.Count();

            studentBindingSource.DataSource = data;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();

            var student = new Student
            {
                FirstName = "New",
                LastName = "Student",
                Phone = ""
            };
            db.Students.Add(student);
            db.SaveChanges();

            var dialog = new StudentDialog();
            dialog.SetId(student.StudentID);
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadStudents();
            else
            {
                db.Students.Remove(student);
                db.SaveChanges();
                LoadStudents();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            var dialog = new StudentDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadStudents();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Student ID to delete:",
                    "Delete Student", ""),
                out int id))
            {
                MessageBox.Show("Invalid ID!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete student ID {id}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var student = db.Students.Find(id);

            if (student == null)
            {
                MessageBox.Show("Student not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Students.Remove(student);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadStudents();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}