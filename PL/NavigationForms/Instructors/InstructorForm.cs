using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms.Instructors
{
    public partial class InstructorForm : Form
    {

        public InstructorForm()
        {
            InitializeComponent();
        }

        private void InstructorForm_Load(object sender, EventArgs e)
        {
            LoadInstructor();
        }

        private void LoadInstructor()
        {
            using (var db = new AppDbContext())
            {
                var data = db.Instructors
                    .Include(d => d.Department)
                    .Include(s => s.CourseSessions)
                    .Select(s => new
                    {
                        InstructorId = s.InstructorId,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        Phone = s.Phone,
                        Department = s.Department.Name,
                        courses = s.CourseSessions.Count()
                    }).ToList();

                label3.Text = "Total: " + db.Instructors.Count();

                instructorBindingSource1.DataSource = data;
                dataGridView1.DataSource = instructorBindingSource1;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();

            var instructor = new DAL.Models.Instructor
            {
                FirstName = "New",
                LastName = "location",
                Phone="123",
                DepartmentID=1
            };
            db.Instructors.Add(instructor);
            db.SaveChanges();

            var dialog = new InstructorDialog();
            dialog.SetId(instructor.InstructorId);
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadInstructor();
            else
            {
                db.Instructors.Remove(instructor);
                db.SaveChanges();
                LoadInstructor();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var dialog = new InstructorDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadInstructor();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter instructor ID to delete:",
                    "Delete instructor", ""),
                out int id))
            {
                MessageBox.Show("Invalid ID!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete instructor ID {id}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var dept = db.Instructors.Find(id);

            if (dept == null)
            {
                MessageBox.Show("instructor not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Instructors.Remove(dept);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadInstructor();
        }


    }
}

