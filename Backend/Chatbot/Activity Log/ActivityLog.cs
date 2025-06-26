using ST10444262_Part3.Backend.ChatBot_Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot.Activity_Log
{
    internal class ActivityLog
    {
        //create random object
        public readonly Random random = new Random();

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores the users activity log
        /// </summary>
        public List<string> UserActivityLog = new List<string>();
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Displays the activity log
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="outputBox"></param>
        public void DisplayLog(string UserName, RichTextBox outputBox)
        {
            // Checks if the user history is empty
            if (UserActivityLog.Count == 0)
            {
                Worker.ChatbotDisplay("Your Activity log is currently empty\n" +
                               Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                return;
            }

            // Build a simple bordered panel for the Activity log
            outputBox.SelectionColor = Color.Green;
            outputBox.AppendText("╭───────────── " + UserName + "'s Chat History ─────────────╮\n");

            // If more than 10, skip the oldest
            int skipCount = Math.Max(0, UserActivityLog.Count - 10);
            var recentQuestions = UserActivityLog.Skip(skipCount).ToList();

            int count = 1;
            foreach (var activity in UserActivityLog)
            {
                // Format like a two-column table using padding
                outputBox.AppendText($"│ {count,2}. {activity}\n");
                count++;

            }

            outputBox.AppendText("╰──────────────────────────────────────────────────────────────╯\n\n");
            outputBox.SelectionColor = outputBox.ForeColor;

            // Re-prompt the user using ChatbotDisplay()
            Worker.ChatbotDisplay(Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
        }
    }
}
//---------------------END OF FILE------------------------------------------------------------------//