using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp2
{
   
    public class Question
    {
        // properties w/get (read value) & set (write value)
        public string Prompt { get; set; }
        public string Answer { get; set; }

        // constructor - called when object created, requires prompt & answer values (no empty questions)
        public Question(string prompt, string answer)
        {
            Prompt = prompt;
            Answer = answer;
        }

        // methods
        /// <summary>
        /// check if user answer matches answer for this question
        /// </summary>
        /// <param name="userAnswer">user's answer</param>
        /// <returns>bool</returns>
        public bool CheckAnswer(string userAnswer)
        {
            // check if user provided correct answer or not - not case-sensitive
            if (userAnswer.ToLower() == Answer.ToLower())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }


}