using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.PL.NavigationForms
{
    public class CourseItem
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
    }

    public partial class CourseSessionDialog : Form
    {
        private readonly bool _isEditMode;

        // Add Mode
        public CourseSessionDialog()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        // Edit Mode
        public CourseSessionDialog(int sessionId)
        {
            InitializeComponent();
            _isEditMode = true;
            this.Load += (s, e) => txtId.Text = sessionId.ToString();
        }

        private void CourseSessionDialog_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadInstructors();

            if (_isEditMode)
            {
                //lblTitle.Text = "Edit Session";
                this.Text = "Edit Session";
                txtId.Enabled = true;
                txtId.ReadOnly = true;
                SetFieldsEnabled(false);
            }
            else
            {
                //lblTitle.Text = "Add Session";
                this.Text = "Add Session";
                lblId.Visible = false;
                txtId.Visible = false;
                SetFieldsEnabled(true);
            }
        }

        private void SetFieldsEnabled(bool enabled)
        {
            txtTitle.Enabled = enabled;
            dtpDate.Enabled = enabled;
            cboCourse.Enabled = enabled;
            cboInstructor.Enabled = enabled;
        }

        private void LoadCourses()
        {
            using var db = new AppDbContext();
            var courses = db.Courses
                .Select(c => new CourseItem
                {
                    CourseId = c.CourseId,
                    Name = c.Name
                }).ToList();

            cboCourse.DataSource = courses;
            cboCourse.DisplayMember = "Name";
            cboCourse.ValueMember = "CourseId";
        }

        private void LoadInstructors()
        {
            using var db = new AppDbContext();
            var instructors = db.Instructors
                .Select(i => new InstructorItem
                {
                    InstructorId = i.InstructorId,
                    FullName = i.FirstName + " " + i.LastName
                }).ToList();

            cboInstructor.DataSource = instructors;
            cboInstructor.DisplayMember = "FullName";
            cboInstructor.ValueMember = "InstructorId";
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (!_isEditMode) return;

            if (int.TryParse(txtId.Text.Trim(), out int id))
            {
                using var db = new AppDbContext();
                var session = db.CourseSessions.Find(id);

                if (session != null)
                {
                    txtTitle.Text = session.Title;
                    dtpDate.Value = session.dateTime;

                    foreach (CourseItem item in cboCourse.Items)
                    {
                        if (item.CourseId == session.CourseId)
                        {
                            cboCourse.SelectedItem = item;
                            break;
                        }
                    }

                    foreach (InstructorItem item in cboInstructor.Items)
                    {
                        if (item.InstructorId == session.InstructorId)
                        {
                            cboInstructor.SelectedItem = item;
                            break;
                        }
                    }

                    SetFieldsEnabled(true);
                    lblError.Text = "";
                }
                else
                {
                    txtTitle.Clear();
                    SetFieldsEnabled(false);
                    lblError.Text = $"ID {id} not found!";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                txtTitle.Clear();
                SetFieldsEnabled(false);
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblError.Text = "Title is required!";
                txtTitle.Focus();
                return;
            }
            if (cboCourse.SelectedItem == null)
            {
                lblError.Text = "Select a course!";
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
                    if (!int.TryParse(txtId.Text.Trim(), out int id))
                    {
                        lblError.Text = "Invalid ID!";
                        return;
                    }

                    var session = db.CourseSessions.Find(id);
                    if (session == null)
                    {
                        lblError.Text = $"Session ID {id} not found!";
                        return;
                    }

                    session.Title = txtTitle.Text.Trim();
                    session.dateTime = dtpDate.Value;
                    session.CourseId = ((CourseItem)cboCourse.SelectedItem).CourseId;
                    session.InstructorId = ((InstructorItem)cboInstructor.SelectedItem).InstructorId;
                    db.SaveChanges();

                    MessageBox.Show("Updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var session = new CourseSession
                    {
                        Title = txtTitle.Text.Trim(),
                        dateTime = dtpDate.Value,
                        CourseId = ((CourseItem)cboCourse.SelectedItem).CourseId,
                        InstructorId = ((InstructorItem)cboInstructor.SelectedItem).InstructorId
                    };
                    db.CourseSessions.Add(session);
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