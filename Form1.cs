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
    public partial class Form1 : Form
    {
        private Panel loginCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblRole;
        private PictureBox backgroundPicture;

        public Form1()
        {
            InitializeComponent();
            cmbRole.Items.Add("Teacher");
            cmbRole.Items.Add("Student");
            BuildLoginLayout();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername1.Text.Trim();
            string password = txtPassword1.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("יש למלא את כל השדות!", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string path = "USERS.csv";
            bool loginSuccess = false;

            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("קובץ המשתמשים לא נמצא.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var lines = File.ReadAllLines(path);

                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 3)
                    {
                        string csvUsername = parts[0];
                        string csvPassword = parts[1];
                        string csvRole = parts[2];

                        if (csvUsername == username && csvPassword == password && csvRole == role)
                        {
                            loginSuccess = true;
                            break;
                        }
                    }
                }

                if (loginSuccess)
                {
                    MessageBox.Show("ברוך הבא! התחברת בהצלחה.", "הצלחה", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    if (role == "Teacher")
                    {
                        TeacherMainForm teacherForm = new TeacherMainForm();
                        teacherForm.Show();
                    }
                    else if (role == "Student")
                    {
                        string studentUsername = txtUsername1.Text.Trim();

                        StudentMainForm studentForm = new StudentMainForm(studentUsername);
                        studentForm.Show();
                      
                    }

                    this.Hide();
                    
                }
                else
                {
                    MessageBox.Show("שם המשתמש, הסיסמה או סוג המשתמש שגויים.\nאם אינך רשום – לחץ על 'הרשמה'.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בתהליך ההתחברות:\n" + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            


        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void txtUsername1_TextChanged(object sender, EventArgs e)
        {

        }

        private void BuildLoginLayout()
        {
            SuspendLayout();

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            ClientSize = new Size(980, 560);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            Text = "מערכת מבחנים - התחברות";
            BackgroundImage = null;
            BackColor = Color.FromArgb(210, 216, 224);
            AcceptButton = btnLogin;

            backgroundPicture = new PictureBox
            {
                Name = "backgroundPicture",
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Properties.Resources.aaaaaaa
            };

            loginCard = new Panel
            {
                Name = "loginCard",
                Size = new Size(430, 430),
                Location = new Point(275, 65),
                BackColor = Color.FromArgb(238, 255, 255, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTitle = new Label
            {
                AutoSize = false,
                Size = new Size(360, 42),
                Location = new Point(35, 22),
                Text = "ברוכים הבאים",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 43, 77),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSubtitle = new Label
            {
                AutoSize = false,
                Size = new Size(360, 45),
                Location = new Point(35, 68),
                Text = "התחברו למערכת כדי לנהל ולבצע מבחנים",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(54, 63, 79),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblUsername = CreateFieldLabel("שם משתמש", new Point(285, 126));
            lblPassword = CreateFieldLabel("סיסמה", new Point(313, 196));
            lblRole = CreateFieldLabel("סוג משתמש", new Point(278, 266));

            txtUsername1.Size = new Size(360, 32);
            txtUsername1.Location = new Point(35, 152);
            txtUsername1.BackColor = Color.White;
            txtUsername1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            txtPassword1.Size = new Size(360, 32);
            txtPassword1.Location = new Point(35, 222);
            txtPassword1.BackColor = Color.White;
            txtPassword1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            cmbRole.Size = new Size(360, 34);
            cmbRole.Location = new Point(35, 292);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cmbRole.BackColor = Color.White;

            btnLogin.Size = new Size(172, 44);
            btnLogin.Location = new Point(223, 356);
            btnLogin.Text = "התחברות";
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = Color.FromArgb(56, 132, 255);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnRegister.Size = new Size(172, 44);
            btnRegister.Location = new Point(35, 356);
            btnRegister.Text = "יצירת חשבון";
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 1;
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(56, 132, 255);
            btnRegister.BackColor = Color.White;
            btnRegister.ForeColor = Color.FromArgb(56, 132, 255);
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(360, 32);
            lblMessage.Location = new Point(35, 332);
            lblMessage.BackColor = Color.Transparent;
            lblMessage.ForeColor = Color.FromArgb(176, 0, 32);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Visible = false;

            loginCard.Controls.Clear();
            loginCard.Controls.Add(lblTitle);
            loginCard.Controls.Add(lblSubtitle);
            loginCard.Controls.Add(lblUsername);
            loginCard.Controls.Add(lblPassword);
            loginCard.Controls.Add(lblRole);
            loginCard.Controls.Add(txtUsername1);
            loginCard.Controls.Add(txtPassword1);
            loginCard.Controls.Add(cmbRole);
            loginCard.Controls.Add(lblMessage);
            loginCard.Controls.Add(btnLogin);
            loginCard.Controls.Add(btnRegister);

            Controls.Clear();
            Controls.Add(backgroundPicture);
            Controls.Add(loginCard);
            loginCard.BringToFront();

            ResumeLayout(false);
        }

        private Label CreateFieldLabel(string text, Point location)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Location = location,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 43, 59),
                BackColor = Color.Transparent
            };
        }
    }
}
