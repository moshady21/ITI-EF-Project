using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.PL.NavigationForms
{
    public class SessionItem
    {
        public int CourseSessionId { get; set; }
        public string Title { get; set; }
    }

    public class StudentItem
    {
        public int StudentID { get; set; }
        public string FullName { get; set; }
    }

    public partial class AttendanceDialog : Form
    {
        private readonly bool _isEditMode;

        public AttendanceDialog()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        public AttendanceDialog(int attendanceId)
        {
            InitializeComponent();
            _isEditMode = true;
            this.Load += (s, e) => txtId.Text = attendanceId.ToString();
        }

        private void AttendanceDialog_Load(object sender, EventArgs e)
        {
            LoadSessions();
            LoadStudents();

            if (_isEditMode)
            {
                lblTitle.Text = "Edit Attendance";
                this.Text = "Edit Attendance";
                txtId.Enabled = true;
                txtId.ReadOnly = true;
                SetFieldsEnabled(false);
            }
            else
            {
                lblTitle.Text = "Add Attendance";
                this.Text = "Add Attendance";
                lblId.Visible = false;
                txtId.Visible = false;
                SetFieldsEnabled(true);
            }
        }

        private void SetFieldsEnabled(bool enabled)
        {
            cboSession.Enabled = enabled;
            cboStudent.Enabled = enabled;
            nudGrade.Enabled = enabled;
            txtNotes.Enabled = enabled;
        }

        private void LoadSessions()
        {
            using var db = new AppDbContext();
            var sessions = db.CourseSessions
                .Select(s => new SessionItem
                {
                    CourseSessionId = s.CourseSessionId,
                    Title = s.Title
                }).ToList();

            cboSession.DataSource = sessions;
            cboSession.DisplayMember = "Title";
            cboSession.ValueMember = "CourseSessionId";
        }

        private void LoadStudents()
        {
            using var db = new AppDbContext();
            var students = db.Students
                .Select(s => new StudentItem
                {
                    StudentID = s.StudentID,
                    FullName = s.FirstName + " " + s.LastName
                }).ToList();

            cboStudent.DataSource = students;
            cboStudent.DisplayMember = "FullName";
            cboStudent.ValueMember = "StudentID";
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (!_isEditMode) return;

            if (int.TryParse(txtId.Text.Trim(), out int id))
            {
                using var db = new AppDbContext();
                var att = db.CourseSessionAttendances.Find(id);

                if (att != null)
                {
                    foreach (SessionItem item in cboSession.Items)
                    {
                        if (item.CourseSessionId == att.CourseSessionId)
                        {
                            cboSession.SelectedItem = item;
                            break;
                        }
                    }

                    foreach (StudentItem item in cboStudent.Items)
                    {
                        if (item.StudentID == att.StudentID)
                        {
                            cboStudent.SelectedItem = item;
                            break;
                        }
                    }

                    nudGrade.Value = att.Grade.HasValue
                        ? (decimal)att.Grade.Value : 0;
                    txtNotes.Text = att.Notes ?? "";

                    SetFieldsEnabled(true);
                    lblError.Text = "";
                }
                else
                {
                    SetFieldsEnabled(false);
                    lblError.Text = $"ID {id} not found!";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                SetFieldsEnabled(false);
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboSession.SelectedItem == null)
            {
                lblError.Text = "Select a session!";
                return;
            }
            if (cboStudent.SelectedItem == null)
            {
                lblError.Text = "Select a student!";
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

                    var att = db.CourseSessionAttendances.Find(id);
                    if (att == null)
                    {
                        lblError.Text = $"Attendance ID {id} not found!";
                        return;
                    }

                    att.CourseSessionId = ((SessionItem)cboSession.SelectedItem).CourseSessionId;
                    att.StudentID = ((StudentItem)cboStudent.SelectedItem).StudentID;
                    att.Grade = (int)nudGrade.Value;
                    att.Notes = txtNotes.Text.Trim();
                    db.SaveChanges();

                    MessageBox.Show("Updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var att = new CourseSessionAttendance
                    {
                        CourseSessionId = ((SessionItem)cboSession.SelectedItem).CourseSessionId,
                        StudentID = ((StudentItem)cboStudent.SelectedItem).StudentID,
                        Grade = (int)nudGrade.Value,
                        Notes = txtNotes.Text.Trim()
                    };
                    db.CourseSessionAttendances.Add(att);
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