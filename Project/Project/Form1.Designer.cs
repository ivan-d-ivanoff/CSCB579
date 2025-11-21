namespace Project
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
            tabControl1 = new TabControl();
            Students = new TabPage();
            txtFacultyNumber = new TextBox();
            txtStudentFirstName = new TextBox();
            txtStudentLastName = new TextBox();
            btnDeleteStudent = new Button();
            btnEditStudent = new Button();
            btnAddStudent = new Button();
            facultyNumberLabel = new Label();
            lastNameLabel = new Label();
            firstNameLabel = new Label();
            dgvStudents = new DataGridView();
            Courses = new TabPage();
            txtCourseCredits = new TextBox();
            txtCourseName = new TextBox();
            btnDeleteCourse = new Button();
            btnEditCourse = new Button();
            btnAddCourse = new Button();
            courseCreditLabel = new Label();
            courseNameLabel = new Label();
            dgvCourses = new DataGridView();
            Enroll = new TabPage();
            btnDrop = new Button();
            dgvEnrollments = new DataGridView();
            btnEnroll = new Button();
            label2 = new Label();
            label1 = new Label();
            cbCourses = new ComboBox();
            cbStudents = new ComboBox();
            tabControl1.SuspendLayout();
            Students.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            Courses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            Enroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Students);
            tabControl1.Controls.Add(Courses);
            tabControl1.Controls.Add(Enroll);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // Students
            // 
            Students.Controls.Add(txtFacultyNumber);
            Students.Controls.Add(txtStudentFirstName);
            Students.Controls.Add(txtStudentLastName);
            Students.Controls.Add(btnDeleteStudent);
            Students.Controls.Add(btnEditStudent);
            Students.Controls.Add(btnAddStudent);
            Students.Controls.Add(facultyNumberLabel);
            Students.Controls.Add(lastNameLabel);
            Students.Controls.Add(firstNameLabel);
            Students.Controls.Add(dgvStudents);
            Students.Location = new Point(4, 24);
            Students.Name = "Students";
            Students.Padding = new Padding(3);
            Students.Size = new Size(792, 422);
            Students.TabIndex = 0;
            Students.Text = "Students";
            Students.UseVisualStyleBackColor = true;
            // 
            // txtFacultyNumber
            // 
            txtFacultyNumber.Location = new Point(229, 247);
            txtFacultyNumber.Name = "txtFacultyNumber";
            txtFacultyNumber.Size = new Size(100, 23);
            txtFacultyNumber.TabIndex = 9;
            // 
            // txtStudentFirstName
            // 
            txtStudentFirstName.Location = new Point(19, 247);
            txtStudentFirstName.Name = "txtStudentFirstName";
            txtStudentFirstName.Size = new Size(100, 23);
            txtStudentFirstName.TabIndex = 8;
            // 
            // txtStudentLastName
            // 
            txtStudentLastName.Location = new Point(123, 247);
            txtStudentLastName.Name = "txtStudentLastName";
            txtStudentLastName.Size = new Size(100, 23);
            txtStudentLastName.TabIndex = 7;
            // 
            // btnDeleteStudent
            // 
            btnDeleteStudent.Location = new Point(232, 292);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(75, 23);
            btnDeleteStudent.TabIndex = 6;
            btnDeleteStudent.Text = "Delete";
            btnDeleteStudent.UseVisualStyleBackColor = true;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            // 
            // btnEditStudent
            // 
            btnEditStudent.Location = new Point(123, 292);
            btnEditStudent.Name = "btnEditStudent";
            btnEditStudent.Size = new Size(75, 23);
            btnEditStudent.TabIndex = 5;
            btnEditStudent.Text = "Edit";
            btnEditStudent.UseVisualStyleBackColor = true;
            btnEditStudent.Click += btnEditStudent_Click;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(19, 292);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(75, 23);
            btnAddStudent.TabIndex = 4;
            btnAddStudent.Text = "Add";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // facultyNumberLabel
            // 
            facultyNumberLabel.AutoSize = true;
            facultyNumberLabel.Location = new Point(229, 229);
            facultyNumberLabel.Name = "facultyNumberLabel";
            facultyNumberLabel.Size = new Size(92, 15);
            facultyNumberLabel.TabIndex = 3;
            facultyNumberLabel.Text = "Faculty Number";
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(123, 229);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(63, 15);
            lastNameLabel.TabIndex = 2;
            lastNameLabel.Text = "Last Name";
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(19, 229);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(64, 15);
            firstNameLabel.TabIndex = 1;
            firstNameLabel.Text = "First Name";
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Dock = DockStyle.Top;
            dgvStudents.Location = new Point(3, 3);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(786, 200);
            dgvStudents.TabIndex = 0;
            // 
            // Courses
            // 
            Courses.Controls.Add(txtCourseCredits);
            Courses.Controls.Add(txtCourseName);
            Courses.Controls.Add(btnDeleteCourse);
            Courses.Controls.Add(btnEditCourse);
            Courses.Controls.Add(btnAddCourse);
            Courses.Controls.Add(courseCreditLabel);
            Courses.Controls.Add(courseNameLabel);
            Courses.Controls.Add(dgvCourses);
            Courses.Location = new Point(4, 24);
            Courses.Name = "Courses";
            Courses.Padding = new Padding(3);
            Courses.Size = new Size(792, 422);
            Courses.TabIndex = 1;
            Courses.Text = "Courses";
            Courses.UseVisualStyleBackColor = true;
            // 
            // txtCourseCredits
            // 
            txtCourseCredits.Location = new Point(129, 252);
            txtCourseCredits.Name = "txtCourseCredits";
            txtCourseCredits.Size = new Size(100, 23);
            txtCourseCredits.TabIndex = 7;
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(23, 252);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(100, 23);
            txtCourseName.TabIndex = 6;
            // 
            // btnDeleteCourse
            // 
            btnDeleteCourse.Location = new Point(218, 292);
            btnDeleteCourse.Name = "btnDeleteCourse";
            btnDeleteCourse.Size = new Size(75, 23);
            btnDeleteCourse.TabIndex = 5;
            btnDeleteCourse.Text = "Delete";
            btnDeleteCourse.UseVisualStyleBackColor = true;
            btnDeleteCourse.Click += btnDeleteCourse_Click;
            // 
            // btnEditCourse
            // 
            btnEditCourse.Location = new Point(121, 292);
            btnEditCourse.Name = "btnEditCourse";
            btnEditCourse.Size = new Size(75, 23);
            btnEditCourse.TabIndex = 4;
            btnEditCourse.Text = "Edit";
            btnEditCourse.UseVisualStyleBackColor = true;
            btnEditCourse.Click += btnEditCourse_Click;
            // 
            // btnAddCourse
            // 
            btnAddCourse.Location = new Point(25, 292);
            btnAddCourse.Name = "btnAddCourse";
            btnAddCourse.Size = new Size(75, 23);
            btnAddCourse.TabIndex = 3;
            btnAddCourse.Text = "Add";
            btnAddCourse.UseVisualStyleBackColor = true;
            btnAddCourse.Click += btnAddCourse_Click;
            // 
            // courseCreditLabel
            // 
            courseCreditLabel.AutoSize = true;
            courseCreditLabel.Location = new Point(129, 234);
            courseCreditLabel.Name = "courseCreditLabel";
            courseCreditLabel.Size = new Size(86, 15);
            courseCreditLabel.TabIndex = 2;
            courseCreditLabel.Text = "Credit Amount";
            // 
            // courseNameLabel
            // 
            courseNameLabel.AutoSize = true;
            courseNameLabel.Location = new Point(25, 234);
            courseNameLabel.Name = "courseNameLabel";
            courseNameLabel.Size = new Size(39, 15);
            courseNameLabel.TabIndex = 1;
            courseNameLabel.Text = "Name";
            // 
            // dgvCourses
            // 
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Dock = DockStyle.Top;
            dgvCourses.Location = new Point(3, 3);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.Size = new Size(786, 200);
            dgvCourses.TabIndex = 0;
            // 
            // Enroll
            // 
            Enroll.Controls.Add(btnDrop);
            Enroll.Controls.Add(dgvEnrollments);
            Enroll.Controls.Add(btnEnroll);
            Enroll.Controls.Add(label2);
            Enroll.Controls.Add(label1);
            Enroll.Controls.Add(cbCourses);
            Enroll.Controls.Add(cbStudents);
            Enroll.Location = new Point(4, 24);
            Enroll.Name = "Enroll";
            Enroll.Size = new Size(792, 422);
            Enroll.TabIndex = 2;
            Enroll.Text = "Enroll";
            Enroll.UseVisualStyleBackColor = true;
            // 
            // btnDrop
            // 
            btnDrop.Location = new Point(159, 282);
            btnDrop.Name = "btnDrop";
            btnDrop.Size = new Size(75, 23);
            btnDrop.TabIndex = 6;
            btnDrop.Text = "Drop";
            btnDrop.UseVisualStyleBackColor = true;
            btnDrop.Click += btnDropEnrollment_Click;
            // 
            // dgvEnrollments
            // 
            dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollments.Dock = DockStyle.Top;
            dgvEnrollments.Location = new Point(0, 0);
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.Size = new Size(792, 200);
            dgvEnrollments.TabIndex = 5;
            // 
            // btnEnroll
            // 
            btnEnroll.Location = new Point(32, 282);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(75, 23);
            btnEnroll.TabIndex = 4;
            btnEnroll.Text = "Enroll Student";
            btnEnroll.UseVisualStyleBackColor = true;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(159, 235);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 3;
            label2.Text = "Course";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 235);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 2;
            label1.Text = "Student";
            // 
            // cbCourses
            // 
            cbCourses.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCourses.FormattingEnabled = true;
            cbCourses.Location = new Point(159, 253);
            cbCourses.Name = "cbCourses";
            cbCourses.Size = new Size(121, 23);
            cbCourses.TabIndex = 1;
            // 
            // cbStudents
            // 
            cbStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStudents.FormattingEnabled = true;
            cbStudents.Location = new Point(32, 253);
            cbStudents.Name = "cbStudents";
            cbStudents.Size = new Size(121, 23);
            cbStudents.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            Students.ResumeLayout(false);
            Students.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            Courses.ResumeLayout(false);
            Courses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            Enroll.ResumeLayout(false);
            Enroll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Students;
        private TabPage Courses;
        private TabPage Enroll;
        private DataGridView dgvStudents;
        private Label facultyNumberLabel;
        private Label lastNameLabel;
        private Label firstNameLabel;
        private Button btnDeleteStudent;
        private Button btnEditStudent;
        private Button btnAddStudent;
        private Label courseCreditLabel;
        private Label courseNameLabel;
        private DataGridView dgvCourses;
        private Button btnDeleteCourse;
        private Button btnEditCourse;
        private Button btnAddCourse;
        private ComboBox cbCourses;
        private ComboBox cbStudents;
        private DataGridView dgvEnrollments;
        private Button btnEnroll;
        private Label label2;
        private Label label1;
        private TextBox txtFacultyNumber;
        private TextBox txtStudentFirstName;
        private TextBox txtStudentLastName;
        private TextBox txtCourseCredits;
        private TextBox txtCourseName;
        private Button btnDrop;
    }
}
