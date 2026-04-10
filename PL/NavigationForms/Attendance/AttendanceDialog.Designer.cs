namespace WinFormsApp1.PL.NavigationForms
{
    partial class AttendanceDialog
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblId, lblSession, lblStudent, lblGrade, lblNotes, lblError;
        private TextBox txtId, txtNotes;
        private ComboBox cboSession, cboStudent;
        private NumericUpDown nudGrade;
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
            lblSession = new Label();
            cboSession = new ComboBox();
            lblStudent = new Label();
            cboStudent = new ComboBox();
            lblGrade = new Label();
            nudGrade = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblError = new Label();
            btnSave = new Button();
            btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)nudGrade).BeginInit();
            SuspendLayout();

            this.Text = "Attendance";
            this.Size = new System.Drawing.Size(800, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            //this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackColor = Color.White;
            this.Load += new System.EventHandler(this.AttendanceDialog_Load);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // Title
            lblTitle.Text = "Attendance";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            lblTitle.Location = new System.Drawing.Point(110, 15);
            lblTitle.AutoSize = true;

            // ID
            lblId.Text = "Attendance ID :";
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

            // Session
            lblSession.Text = "Session :";
            lblSession.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblSession.ForeColor = System.Drawing.Color.Black;
            lblSession.Location = new System.Drawing.Point(20, 158);
            lblSession.AutoSize = true;

            cboSession.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboSession.Location = new System.Drawing.Point(20, 188);
            cboSession.Size = new System.Drawing.Size(700, 32);
            cboSession.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSession.Enabled = false;

            // Student
            lblStudent.Text = "Student :";
            lblStudent.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblStudent.ForeColor = System.Drawing.Color.Black;
            lblStudent.Location = new System.Drawing.Point(20, 236);
            lblStudent.AutoSize = true;

            cboStudent.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboStudent.Location = new System.Drawing.Point(20, 266);
            cboStudent.Size = new System.Drawing.Size(700, 32);
            cboStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStudent.Enabled = false;

            // Grade
            lblGrade.Text = "Grade :";
            lblGrade.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblGrade.ForeColor = System.Drawing.Color.Black;
            lblGrade.Location = new System.Drawing.Point(20, 314);
            lblGrade.AutoSize = true;

            nudGrade.Font = new System.Drawing.Font("Segoe UI", 13F);
            nudGrade.Location = new System.Drawing.Point(20, 344);
            nudGrade.Size = new System.Drawing.Size(700, 32);
            nudGrade.Minimum = 0;
            nudGrade.Maximum = 100;
            nudGrade.Value = 0;
            nudGrade.Enabled = false;

            // Notes
            lblNotes.Text = "Notes :";
            lblNotes.Font = new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblNotes.ForeColor = System.Drawing.Color.Black;
            lblNotes.Location = new System.Drawing.Point(20, 392);
            lblNotes.AutoSize = true;

            txtNotes.Font = new System.Drawing.Font("Segoe UI", 13F);
            txtNotes.Location = new System.Drawing.Point(20, 422);
            txtNotes.Size = new System.Drawing.Size(700, 32);
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Enabled = false;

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
                lblId,      txtId,
                lblSession, cboSession,
                lblStudent, cboStudent,
                lblGrade,   nudGrade,
                lblNotes,   txtNotes,
                lblError,
                btnCancel,  btnSave
            });

            ((System.ComponentModel.ISupportInitialize)nudGrade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}