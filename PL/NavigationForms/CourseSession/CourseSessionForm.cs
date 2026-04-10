using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class CourseSessionForm : Form
    {
        public CourseSessionForm()
        {
            InitializeComponent();
        }

        private void CourseSessionForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadSessions();
        }

        private void SetupGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
                {
                    MakeCol("ID",         "ID"),
                    MakeCol("Title",      "Title"),
                    MakeCol("Date",       "Date"),
                    MakeCol("Course",     "Course"),
                    MakeCol("Instructor", "Instructor")
                });
            btnAdd.Text = "+ Add";
            btnEdit.Text = "Edit";
            btnDelete.Text = "Delete";  
        }

        private void LoadSessions()
        {
            using var db = new AppDbContext();

            var data = db.CourseSessions
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .ToList()
                .Select(s => new
                {
                    ID = s.CourseSessionId,
                    Title = s.Title,
                    Date = s.dateTime.ToShortDateString(),
                    Course = s.Course.Name,
                    Instructor = s.Instructor.FirstName + " " + s.Instructor.LastName
                }).ToList();
            //lblTotal.Text = "Totall is : " + data.Count.ToString();
            sessionBindingSource.DataSource = data;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var dialog = new CourseSessionDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadSessions();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var dialog = new CourseSessionDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadSessions();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Session ID to delete:", "Delete Session", ""),
                out int id)) return;

            var confirm = MessageBox.Show(
                $"Delete Session ID {id}?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var session = db.CourseSessions.Find(id);

            if (session == null)
            {
                MessageBox.Show("Not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.CourseSessions.Remove(session);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadSessions();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}