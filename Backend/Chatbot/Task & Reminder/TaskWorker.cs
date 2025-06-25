using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot.Task___Reminder
{
    internal class TaskWorker
    {
        /// <summary>
        /// Create TaskItem object as a list
        /// </summary>
        public List<TaskItem> userTasks = new();
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Adds the users task and returns a success message after added
        /// </summary>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="reminder"></param>
        /// <returns></returns>
        public string AddTask(string title, string description, DateTime? reminder = null)
        {
            userTasks.Add(new TaskItem(title, description, reminder));
            return "Task added successfully.";
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Returns the users list of tasks using a string builder
        /// </summary>
        /// <returns></returns>
        public string ViewTasks()
        {
            //if the user has no tasks
            if (userTasks.Count == 0)
                return "You currently have no tasks.";

            //Adds all the task to one string to be displayed
            StringBuilder sb = new();
            int count = 1;
            foreach (var task in userTasks)
            {
                sb.AppendLine($"Task {count}:\n{task}\n");
                count++;
            }

            return sb.ToString();
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Marks a task as completed based on its index in a list of user tasks and returns a confirmation message
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string CompleteTask(int index)
        {
            if (index < 0 || index >= userTasks.Count)
            {
                return "Invalid task number.";
            }

            userTasks[index].IsCompleted = true;
            return $"Task {index + 1} marked as completed.";

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Deletes a task at a specific position (index) from a list of tasks and returns a message confirming the deletion
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string DeleteTask(int index)
        {
            if (index < 0 || index >= userTasks.Count)
            {
                return "Invalid task number.";
            }

            userTasks.RemoveAt(index);
            return $"Task {index + 1} deleted.";
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Returns a list of tasks that have a reminder set, are not complete or are due and checks if it has been displayed using reminder notified
        /// </summary>
        /// <returns></returns>
        public List<TaskItem> GetDueReminders()
        {
            var due = userTasks
                .Where(t => t.Reminder.HasValue && !t.IsCompleted && !t.ReminderNotified && t.Reminder.Value <= DateTime.Now)
                .ToList();

            foreach (var task in due)
                task.ReminderNotified = true;

            return due;
        }
        //------------------------------------------------------------------------------------------//
    }
}
//---------------------END OF FILE------------------------------------------------------------------//