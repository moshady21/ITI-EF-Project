namespace WinFormsApp1.PL.NavigationForms
{
    partial class CourseDialog
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblId, lblName, lblDuration, lblDept, lblInstructor, lblError;
        private TextBox txtId, txtName, txtDuration;
        private ComboBox cboDepartment, cboInstructor;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblDuration = new Label();
            txtDuration = new TextBox();
            lblDept = new Label();
            cboDepartment = new ComboBox();
            lblInstructor = new Label();
            cboInstructor = new ComboBox();
            lblError = new Label();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();

            this.Text = "Course";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            //this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackColor = Color.White;
            this.Load += new System.EventHandler(this.CourseDialog_Load);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // Title
            lblTitle.Text = "Course";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            lblTitle.Location = new System.Drawing.Point(110, 15);
            lblTitle.AutoSize = true;

            // ID
            lblId.Text = "Course ID :";
            lblId.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblId.ForeColor = System.Drawing.Color.Black;
            lblId.Location = new System.Drawing.Point(20, 80);
            lblId.AutoSize = true;

            txtId.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtId.Location = new System.Drawing.Point(20, 110);
            txtId.Size = new System.Drawing.Size(395, 32);
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);

            // Name
            lblName.Text = "Name :";
            lblName.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblName.ForeColor = System.Drawing.Color.Black;
            lblName.Location = new System.Drawing.Point(20, 158);
            lblName.AutoSize = true;

            txtName.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtName.Location = new System.Drawing.Point(20, 188);
            txtName.Size = new System.Drawing.Size(700, 32);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Enabled = false;

            // Duration
            lblDuration.Text = "Duration (hours) :";
            lblDuration.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblDuration.ForeColor = System.Drawing.Color.Black;
            lblDuration.Location = new System.Drawing.Point(20, 236);
            lblDuration.AutoSize = true;

            txtDuration.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtDuration.Location = new System.Drawing.Point(20, 266);
            txtDuration.Size = new System.Drawing.Size(700, 32);
            txtDuration.BorderStyle = BorderStyle.FixedSingle;
            txtDuration.Enabled = false;

            // Department
            lblDept.Text = "Department :";
            lblDept.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblDept.ForeColor = System.Drawing.Color.Black;
            lblDept.Location = new System.Drawing.Point(20, 314);
            lblDept.AutoSize = true;

            cboDepartment.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboDepartment.Location = new System.Drawing.Point(20, 344);
            cboDepartment.Size = new System.Drawing.Size(700, 32);
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartment.Enabled = false;
            cboDepartment.SelectedIndexChanged +=
                new System.EventHandler(this.cboDepartment_SelectedIndexChanged);

            // Instructor
            lblInstructor.Text = "Instructor :";
            lblInstructor.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblInstructor.ForeColor = System.Drawing.Color.Black;
            lblInstructor.Location = new System.Drawing.Point(20, 392);
            lblInstructor.AutoSize = true;

            cboInstructor.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboInstructor.Location = new System.Drawing.Point(20, 422);
            cboInstructor.Size = new System.Drawing.Size(700, 400);
            cboInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInstructor.Enabled = false;

            // Error
            lblError.Text = "";
            lblError.Font = new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Italic);
            lblError.ForeColor = System.Drawing.Color.Black;
            lblError.Location = new System.Drawing.Point(20, 470);
            lblError.Size = new System.Drawing.Size(700, 18);
            lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Cancel
            btnCancel.Text = "Cancel";
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            btnCancel.Size = new System.Drawing.Size(110, 38);
            btnCancel.Location = new System.Drawing.Point(195, 492);
            btnCancel.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // Save
            btnSave.Text = "Save";
            btnSave.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            btnSave.Size = new System.Drawing.Size(110, 38);
            btnSave.Location = new System.Drawing.Point(315, 492);
            btnSave.BackColor = System.Drawing.SystemColors.HotTrack;
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle,
                lblId,         txtId,
                lblName,       txtName,
                lblDuration,   txtDuration,
                lblDept,       cboDepartment,
                lblInstructor, cboInstructor,
                lblError,
                btnCancel,     btnSave
            });

            ResumeLayout(false);
            PerformLayout();
        }
    }
}