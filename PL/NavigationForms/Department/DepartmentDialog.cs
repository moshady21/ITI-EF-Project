using System;
using System.Windows.Forms;
using WinFormsApp1.DAL.Context;

namespace WinFormsApp1.PL.NavigationForms
{
    public partial class DepartmentDialog : Form
    {
        public DepartmentDialog()
        {
            InitializeComponent();
        }

        private void DepartmentDialog_Load(object sender, EventArgs e)
        {
            txtName.Enabled = false;
            txtLocation.Enabled = false;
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
                var dept = db.Departments.Find(id);

                if (dept != null)
                {
                    txtName.Text = dept.Name;
                    txtLocation.Text = dept.Location;
                    txtName.Enabled = true;
                    txtLocation.Enabled = true;
                    lblError.Text = "";
                }
                else
                {
                    txtName.Clear();
                    txtLocation.Clear();
                    txtName.Enabled = false;
                    txtLocation.Enabled = false;
                    lblError.Text = $"ID {id} not found!";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                txtName.Clear();
                txtLocation.Clear();
                txtName.Enabled = false;
                txtLocation.Enabled = false;
                lblError.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblError.Text = "Enter Department ID first!";
                txtId.Focus();
                return;
            }
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                lblError.Text = "ID must be a number!";
                txtId.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblError.Text = "Name is required!";
                txtName.Focus();
                return;
            }

            try
            {
                using var db = new AppDbContext();
                var dept = db.Departments.Find(id);

                if (dept == null)
                {
                    lblError.Text = $"Department ID {id} not found!";
                    return;
                }

                dept.Name = txtName.Text.Trim();
                dept.Location = txtLocation.Text.Trim();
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