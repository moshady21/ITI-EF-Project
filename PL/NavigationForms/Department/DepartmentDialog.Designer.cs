namespace WinFormsApp1.PL.NavigationForms
{
    partial class DepartmentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblName, lblLocation, lblError;
        private TextBox txtId, txtName, txtLocation;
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
            lblName = new Label();
            txtName = new TextBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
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
            lblId.Location = new Point(20, 80);
            lblId.Name = "lblId";
            lblId.Size = new Size(178, 30);
            lblId.TabIndex = 1;
            lblId.Text = "Department ID :";
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 13F);
            txtId.Location = new Point(20, 110);
            txtId.Name = "txtId";
            txtId.Size = new Size(668, 36);
            txtId.TabIndex = 2;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(20, 158);
            lblName.Name = "lblName";
            lblName.Size = new Size(87, 30);
            lblName.TabIndex = 3;
            lblName.Text = "Name :";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 13F);
            txtName.Location = new Point(20, 188);
            txtName.Name = "txtName";
            txtName.Size = new Size(668, 36);
            txtName.TabIndex = 4;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblLocation.ForeColor = Color.Black;
            lblLocation.Location = new Point(20, 236);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(113, 30);
            lblLocation.TabIndex = 5;
            lblLocation.Text = "Location :";
            // 
            // txtLocation
            // 
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Font = new Font("Segoe UI", 13F);
            txtLocation.Location = new Point(20, 266);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(668, 36);
            txtLocation.TabIndex = 6;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 314);
            lblError.Name = "lblError";
            lblError.Size = new Size(395, 18);
            lblError.TabIndex = 7;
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
            btnSave.Location = new Point(315, 336);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 9;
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
            btnCancel.Location = new Point(195, 336);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // DepartmentDialog
            // 
            AcceptButton = btnSave;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(776, 463);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(lblError);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DepartmentDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Department";
            Load += DepartmentDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}