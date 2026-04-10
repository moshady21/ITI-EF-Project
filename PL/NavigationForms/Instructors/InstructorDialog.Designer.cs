namespace WinFormsApp1.PL.NavigationForms.Instructors
{
    partial class InstructorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblFirstName, lblLastName, lblPhone, lblDept, lblError;
        private TextBox txtId, txtFirstName, txtLastName, txtPhone;
        private ComboBox cboDepartment;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblId = new Label();
            txtId = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblDept = new Label();
            cboDepartment = new ComboBox();
            lblError = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblId.ForeColor = Color.Black;
            lblId.Location = new Point(34, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(155, 30);
            lblId.TabIndex = 1;
            lblId.Text = "Instructor ID :";
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 13F);
            txtId.Location = new Point(34, 60);
            txtId.Name = "txtId";
            txtId.Size = new Size(696, 36);
            txtId.TabIndex = 2;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblFirstName.ForeColor = Color.Black;
            lblFirstName.Location = new Point(34, 108);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(138, 30);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name :";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 13F);
            txtFirstName.Location = new Point(34, 138);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(696, 36);
            txtFirstName.TabIndex = 4;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblLastName.ForeColor = Color.Black;
            lblLastName.Location = new Point(34, 186);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(135, 30);
            lblLastName.TabIndex = 5;
            lblLastName.Text = "Last Name :";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 13F);
            txtLastName.Location = new Point(34, 216);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(696, 36);
            txtLastName.TabIndex = 6;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblPhone.ForeColor = Color.Black;
            lblPhone.Location = new Point(34, 264);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(89, 30);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Phone :";
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 13F);
            txtPhone.Location = new Point(34, 294);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(696, 36);
            txtPhone.TabIndex = 8;
            // 
            // lblDept
            // 
            lblDept.AutoSize = true;
            lblDept.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblDept.ForeColor = Color.Black;
            lblDept.Location = new Point(34, 342);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(148, 30);
            lblDept.TabIndex = 9;
            lblDept.Text = "Department :";
            // 
            // cboDepartment
            // 
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartment.Font = new Font("Segoe UI", 13F);
            cboDepartment.Location = new Point(34, 372);
            cboDepartment.Name = "cboDepartment";
            cboDepartment.Size = new Size(696, 38);
            cboDepartment.TabIndex = 10;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(34, 416);
            lblError.Name = "lblError";
            lblError.Size = new Size(395, 18);
            lblError.TabIndex = 11;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.HotTrack;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(329, 438);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(240, 240, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic);
            btnCancel.ForeColor = Color.FromArgb(80, 80, 80);
            btnCancel.Location = new Point(209, 438);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // InstructorDialog
            // 
            AcceptButton = btnSave;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(796, 496);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblDept);
            Controls.Add(cboDepartment);
            Controls.Add(lblError);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InstructorDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Instructor";
            Load += InstructorDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}