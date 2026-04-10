namespace WinFormsApp1.PL
{
    partial class dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblStudentsCount = new Label();
            lblInstructorsCount = new Label();
            lblCoursesCount = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            button6 = new Button();
            label6 = new Label();
            button7 = new Button();
            button8 = new Button();
            SuspendLayout();
            // 
            // lblStudentsCount
            // 
            lblStudentsCount.AutoSize = true;
            lblStudentsCount.Font = new Font("Book Antiqua", 12F, FontStyle.Bold | FontStyle.Italic);
            lblStudentsCount.Location = new Point(1137, 238);
            lblStudentsCount.Name = "lblStudentsCount";
            lblStudentsCount.Size = new Size(47, 24);
            lblStudentsCount.TabIndex = 0;
            lblStudentsCount.Text = "stdc";
            // 
            // lblInstructorsCount
            // 
            lblInstructorsCount.AutoSize = true;
            lblInstructorsCount.Font = new Font("Book Antiqua", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInstructorsCount.Location = new Point(1622, 162);
            lblInstructorsCount.Name = "lblInstructorsCount";
            lblInstructorsCount.Size = new Size(57, 24);
            lblInstructorsCount.TabIndex = 1;
            lblInstructorsCount.Text = "insco";
            lblInstructorsCount.Click += lblInstructorsCount_Click;
            // 
            // lblCoursesCount
            // 
            lblCoursesCount.AutoSize = true;
            lblCoursesCount.Font = new Font("Book Antiqua", 12F, FontStyle.Bold | FontStyle.Italic);
            lblCoursesCount.Location = new Point(1565, 253);
            lblCoursesCount.Name = "lblCoursesCount";
            lblCoursesCount.Size = new Size(72, 24);
            lblCoursesCount.TabIndex = 2;
            lblCoursesCount.Text = "cocoun";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.InactiveCaption;
            button1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(172, 95);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(347, 117);
            button1.TabIndex = 4;
            button1.Text = "Students";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.InactiveCaption;
            button2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(172, 251);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(347, 117);
            button2.TabIndex = 5;
            button2.Text = "Instructors";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.InactiveCaption;
            button3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(172, 394);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(347, 117);
            button3.TabIndex = 6;
            button3.Text = "Courses";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.InactiveCaption;
            button4.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(172, 688);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(347, 117);
            button4.TabIndex = 7;
            button4.Text = "Reports";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.IndianRed;
            button5.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button5.Location = new Point(923, 1096);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Size = new Size(275, 117);
            button5.TabIndex = 8;
            button5.Text = "LogOut";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(931, 214);
            label1.Name = "label1";
            label1.Size = new Size(200, 54);
            label1.TabIndex = 9;
            label1.Text = "Students:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(1378, 138);
            label2.Name = "label2";
            label2.Size = new Size(238, 54);
            label2.TabIndex = 10;
            label2.Text = "Instructors:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1378, 229);
            label3.Name = "label3";
            label3.Size = new Size(181, 54);
            label3.TabIndex = 11;
            label3.Text = "Courses:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(931, 126);
            label5.Name = "label5";
            label5.Size = new Size(265, 54);
            label5.TabIndex = 19;
            label5.Text = "Department:";
            // 
            // button6
            // 
            button6.BackColor = SystemColors.InactiveCaption;
            button6.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.Location = new Point(172, 534);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(347, 117);
            button6.TabIndex = 18;
            button6.Text = "Department";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Book Antiqua", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(1202, 150);
            label6.Name = "label6";
            label6.Size = new Size(112, 24);
            label6.TabIndex = 17;
            label6.Text = "DeptCount";
            label6.Click += label6_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.InactiveCaption;
            button7.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.Location = new Point(931, 396);
            button7.Margin = new Padding(3, 4, 3, 4);
            button7.Name = "button7";
            button7.Size = new Size(347, 117);
            button7.TabIndex = 22;
            button7.Text = "Session";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.InactiveCaption;
            button8.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.Location = new Point(1378, 396);
            button8.Margin = new Padding(3, 4, 3, 4);
            button8.Name = "button8";
            button8.Size = new Size(347, 117);
            button8.TabIndex = 26;
            button8.Text = "Attendance";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 1055);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(label5);
            Controls.Add(button6);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblCoursesCount);
            Controls.Add(lblInstructorsCount);
            Controls.Add(lblStudentsCount);
            Margin = new Padding(3, 4, 3, 4);
            Name = "dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ITI System";
            WindowState = FormWindowState.Maximized;
            Load += dashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentsCount;
        private Label lblInstructorsCount;
        private Label lblCoursesCount;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Button button6;
        private Label label6;
        private Button button7;
        private Button button8;
    }
}