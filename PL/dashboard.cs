using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.PL.NavigationForms;
using WinFormsApp1.PL.NavigationForms.Department;
using WinFormsApp1.PL.NavigationForms.Instructors;


namespace WinFormsApp1.PL
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }
        private void dashboard_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void LoadStats()
        {
            AppDbContext db = new AppDbContext();
            lblStudentsCount.Text = db.Students.Count().ToString();
            lblInstructorsCount.Text = db.Instructors.Count().ToString();
            lblCoursesCount.Text = db.Courses.Count().ToString();
            label6.Text = db.Departments.Count().ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new StudentsForm().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new InstructorForm().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new CoursesForm().Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            new DepartmentForm().Show();

        }
        private void button5_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Do you want to close ..?",
                "Are You Sure ..?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                new Login().Show();
                this.Hide();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            new ReportsForm().Show();
        }


        private void button8_Click(object sender, EventArgs e)
        {
            new AttendanceForm().Show();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            new CourseSessionForm().Show();
        }

        private void lblInstructorsCount_Click(object sender, EventArgs e)
        {

        }
    }
}
