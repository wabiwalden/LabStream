using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LabStream
{
    // Challenge Exercise: writes a registration text file named after the student number
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string studentNo = txtStudentNo.Text.Trim();

            // Every field must be filled in
            if (studentNo.Length == 0 ||
                txtLastName.Text.Trim().Length == 0 ||
                txtFirstName.Text.Trim().Length == 0 ||
                txtMI.Text.Trim().Length == 0 ||
                txtAge.Text.Trim().Length == 0 ||
                txtContactNo.Text.Trim().Length == 0 ||
                cboProgram.SelectedIndex < 0 ||
                cboGender.SelectedIndex < 0)
            {
                MessageBox.Show("Please complete all the fields.", "FrmRegistration",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // The student number becomes the file name, so it must be digits only
            if (!studentNo.All(char.IsDigit))
            {
                MessageBox.Show("Student No. must contain digits only.", "FrmRegistration",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentNo.Focus();
                return;
            }

            if (!txtAge.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Age must be a number.", "FrmRegistration",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            // Hint: an array of strings, then foreach to WriteLine each one
            string[] lines =
            {
                "Student No.:" + studentNo,
                "Full Name:" + txtLastName.Text.Trim() + ", " + txtFirstName.Text.Trim() + ", " + txtMI.Text.Trim(),
                "Program: " + cboProgram.Text,
                "Gender: " + cboGender.Text,
                "Age: " + txtAge.Text.Trim(),
                "Birthday: " + dtpBirthday.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                "Contact No." + txtContactNo.Text.Trim()
            };

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(docPath, studentNo + ".txt");

            using (StreamWriter outputFile = new StreamWriter(filePath))
            {
                foreach (string line in lines)
                {
                    outputFile.WriteLine(line);
                }
            }

            MessageBox.Show("Registered! Saved to:\n" + filePath, "FrmRegistration",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}