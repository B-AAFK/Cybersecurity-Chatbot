using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Chatbot.Cybersecurity_Quiz
{


    class QuizWorker
    {
        private List<QuizQuestionAnswer> _questions;
        private QuizQuestionAnswer _currentQuestion;
        private Random _random = new Random();
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Constructor that initializes the QuizWorker.
        /// Loads questions from the embedded JSON resource.
        /// Throws an exception if the resource is not found.
        /// </summary>
        /// <param name="jsonPath"></param>
        public QuizWorker()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream("ST10444262_Part3.Quiz.json"))
            {
                if (stream == null)
                {
                    // Handle error: resource not found
                    throw new InvalidOperationException($"Embedded resource '{"ST10444262_Part3.Quiz.json"}' not found.");
                }

                LoadQuestions(stream);
            }
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Reads the JSON stream and deserializes it into a list of QuizQuestionAnswer objects.
        /// </summary>
        /// <param name="stream"></param>
        private void LoadQuestions(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                string json = reader.ReadToEnd();
                _questions = JsonSerializer.Deserialize<List<QuizQuestionAnswer>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            }
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///  Returns the next question for the quiz.
        /// Removes the current question from the list and randomly selects a new one.
        /// Returns null if no more questions remain.
        /// </summary>
        /// <returns></returns>
        public QuizQuestionAnswer GetNextQuestion()
        {
            _questions.Remove(_currentQuestion);
            if (_questions.Count == 0)
            {
                _currentQuestion = null;
                // No more questions
                return null;
            }
            _currentQuestion = GetRandomQuestion();
            return _currentQuestion;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///  Checks the user's input against the current question's correct answer.
        /// Returns a tuple indicating if the answer was correct and a feedback message.
        /// </summary>
        /// <param name="userInput"></param>
        /// <returns></returns>
        public (bool isCorrect, string feedback) CheckAnswer(string userInput)
        {
            if (_currentQuestion == null) return (false, "No question loaded.");

            userInput = userInput.Trim().ToLower();
            bool correct = userInput == _currentQuestion.CorrectAnswer.ToLower();
            string message = correct ? _currentQuestion.AnswerRight : _currentQuestion.AnswerWrong;

            return (correct, message);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Returns a randomly selected question from the available questions.
        /// </summary>
        /// <returns></returns>
        private QuizQuestionAnswer GetRandomQuestion()
        {
            int index = _random.Next(_questions.Count);
            return _questions[index];
        }
        //------------------------------------------------------------------------------------------//

    }

}
//---------------------END OF FILE------------------------------------------------------------------//