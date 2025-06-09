using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot.Task___Reminder
{
    internal class TaskItem
    {
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores and gets the users task title
        /// </summary>
        public string Title { get; set; }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores and gets the users task description
        /// </summary>
        public string Description { get; set; }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores and gets the users task reminder if set
        /// </summary>
        public DateTime? Reminder { get; set; }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores and gets the users task status
        /// </summary>
        public bool IsCompleted { get; set; }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// To ensure the user doesn't get spammed
        /// </summary>
        public bool ReminderNotified { get; set; } = false;
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Parameterized constructor to create the users task
        /// </summary>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="reminder"></param>
        public TaskItem(string title, string description, DateTime? reminder = null)
        {
            Title = title;
            Description = description;
            Reminder = reminder;
            IsCompleted = false;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Returns the tasks values to be displayed
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"- {Title}\n  Description: {Description}\n  Reminder: {(Reminder.HasValue ? Reminder.Value.ToString("f") : "None")}\n  Completed: {(IsCompleted ? "Yes" : "No")}";
        }
    }
}
//---------------------END OF FILE------------------------------------------------------------------//