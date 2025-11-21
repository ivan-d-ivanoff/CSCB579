using System.ComponentModel;
using StudentsCoursesApp;

namespace Project
{
    public partial class Form1 : Form
    {
        private BindingList<Student> students = new BindingList<Student>();
        private int nextStudentId = 1;

        private BindingList<Course> courses = new BindingList<Course>();
        private int nextCourseId = 1;

        private BindingList<Enrollment> enrollments = new BindingList<Enrollment>();


        public Form1()
        {
            InitializeComponent();

            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.DataSource = students;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

            dgvCourses.AutoGenerateColumns = true;
            dgvCourses.DataSource = courses;
            dgvCourses.SelectionChanged += dgvCourses_SelectionChanged;

            dgvEnrollments.AutoGenerateColumns = false;
            dgvEnrollments.Columns.Clear();

            var colStudent = new DataGridViewTextBoxColumn();
            colStudent.HeaderText = "Student";
            colStudent.DataPropertyName = "StudentName";
            colStudent.Name = "colStudentName";
            colStudent.ReadOnly = true;

            var colCourse = new DataGridViewTextBoxColumn();
            colCourse.HeaderText = "Course";
            colCourse.DataPropertyName = "CourseName";
            colCourse.Name = "colCourseName";
            colCourse.ReadOnly = true;

            dgvEnrollments.Columns.Add(colStudent);
            dgvEnrollments.Columns.Add(colCourse);

            dgvEnrollments.DataSource = enrollments;

            cbStudents.DisplayMember = "FullName";
            cbStudents.ValueMember = "Id";
            cbStudents.DataSource = students;

            cbCourses.DisplayMember = "Name";
            cbCourses.ValueMember = "Id";
            cbCourses.DataSource = courses;
        }

        private bool validateFacultyNumberIsDigit()
        {
            int parsedValue;

            if (!int.TryParse(txtFacultyNumber.Text, out parsedValue))
            {
                MessageBox.Show("This is a digits only field.");
                return false;
            }

            return true;
        }

        private bool validateFacultyNumber()
        {
            if (string.IsNullOrEmpty(txtFacultyNumber.Text))
            {
                MessageBox.Show("Faculty Number is required.");
                return false;
            }

            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].FacultyNumber == txtFacultyNumber.Text)
                {
                    MessageBox.Show("Faculty Number is already taken.");
                    return false;
                }
            }

            return true;
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is Student s)
            {
                txtStudentFirstName.Text = s.FirstName;
                txtStudentLastName.Text = s.LastName;
                txtFacultyNumber.Text = s.FacultyNumber;
            }
        }

        private void dgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow?.DataBoundItem is Course c)
            {
                txtCourseName.Text = c.Name;
                txtCourseCredits.Text = c.Credits.ToString();
            }
        }

        private void dgvEnrollments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow?.DataBoundItem is Enrollment en)
            {
                cbStudents.SelectedItem = en.Student;
                cbCourses.SelectedItem = en.Course;
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtStudentLastName.Text))
            {
                MessageBox.Show("First and Last Name are required.");
                return;
            }

            if (!validateFacultyNumber() || !validateFacultyNumberIsDigit())
            {
                return;
            }

            var s = new Student
            {
                Id = nextStudentId++,
                FirstName = txtStudentFirstName.Text.Trim(),
                LastName = txtStudentLastName.Text.Trim(),
                FacultyNumber = txtFacultyNumber.Text.Trim()
            };

            students.Add(s);
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("Enter course name.");
                return;
            }

            if (!txtCourseName.Text.All(char.IsLetter))
            {
                MessageBox.Show("Course Name must contain only characters.");
                return;
            }

            if (!int.TryParse(txtCourseCredits.Text, out int credits))
            {
                MessageBox.Show("Credits must a whole number.");
                return;
            }

            var course = new Course
            {
                Id = nextCourseId++,
                Name = txtCourseName.Text.Trim(),
                Credits = credits
            };

            courses.Add(course);
        }


        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is Student s)
            {
                if (!validateFacultyNumberIsDigit())
                {
                    return;
                }
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].FacultyNumber == txtFacultyNumber.Text)
                    {
                        MessageBox.Show("Faculty Number is already taken.");
                        return;
                    }
                }

                s.FirstName = txtStudentFirstName.Text.Trim();
                s.LastName = txtStudentLastName.Text.Trim();
                s.FacultyNumber = txtFacultyNumber.Text.Trim();

                dgvStudents.Refresh();
            }
        }

        private void btnEditCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow?.DataBoundItem is Course c)
            {
                if (string.IsNullOrWhiteSpace(txtCourseName.Text))
                {
                    MessageBox.Show("Enter course name.");
                    return;
                }

                if (!int.TryParse(txtCourseCredits.Text, out int credits))
                {
                    MessageBox.Show("Credits must be a whole number.");
                    return;
                }

                c.Name = txtCourseName.Text.Trim();
                c.Credits = credits;

                dgvCourses.Refresh();
            }
        }


        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is Student s)
            {
                var affected = enrollments.Where(en => en.Student == s).ToList();

                foreach (var en in affected)
                    enrollments.Remove(en);

                students.Remove(s);
            }
        }

        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow?.DataBoundItem is Course c)
            {
                var affectedEnrollments = enrollments
                    .Where(en => en.Course == c)
                    .ToList();

                string message;

                if (affectedEnrollments.Count == 0)
                {
                    message = $"Are you sure you want to delete course \"{c.Name}\"?\n\nNo students are enrolled.";
                }
                else
                {
                    var studentsList = string.Join(
                        Environment.NewLine,
                        affectedEnrollments
                            .Select(en => $"- {en.Student.FullName} ({en.Student.FacultyNumber})")
                            .Distinct()
                    );

                    message =
                        $"The following students will be dropped from \"{c.Name}\":\n\n" +
                        studentsList +
                        "\n\nDo you want to continue?";
                }

                var result = MessageBox.Show(
                    message,
                    "Delete course",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                foreach (var en in affectedEnrollments)
                    enrollments.Remove(en);

                courses.Remove(c);
            }
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (cbStudents.SelectedItem is not Student selectedStudent)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            if (cbCourses.SelectedItem is not Course selectedCourse)
            {
                MessageBox.Show("Select a course first.");
                return;
            }

            bool alreadyEnrolled = enrollments.Any(en =>
                en.Student == selectedStudent && en.Course == selectedCourse);

            if (alreadyEnrolled)
            {
                MessageBox.Show("This student is already enrolled in that course.");
                return;
            }

            var enrollment = new Enrollment
            {
                Student = selectedStudent,
                Course = selectedCourse
            };

            enrollments.Add(enrollment);
        }

        private void btnDropEnrollment_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow?.DataBoundItem is Enrollment en)
            {
                var result = MessageBox.Show(
                    $"Drop {en.StudentName} from \"{en.CourseName}\"?",
                    "Drop enrollment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);


                if (result == DialogResult.Yes)
                {
                    enrollments.Remove(en);
                }
            }
            else
            {
                MessageBox.Show("Select an enrollment to drop.");
            }
        }
    }
}