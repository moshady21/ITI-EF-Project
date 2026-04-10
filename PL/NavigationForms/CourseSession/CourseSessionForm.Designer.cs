namespace WinFormsApp1.PL.NavigationForms
{
    partial class CourseSessionForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridView1;
        private BindingSource sessionBindingSource;
        private Button btnAdd, btnEdit, btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            sessionBindingSource = new BindingSource(components);
            dataGridView1 = new DataGridView();
            courseSessionBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)sessionBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)courseSessionBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.ActiveBorder;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.Info;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Cursor = Cursors.Hand;
            dataGridView1.DataSource = sessionBindingSource;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = SystemColors.InactiveCaption;
            dataGridView1.Location = new Point(12, 141);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(255, 192, 128);
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1060, 449);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // courseSessionBindingSource
            // 
            courseSessionBindingSource.DataSource = typeof(DAL.Models.CourseSession);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(322, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(123, 51);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(462, 50);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(123, 51);
            btnEdit.TabIndex = 3;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(600, 50);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 51);
            btnDelete.TabIndex = 4;
            btnDelete.Click += btnDelete_Click;
            // 
            // CourseSessionForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1084, 611);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(dataGridView1);
            Name = "CourseSessionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Course Sessions";
            Load += CourseSessionForm_Load;
            ((System.ComponentModel.ISupportInitialize)sessionBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)courseSessionBindingSource).EndInit();
            ResumeLayout(false);
        }

        private Button MakeBtn(string text,
            System.Drawing.Color bg, System.Drawing.Color fg)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            btn.Size = new System.Drawing.Size(90, 36);
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private DataGridViewTextBoxColumn MakeCol(string prop, string header)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header,
                Name = prop
            };
        }
        private BindingSource courseSessionBindingSource;
    }
}