namespace WinFormsApp1.PL.NavigationForms
{
    partial class StudentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblFirstName, lblLastName, lblPhone, lblError;
        private TextBox txtId, txtFirstName, txtLastName, txtPhone;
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
            lblId.Location = new Point(21, 57);
            lblId.Name = "lblId";
            lblId.Size = new Size(133, 30);
            lblId.TabIndex = 1;
            lblId.Text = "Student ID :";
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 13F);
            txtId.Location = new Point(21, 87);
            txtId.Name = "txtId";
            txtId.Size = new Size(692, 36);
            txtId.TabIndex = 2;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblFirstName.ForeColor = Color.Black;
            lblFirstName.Location = new Point(21, 135);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(138, 30);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name :";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 13F);
            txtFirstName.Location = new Point(21, 165);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(692, 36);
            txtFirstName.TabIndex = 4;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblLastName.ForeColor = Color.Black;
            lblLastName.Location = new Point(21, 213);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(135, 30);
            lblLastName.TabIndex = 5;
            lblLastName.Text = "Last Name :";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 13F);
            txtLastName.Location = new Point(21, 243);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(692, 36);
            txtLastName.TabIndex = 6;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblPhone.ForeColor = Color.Black;
            lblPhone.Location = new Point(21, 291);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(89, 30);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Phone :";
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 13F);
            txtPhone.Location = new Point(21, 321);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(692, 36);
            txtPhone.TabIndex = 8;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(21, 363);
            lblError.Name = "lblError";
            lblError.Size = new Size(395, 18);
            lblError.TabIndex = 9;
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
            btnSave.Location = new Point(379, 402);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 39);
            btnSave.TabIndex = 11;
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
            btnCancel.Location = new Point(223, 402);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 39);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // StudentDialog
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
            Controls.Add(lblError);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Student";
            Load += StudentDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}