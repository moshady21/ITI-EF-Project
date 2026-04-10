using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms.Instructors
{
    public partial class InstructorDialog : Form
    {
        public InstructorDialog()
        {
            InitializeComponent();
        }

        private void InstructorDialog_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            txtFirstName.Enabled = false;
            txtLastName.Enabled = false;
            txtPhone.Enabled = false;
            cboDepartment.Enabled = false;
        }

        public void SetId(int id)
        {
            txtId.Text = id.ToString();
        }

        private void LoadDepartments()
        {
            using var db = new AppDbContext();
            var depts = db.Departments
                .Select(d => new { d.DepartmentId, d.Name })
                .ToList();

            cboDepartment.DataSource = depts;
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text.Trim(), out int id))
            {
                using var db = new AppDbContext();
                var instructor = db.Instructors.Find(id);

                if (instructor != null)
                {
                    txtFirstName.Text = instructor.FirstName;
                    txtLastName.Text = instructor.LastName;
                    txtPhone.Text = instructor.Phone;
                    cboDepartment.SelectedValue = instructor.DepartmentID;
                    txtFirstName.Enabled = true;
                    txtLastName.Enabled = true;
                    txtPhone.Enabled = true;
                    cboDepartment.Enabled = true;
                    lblError.Text = "";
                }
                else
                {
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtPhone.Clear();
                    txtFirstName.Enabled = false;
                    txtLastName.Enabled = false;
                    txtPhone.Enabled = false;
                    cboDepartment.Enabled = false;
                    lblError.Text = $"ID {id} not found!";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                txtFirstName.Clear();
                txtLastName.Clear();
                txtPhone.Clear();
                txtFirstName.Enabled = false;
                txtLastName.Enabled = false;
                txtPhone.Enabled = false;
                cboDepartment.Enabled = false;
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblError.Text = "Enter Instructor ID first!";
                txtId.Focus();
                return;
            }
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                lblError.Text = "ID must be a number!";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                lblError.Text = "First name is required!";
                txtFirstName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblError.Text = "Last name is required!";
                txtLastName.Focus();
                return;
            }

            try
            {
                using var db = new AppDbContext();
                var instructor = db.Instructors.Find(id);

                if (instructor == null)
                {
                    lblError.Text = $"Instructor ID {id} not found!";
                    return;
                }

                instructor.FirstName = txtFirstName.Text.Trim();
                instructor.LastName = txtLastName.Text.Trim();
                instructor.Phone = txtPhone.Text.Trim();
                instructor.DepartmentID = (int)cboDepartment.SelectedValue;
                db.SaveChanges();

                MessageBox.Show("Updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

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