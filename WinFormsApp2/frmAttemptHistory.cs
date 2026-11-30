using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class frmAttemptHistory : Form
    {
        public frmAttemptHistory()
        {
            InitializeComponent();

            LoadAttempts();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// read attempts.txt and show each attempt
        /// </summary>
        private void LoadAttempts()
        {
            lvwAttempts.Items.Clear();

            if (System.IO.File.Exists("attempts.txt") == false) return;

            string[] lines = System.IO.File.ReadAllLines("attempts.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length == 3)
                {
                    lvwAttempts.Items.Add(new ListViewItem(new[] { parts[0], parts[1], parts[2] }));
                }
            }
        }
    }
}
