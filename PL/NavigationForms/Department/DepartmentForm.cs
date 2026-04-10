using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.PL.NavigationForms.Department
{
    public partial class DepartmentForm : Form
    {
        public DepartmentForm()
        {
            InitializeComponent();
        }
        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            LoadDepartment();
        }
        private void LoadDepartment()
        {
            using (var db = new AppDbContext())
            {
                var data = db.Departments
                    .Include(d => d.Instructors)
                    .Include(s => s.Courses)
                    .Select(s => new
                    {
                        DepartmentId = s.DepartmentId,
                        Name = s.Name,
                        Location = s.Location,
                        ManagerName = s.Instructors.FirstOrDefault(x => x.InstructorId == s.ManagerID).FirstName,
                        Instructors = string.Join(",", s.Instructors.Select(i => i.FirstName + " " + i.LastName)),
                        Courses = string.Join(",", s.Courses.Select(i => i.Name)),
                    }).ToList();

                label3.Text = "Total: " + db.Departments.Count();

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

            var department = new DAL.Models.Department
            {
                Name = "New",
                Location = "location",
                ManagerID = 1
            };
            db.Departments.Add(department);
            db.SaveChanges();

            var dialog = new DepartmentDialog();
            dialog.SetId(department.DepartmentId);
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadDepartment();
            else
            {
                db.Departments.Remove(department);
                db.SaveChanges();
                LoadDepartment();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var dialog = new DepartmentDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                LoadDepartment();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Department ID to delete:",
                    "Delete Department", ""),
                out int id))
            {
                MessageBox.Show("Invalid ID!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete Departmrnt ID {id}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var dept = db.Departments.Find(id);

            if (dept == null)
            {
                MessageBox.Show("Departmrnt not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Departments.Remove(dept);
            db.SaveChanges();

            MessageBox.Show("Deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadDepartment();
        }


    }
}
