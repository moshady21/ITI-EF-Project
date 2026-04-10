using System;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class StudentDialog : Form
    {
        public StudentDialog()
        {
            InitializeComponent();
        }

        private void StudentDialog_Load(object sender, EventArgs e)
        {
            txtFirstName.Enabled = false;
            txtLastName.Enabled = false;
            txtPhone.Enabled = false;
        }
        public void SetId(int id)
        {
            txtId.Text = id.ToString();
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text.Trim(), out int id))
            {
                using var db = new AppDbContext();
                var student = db.Students.Find(id);

                if (student != null)
                {
                    // ✅ ملي الحقول تلقائياً وفعّلها
                    txtFirstName.Text = student.FirstName;
                    txtLastName.Text = student.LastName;
                    txtPhone.Text = student.Phone;
                    txtFirstName.Enabled = true;
                    txtLastName.Enabled = true;
                    txtPhone.Enabled = true;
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
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblError.Text = "Enter Student ID first!";
                txtId.Focus();
                return;
            }
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                lblError.Text = "ID must be a number!";
                txtId.Focus();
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
                var student = db.Students.Find(id);

                if (student == null)
                {
                    lblError.Text = $"Student with ID {id} not found!";
                    return;
                }

                student.FirstName = txtFirstName.Text.Trim();
                student.LastName = txtLastName.Text.Trim();
                student.Phone = txtPhone.Text.Trim();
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