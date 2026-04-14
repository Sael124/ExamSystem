using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamSystem
{
    public partial class StudentHistoryForm : Form
    {
        private string username;
        public StudentHistoryForm(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void StudentHistoryForm_Load(object sender, EventArgs e)
        {
            dgvHistory.Columns.Clear();
            dgvHistory.Rows.Clear();

            dgvHistory.Columns.Add("ExamFile", "שם מבחן");
            dgvHistory.Columns.Add("Score", "ציון");
            dgvHistory.Columns.Add("Date", "תאריך");

            string path = "results.csv";
            if (!File.Exists(path)) return;

            var lines = File.ReadAllLines(path, Encoding.UTF8).Skip(1); // כותרת

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts[0] == username) // רק שורות של הסטודנט הזה
                {
                    dgvHistory.Rows.Add(parts[1], parts[2], parts[3]);
                }
            }

        }
    }
}
