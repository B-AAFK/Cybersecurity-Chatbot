using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot.Cybersecurity_Quiz
{
    internal class QuizQuestionAnswer
    {
        //------------------------------------------------------------------------------------------//
        public string Question { get; set; }
        //------------------------------------------------------------------------------------------//
        public Dictionary<string, string> Choices { get; set; }
        //------------------------------------------------------------------------------------------//
        public string CorrectAnswer { get; set; }
        //------------------------------------------------------------------------------------------//
        public string AnswerRight { get; set; }
        //------------------------------------------------------------------------------------------//
        public string AnswerWrong { get; set; }
    }
}
//---------------------END OF FILE------------------------------------------------------------------//