using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public class DepartmentItem
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }

    public class InstructorItem
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
    }

    public partial class CourseDialog : Form
    {
        private readonly bool _isEditMode;

        // Add Mode
        public CourseDialog()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        // Edit Mode
        public CourseDialog(int courseId)
        {
            InitializeComponent();
            _isEditMode = true;
            this.Load += (s, e) => txtId.Text = courseId.ToString();
        }

        private void CourseDialog_Load(object sender, EventArgs e)
        {
            LoadDepartments();

            if (_isEditMode)
            {
                lblTitle.Text = "Edit Course";
                this.Text = "Edit Course";
                txtId.Enabled = true;
                txtId.ReadOnly = true;
                // الحقول هتتفعل تلقائي لما يتحط الـ ID
            }
            else
            {
                lblTitle.Text = "Add Course";
                this.Text = "Add Course";
                lblId.Visible = false;
                txtId.Visible = false;
                txtName.Enabled = true;
                txtDuration.Enabled = true;
                cboDepartment.Enabled = true;
                cboInstructor.Enabled = true;
            }
        }

        private void LoadDepartments()
        {
            using var db = new AppDbContext();

            var depts = db.Departments
                .Select(d => new DepartmentItem
                {
                    DepartmentId = d.DepartmentId,
                    Name = d.Name
                })
                .ToList();

            cboDepartment.DataSource = depts;
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
        }

        private void LoadInstructors(int departmentId)
        {
            using var db = new AppDbContext();

            var instructors = db.Instructors
                .Where(i => i.DepartmentID == departmentId)
                .Select(i => new InstructorItem
                {
                    InstructorId = i.InstructorId,
                    FullName = i.FirstName + " " + i.LastName
                })
                .ToList();

            cboInstructor.DataSource = instructors;
            cboInstructor.DisplayMember = "FullName";
            cboInstructor.ValueMember = "InstructorId";
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedItem == null) return;
            int deptId = ((DepartmentItem)cboDepartment.SelectedItem).DepartmentId;
            LoadInstructors(deptId);
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (!_isEditMode) return;

            if (int.TryParse(txtId.Text.Trim(), out int id))
            {
                using var db = new AppDbContext();
                var course = db.Courses.Find(id);

                if (course != null)
                {
                    txtName.Text = course.Name;
                    txtDuration.Text = course.Duration.ToString();

                    foreach (DepartmentItem item in cboDepartment.Items)
                    {
                        if (item.DepartmentId == course.DepartmentId)
                        {
                            cboDepartment.SelectedItem = item;
                            break;
                        }
                    }

                    LoadInstructors(course.DepartmentId);

                    foreach (InstructorItem item in cboInstructor.Items)
                    {
                        if (item.InstructorId == course.instructorId)
                        {
                            cboInstructor.SelectedItem = item;
                            break;
                        }
                    }

                    txtName.Enabled = true;
                    txtDuration.Enabled = true;
                    cboDepartment.Enabled = true;
                    cboInstructor.Enabled = true;
                    lblError.Text = "";
                }
                else
                {
                    txtName.Clear();
                    txtDuration.Clear();
                    txtName.Enabled = false;
                    txtDuration.Enabled = false;
                    cboDepartment.Enabled = false;
                    cboInstructor.Enabled = false;
                    lblError.Text = $"ID {id} not found!";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                txtName.Clear();
                txtDuration.Clear();
                txtName.Enabled = false;
                txtDuration.Enabled = false;
                cboDepartment.Enabled = false;
                cboInstructor.Enabled = false;
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblError.Text = "Name is required!";
                txtName.Focus();
                return;
            }
            if (!float.TryParse(txtDuration.Text.Trim(), out float duration))
            {
                lblError.Text = "Duration must be a number!";
                txtDuration.Focus();
                return;
            }
            if (cboDepartment.SelectedItem == null)
            {
                lblError.Text = "Select a department!";
                return;
            }
            if (cboInstructor.SelectedItem == null)
            {
                lblError.Text = "Select an instructor!";
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (_isEditMode)
                {
                    // ===== Update =====
                    if (!int.TryParse(txtId.Text.Trim(), out int id))
                    {
                        lblError.Text = "Invalid ID!";
                        return;
                    }

                    var course = db.Courses.Find(id);
                    if (course == null)
                    {
                        lblError.Text = $"Course ID {id} not found!";
                        return;
                    }

                    course.Name = txtName.Text.Trim();
                    course.Duration = duration;
                    course.DepartmentId = ((DepartmentItem)cboDepartment.SelectedItem).DepartmentId;
                    course.instructorId = ((InstructorItem)cboInstructor.SelectedItem).InstructorId;
                    db.SaveChanges();

                    MessageBox.Show("Updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var course = new DAL.Models.Course
                    {
                        Name = txtName.Text.Trim(),
                        Duration = duration,
                        DepartmentId = ((DepartmentItem)cboDepartment.SelectedItem).DepartmentId,
                        instructorId = ((InstructorItem)cboInstructor.SelectedItem).InstructorId
                    };
                    db.Courses.Add(course);
                    db.SaveChanges();

                    MessageBox.Show("Added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}