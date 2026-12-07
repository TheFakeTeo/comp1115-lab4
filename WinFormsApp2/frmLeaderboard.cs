using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class frmLeaderboard : Form
    {
        public frmLeaderboard()
        {
            // this must be first, initializes all objects on form
            InitializeComponent();

            // get data from leaderboard.txt file and show it
            LoadLeaderboard();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadLeaderboard()
        {
            // clear existing items
            lvwLeaderboard.Items.Clear();

            // check if file exists
            if (System.IO.File.Exists("leaderboard.txt") == false) return;

            // read all lines from file
            string[] lines = System.IO.File.ReadAllLines("leaderboard.txt");

            // create list so we can sort z-a by score
            List<(string username, int score)> scores = new List<(string username, int score)>();

            // add each line to listview
            foreach (string line in lines)
            {
                // split each line into username & score, divided by ,
                string[] parts = line.Split(',');

                // add username to col1, score to col2
                if (parts.Length == 2)
                {
                    // add to list of scores
                    scores.Add((parts[0], int.Parse(parts[1])));

                    // lvwLeaderboard.Items.Add(new ListViewItem(new[] { parts[0], parts[1] }));
                }
            }

            // re-sort list in descending order by score
            scores.Sort((a, b) => b.score.CompareTo(a.score));

            // remove all scores under the top 5
            if (scores.Count > 5)
            {
                scores.RemoveRange(5, scores.Count - 5);
            }

            foreach (var score in scores)
            {
                lvwLeaderboard.Items.Add(new ListViewItem(new[] { score.username, score.score.ToString() }));
            }

        }

        private void lvwLeaderboard_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
