using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp2
{
    public class Attempt
    {
        // properties w/get (read value) & set (write value)
        public string Username { get; set; }
        public int Score { get; set; }
        
        public DateTime CompletedAt { get; set; }

        // constructor - called when object created, requires username & score values (no empty attempts)
        public Attempt(string username, int score, DateTime completedAt)
        {
            Username = username;
            Score = score;
            CompletedAt = completedAt;
        }

            /// <summary>
            /// readable single-line summary of this attempt
            /// </summary>
            /// <returns>e.g. "Sam scored 8 on 2026-12-07"</returns>
        public string GetSummary()
        {
            return $"{Username} scored {Score} on {CompletedAt:yyyy-MM-dd}";
        }
    }
}
