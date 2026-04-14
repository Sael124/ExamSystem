using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamSystem
{
    public partial class StudentMainForm : Form
    {
        private string loggedInUsername;
        public StudentMainForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;
        }

        private void StudentMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnPracticeExam_Click(object sender, EventArgs e)
        {
            SelectExamForm examForm = new SelectExamForm(loggedInUsername);
            examForm.ShowDialog();
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            StudentHistoryForm historyForm = new StudentHistoryForm(loggedInUsername);
            historyForm.ShowDialog();
        }

        private void btnProgressTracking_Click(object sender, EventArgs e)
        {
            StudentProgressForm form = new StudentProgressForm(loggedInUsername);
            form.ShowDialog();
        }
    }
}
