using ST10444262_Part3.Backend.ChatBot_Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace ST10444262_Part3.Backend.Chatbot.SimpleNLP
{
    internal class TextMatch
    {
        /// <summary>
        /// Checks if input contains 'hi' or 'hello'
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Hi(string input)
        {
            return Regex.IsMatch(input, @"\b(hello|hi|hey|yo|greetings)\b", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if input contains 'how are you' or 'how are you doing'
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool HowAre(string input)
        {
            return Regex.IsMatch(input, @"how\s*(are|r|is)\s*(you|u|ya|you doing|you feeling)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if the user ask about what they can ask
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool WhatAsk(string input)
        {
            return Regex.IsMatch(input, @"what\s+(can|may|could)\s+(i|we|you)?\s*(ask|say|do|help|talk about)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if the user asks how they can leave the chatbot
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool HowExit(string input)
        {
            return Regex.IsMatch(input, @"(how|what).*(can|do|should).*(i|we|you).*(exit|leave|quit|end|stop)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if the user asks to leave
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Exit(string input)
        {
            return Regex.IsMatch(input, @"\b(bye|exit|quit|end|goodbye|cya|see you|later)\b", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if the user is confused
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Confused(string input)
        {
            return Regex.IsMatch(input, @"(i\s?(don't|do not|cannot|can't).*(understand|know|am confused|am lost|am stuck))", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if the user wants to see their chat history
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool History(string input)
        {
            return Regex.IsMatch(input, @"(show|view).*(history|questions|log|chat)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// checks if the users wants to add a task
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool AddTask(string input)
        {
            return Regex.IsMatch(input, @"(?:(add\s+(a|the)?\s*task)|(add\s+(a|the)?\s*reminder)|(remind\s+(me)?\s*(to|about)?)|.*?\bset\b.*?\breminder\b)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if user wants to view their tasks
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool ViewTask(string input)
        {
            return Regex.IsMatch(input, @"(view|show|list).*(all|my)?.*(tasks|reminders|to-dos|items)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if user wants to mark a task as complete
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool CompleteTask(string input)
        {
            return Regex.IsMatch(input, @"(complete|mark|set).*task.*(\d+).*(completed|done)?", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if the user wants to delete a task
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool DeleteTask(string input)
        {
            return Regex.IsMatch(input, @"delete.*task", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if the user wants to start the quiz
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool StartQuiz(string input)
        {
            return Regex.IsMatch(input, @"(start|begin|launch|initiate).*(quiz|test|challenge|questions?)", RegexOptions.IgnoreCase);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if the user wants to view their activity log
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Activity(string input)
        {
            return Regex.IsMatch(input, @"(show|view|what have).*(activity|done for me)", RegexOptions.IgnoreCase);
        }
    }

}
//---------------------END OF FILE------------------------------------------------------------------//