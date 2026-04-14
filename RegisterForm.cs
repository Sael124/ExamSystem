using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using ExcelDataReader;

namespace ExamSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            cmbNewRole.Items.Add("Teacher");
            cmbNewRole.Items.Add("Student");
            cmbNewRole.SelectedIndex = 0;
        }

        private void btnConfirmRegister_Click(object sender, EventArgs e)
        {
            string newUsername = txtNewUsername.Text.Trim();
            string newPassword = txtNewPassword1.Text.Trim();
            string confirmPassword = txtNewPassword2.Text.Trim();
            string id = txtID.Text.Trim();
            string email = txtEmail.Text.Trim();
            string newRole = cmbNewRole.SelectedItem?.ToString();

            // בדיקות שדות ריקים
            if (string.IsNullOrEmpty(newUsername) || string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(id) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(newRole))
            {
                MessageBox.Show("אנא מלא את כל השדות!", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // בדיקת שם משתמש: 6-8 תווים, לפחות 2 ספרות, כל שאר אותיות באנגלית
            if (newUsername.Length < 6 || newUsername.Length > 8 ||
                newUsername.Count(char.IsDigit) < 2 ||
                !newUsername.All(c => char.IsLetterOrDigit(c) && c < 128))
            {
                MessageBox.Show("שם המשתמש חייב להכיל 6-8 תווים, לפחות 2 ספרות וכל השאר אותיות באנגלית בלבד.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // בדיקת סיסמה: 8-10 תווים, לפחות אות, ספרה ותו מיוחד
            if (newPassword.Length < 8 || newPassword.Length > 10 ||
                !newPassword.Any(char.IsLetter) ||
                !newPassword.Any(char.IsDigit) ||
                !newPassword.Any(c => "!@#$%^&*()_+-=[]{}|;:,.<>?/".Contains(c)))
            {
                MessageBox.Show("הסיסמה חייבת להכיל בין 8 ל-10 תווים כולל אות, ספרה ותו מיוחד.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // בדיקת אימות סיסמה
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("הסיסמאות אינן תואמות!", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // בדיקת תקינות אימייל
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("כתובת אימייל לא תקינה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string path = "USERS.csv";
            bool fileExists = File.Exists(path);

            // בדיקה אם המשתמש כבר קיים
            if (fileExists)
            {
                var lines = File.ReadAllLines(path);
                foreach (var line in lines.Skip(1)) // דילוג על כותרת
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 3 && parts[0] == newUsername)
                    {
                        MessageBox.Show("שם המשתמש כבר קיים במערכת!", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            // אם הקובץ לא קיים – ניצור אותו עם כותרת
            using (StreamWriter sw = new StreamWriter(path, true, Encoding.UTF8))
            {
                if (!fileExists)
                    sw.WriteLine("Username,Password,Role,ID,Email");

                string newLine = $"{newUsername},{newPassword},{newRole},{id},{email}";
                sw.WriteLine(newLine);
            }

            MessageBox.Show("ההרשמה הושלמה בהצלחה!", "נרשמת בהצלחה", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
