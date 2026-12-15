namespace UchetPoseshchaemosti
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            Number = new DataGridViewTextBoxColumn();
            StudentName = new DataGridViewTextBoxColumn();
            AttendanceStatus = new DataGridViewComboBoxColumn();
            btnAddStudent = new Button();
            btnDeleteStudent = new Button();
            btnSaveAttendance = new Button();
            btnShowAttendance = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(396, 51);
            label1.Name = "label1";
            label1.Size = new Size(181, 15);
            label1.TabIndex = 0;
            label1.Text = "Журнал посещаемости группы";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 103);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 1;
            label2.Text = "Дата:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(207, 100);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 139);
            label3.Name = "label3";
            label3.Size = new Size(200, 15);
            label3.TabIndex = 3;
            label3.Text = "Список студентов и посещаемость";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Number, StudentName, AttendanceStatus });
            dataGridView1.Location = new Point(39, 157);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(854, 302);
            dataGridView1.TabIndex = 4;
            // 
            // Number
            // 
            Number.HeaderText = "№";
            Number.Name = "Number";
            Number.Width = 50;
            // 
            // StudentName
            // 
            StudentName.HeaderText = "ФИО Студента";
            StudentName.Name = "StudentName";
            StudentName.Width = 350;
            // 
            // AttendanceStatus
            // 
            AttendanceStatus.HeaderText = "Статус посещаемости";
            AttendanceStatus.Items.AddRange(new object[] { "Присутствовал", "Отсутствовал", "Опоздал" });
            AttendanceStatus.Name = "AttendanceStatus";
            AttendanceStatus.Width = 200;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(42, 467);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(154, 23);
            btnAddStudent.TabIndex = 5;
            btnAddStudent.Text = "Добавить студента";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnDeleteStudent
            // 
            btnDeleteStudent.Location = new Point(207, 467);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(125, 23);
            btnDeleteStudent.TabIndex = 6;
            btnDeleteStudent.Text = "Удалить студента";
            btnDeleteStudent.UseVisualStyleBackColor = true;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            // 
            // btnSaveAttendance
            // 
            btnSaveAttendance.Location = new Point(338, 467);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new Size(195, 23);
            btnSaveAttendance.TabIndex = 7;
            btnSaveAttendance.Text = "Сохранить посещаемость";
            btnSaveAttendance.UseVisualStyleBackColor = true;
            btnSaveAttendance.Click += btnSaveAttendance_Click;
            // 
            // btnShowAttendance
            // 
            btnShowAttendance.Location = new Point(539, 467);
            btnShowAttendance.Name = "btnShowAttendance";
            btnShowAttendance.Size = new Size(161, 23);
            btnShowAttendance.TabIndex = 8;
            btnShowAttendance.Text = "Показать посещаемость";
            btnShowAttendance.UseVisualStyleBackColor = true;
            btnShowAttendance.Click += btnShowAttendance_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(btnShowAttendance);
            Controls.Add(btnSaveAttendance);
            Controls.Add(btnDeleteStudent);
            Controls.Add(btnAddStudent);
            Controls.Add(dataGridView1);
            Controls.Add(label3);
            Controls.Add(dateTimePicker1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет посещаемости группы";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private Label label3;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewTextBoxColumn StudentName;
        private DataGridViewComboBoxColumn AttendanceStatus;
        private Button btnAddStudent;
        private Button btnDeleteStudent;
        private Button btnSaveAttendance;
        private Button btnShowAttendance;
    }
}
