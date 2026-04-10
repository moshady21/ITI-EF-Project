namespace WinFormsApp1.PL.NavigationForms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblStudentsVal, lblSessionsVal, lblAvgVal, lblAttendVal;
        private DataGridView dgvTopStudents, dgvCourses, dgvAttendance;
        private BindingSource topStudentsBindingSource, coursesBindingSource, attendanceBindingSource;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            topStudentsBindingSource = new BindingSource(components);
            coursesBindingSource = new BindingSource(components);
            attendanceBindingSource = new BindingSource(components);
            lblStat0 = new Label();
            lblStudentsVal = new Label();
            lblStat1 = new Label();
            lblSessionsVal = new Label();
            lblStat2 = new Label();
            lblAvgVal = new Label();
            lblStat3 = new Label();
            lblAttendVal = new Label();
            dgvTopStudents = new DataGridView();
            dgvCourses = new DataGridView();
            dgvAttendance = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)topStudentsBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)coursesBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)attendanceBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            SuspendLayout();
            // 
            // lblStat0
            // 
            lblStat0.AutoSize = true;
            lblStat0.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblStat0.ForeColor = Color.Black;
            lblStat0.Location = new Point(12, 32);
            lblStat0.Name = "lblStat0";
            lblStat0.Size = new Size(161, 30);
            lblStat0.TabIndex = 2;
            lblStat0.Text = "Total Students";
            // 
            // lblStudentsVal
            // 
            lblStudentsVal.AutoSize = true;
            lblStudentsVal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblStudentsVal.ForeColor = Color.Black;
            lblStudentsVal.Location = new Point(175, 20);
            lblStudentsVal.Name = "lblStudentsVal";
            lblStudentsVal.Size = new Size(65, 46);
            lblStudentsVal.TabIndex = 3;
            lblStudentsVal.Text = ": ...";
            // 
            // lblStat1
            // 
            lblStat1.AutoSize = true;
            lblStat1.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblStat1.ForeColor = Color.Black;
            lblStat1.Location = new Point(340, 32);
            lblStat1.Name = "lblStat1";
            lblStat1.Size = new Size(159, 30);
            lblStat1.TabIndex = 4;
            lblStat1.Text = "Total Sessions";
            // 
            // lblSessionsVal
            // 
            lblSessionsVal.AutoSize = true;
            lblSessionsVal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblSessionsVal.ForeColor = Color.Black;
            lblSessionsVal.Location = new Point(496, 20);
            lblSessionsVal.Name = "lblSessionsVal";
            lblSessionsVal.Size = new Size(65, 46);
            lblSessionsVal.TabIndex = 5;
            lblSessionsVal.Text = ": ...";
            // 
            // lblStat2
            // 
            lblStat2.AutoSize = true;
            lblStat2.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblStat2.ForeColor = Color.Black;
            lblStat2.Location = new Point(619, 37);
            lblStat2.Name = "lblStat2";
            lblStat2.Size = new Size(121, 30);
            lblStat2.TabIndex = 6;
            lblStat2.Text = "Avg Grade";
            // 
            // lblAvgVal
            // 
            lblAvgVal.AutoSize = true;
            lblAvgVal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblAvgVal.ForeColor = Color.Black;
            lblAvgVal.Location = new Point(757, 25);
            lblAvgVal.Name = "lblAvgVal";
            lblAvgVal.Size = new Size(65, 46);
            lblAvgVal.TabIndex = 7;
            lblAvgVal.Text = ": ...";
            // 
            // lblStat3
            // 
            lblStat3.AutoSize = true;
            lblStat3.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
            lblStat3.ForeColor = Color.Black;
            lblStat3.Location = new Point(873, 37);
            lblStat3.Name = "lblStat3";
            lblStat3.Size = new Size(138, 30);
            lblStat3.TabIndex = 8;
            lblStat3.Text = "Attendances";
            // 
            // lblAttendVal
            // 
            lblAttendVal.AutoSize = true;
            lblAttendVal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblAttendVal.ForeColor = Color.Black;
            lblAttendVal.Location = new Point(1017, 32);
            lblAttendVal.Name = "lblAttendVal";
            lblAttendVal.Size = new Size(65, 46);
            lblAttendVal.TabIndex = 9;
            lblAttendVal.Text = ": ...";
            lblAttendVal.Click += lblAttendVal_Click;
            // 
            // dgvTopStudents
            // 
            dgvTopStudents.AutoGenerateColumns = false;
            dgvTopStudents.ColumnHeadersHeight = 29;
            dgvTopStudents.DataSource = topStudentsBindingSource;
            dgvTopStudents.Location = new Point(12, 162);
            dgvTopStudents.Name = "dgvTopStudents";
            dgvTopStudents.RowHeadersWidth = 51;
            dgvTopStudents.Size = new Size(868, 294);
            dgvTopStudents.TabIndex = 12;
            // 
            // dgvCourses
            // 
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.ColumnHeadersHeight = 29;
            dgvCourses.DataSource = coursesBindingSource;
            dgvCourses.Location = new Point(894, 162);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(672, 294);
            dgvCourses.TabIndex = 14;
            // 
            // dgvAttendance
            // 
            dgvAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAttendance.AutoGenerateColumns = false;
            dgvAttendance.ColumnHeadersHeight = 29;
            dgvAttendance.DataSource = attendanceBindingSource;
            dgvAttendance.Location = new Point(12, 490);
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.RowHeadersWidth = 51;
            dgvAttendance.Size = new Size(1554, 226);
            dgvAttendance.TabIndex = 16;
            // 
            // ReportsForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1578, 737);
            Controls.Add(lblStat0);
            Controls.Add(lblStudentsVal);
            Controls.Add(lblStat1);
            Controls.Add(lblSessionsVal);
            Controls.Add(lblStat2);
            Controls.Add(lblAvgVal);
            Controls.Add(lblStat3);
            Controls.Add(lblAttendVal);
            Controls.Add(dgvTopStudents);
            Controls.Add(dgvCourses);
            Controls.Add(dgvAttendance);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            WindowState = FormWindowState.Maximized;
            Load += ReportsForm_Load;
            ((System.ComponentModel.ISupportInitialize)topStudentsBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)coursesBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)attendanceBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // ✅ ApplyGridStyle بدل MakeGrid عشان الـ Designer يقدر يقرأها
        private void ApplyGridStyle(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Cursor = Cursors.Hand;
            dgv.GridColor = System.Drawing.SystemColors.InactiveCaption;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.SystemColors.ActiveCaption;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.SystemColors.Info;

            dgv.RowsDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 11F);
            dgv.RowsDefaultCellStyle.ForeColor =
                System.Drawing.Color.FromArgb(255, 192, 128);
            dgv.RowsDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        private DataGridViewTextBoxColumn MakeCol(string propName, string header)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propName,
                HeaderText = header,
                Name = propName
            };
        }

        private Label lblStat0;
        private Label lblStat1;
        private Label lblStat2;
        private Label lblStat3;
    }
}