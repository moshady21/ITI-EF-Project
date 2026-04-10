namespace WinFormsApp1.PL.NavigationForms
{
    partial class CourseSessionDialog
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblId, lblTitleField, lblDate, lblCourse, lblInstructor, lblError;
        private TextBox txtId, txtTitle;
        private DateTimePicker dtpDate;
        private ComboBox cboCourse, cboInstructor;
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
            lblTitleField = new Label();
            txtTitle = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblCourse = new Label();
            cboCourse = new ComboBox();
            lblInstructor = new Label();
            cboInstructor = new ComboBox();
            lblError = new Label();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();

            this.Text = "Session";
            this.Size = new System.Drawing.Size(800, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            //this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackColor = Color.White;
            this.Load += new System.EventHandler(this.CourseSessionDialog_Load);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // Title
            lblTitle.Text = "Session";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            lblTitle.Location = new System.Drawing.Point(130, 15);
            lblTitle.AutoSize = true;

            // ID
            lblId.Text = "Session ID :";
            lblId.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblId.ForeColor = System.Drawing.Color.Black;
            lblId.Location = new System.Drawing.Point(20, 80);
            lblId.AutoSize = true;

            txtId.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtId.Location = new System.Drawing.Point(20, 110);
            txtId.Size = new System.Drawing.Size(700, 32);
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);

            // Title Field
            lblTitleField.Text = "Title :";
            lblTitleField.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblTitleField.ForeColor = System.Drawing.Color.Black;
            lblTitleField.Location = new System.Drawing.Point(20, 158);
            lblTitleField.AutoSize = true;

            txtTitle.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtTitle.Location = new System.Drawing.Point(20, 188);
            txtTitle.Size = new System.Drawing.Size(700, 32);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Enabled = false;

            // Date
            lblDate.Text = "Date :";
            lblDate.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblDate.ForeColor = System.Drawing.Color.Black;
            lblDate.Location = new System.Drawing.Point(20, 236);
            lblDate.AutoSize = true;

            dtpDate.Font = new System.Drawing.Font("Segoe UI", 13F);
            dtpDate.Location = new System.Drawing.Point(20, 266);
            dtpDate.Size = new System.Drawing.Size(700, 32);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Enabled = false;

            // Course
            lblCourse.Text = "Course :";
            lblCourse.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblCourse.ForeColor = System.Drawing.Color.Black;
            lblCourse.Location = new System.Drawing.Point(20, 314);
            lblCourse.AutoSize = true;

            cboCourse.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboCourse.Location = new System.Drawing.Point(20, 344);
            cboCourse.Size = new System.Drawing.Size(700, 32);
            cboCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCourse.Enabled = false;

            // Instructor
            lblInstructor.Text = "Instructor :";
            lblInstructor.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblInstructor.ForeColor = System.Drawing.Color.Black;
            lblInstructor.Location = new System.Drawing.Point(20, 392);
            lblInstructor.AutoSize = true;

            cboInstructor.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboInstructor.Location = new System.Drawing.Point(20, 422);
            cboInstructor.Size = new System.Drawing.Size(700, 32);
            cboInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInstructor.Enabled = false;

            // Error
            lblError.Text = "";
            lblError.Font = new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Italic);
            lblError.ForeColor = System.Drawing.Color.Black;
            lblError.Location = new System.Drawing.Point(20, 470);
            lblError.Size = new System.Drawing.Size(395, 18);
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
                lblTitleField, txtTitle,
                lblDate,       dtpDate,
                lblCourse,     cboCourse,
                lblInstructor, cboInstructor,
                lblError,
                btnCancel,     btnSave
            });

            ResumeLayout(false);
            PerformLayout();
        }
    }
}