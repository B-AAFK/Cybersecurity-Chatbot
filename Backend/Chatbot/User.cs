using ST10444262_Part3.Backend.Chatbot.Task___Reminder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot
{
    class User
    {
        //Default Constructor
        public User()
        {

        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Sets and gets the users name
        /// </summary>
        public string UserName { get; set; }

        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Sets and gets the last that was asked about so that if the user is confused it can be shown again
        /// </summary>
        public string Topic { get; set; }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///  Tracks what keyword responses have been used
        /// </summary>
        public Dictionary<string, Queue<string>> keywordResponseTracker = new();

        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Stores users question history which can be called to display all the questions previously asked
        /// </summary>
        public List<string> userQuestionHistory = new List<string>();

        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Stores how many times each topic has been asked
        /// </summary>
        public Dictionary<string, int> topicFrequency = new Dictionary<string, int>();

        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Stores the boolean value if the program must wait for user response or not
        /// </summary>
        public Boolean awaitingTopicInterest { get; set; }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Ensures the chatbot handles the quiz answers only
        /// </summary>
        public bool IsInQuiz { get; set; } = false;
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// the score for the quiz
        /// </summary>
        public int QuizScore { get; set; } = 0;
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// store task to be displayed for activity
        /// </summary>
        public List<string> Tasks = new List<string>();

    }
}
//---------------------END OF FILE------------------------------------------------------------------//