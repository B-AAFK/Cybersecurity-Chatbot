using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using ST10444262_Part3.Backend.Chatbot.Cybersecurity_Quiz;
using ST10444262_Part3.Backend.Chatbot.SimpleNLP;
using ST10444262_Part3.Backend.Chatbot.Task___Reminder;
using ST10444262_Part3.Backend.ChatBot_Responses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ST10444262_Part3.Backend.Chatbot.Activity_Log;

namespace ST10444262_Part3.Backend.Chatbot
{
    internal class Worker
    {
        //Create a Random object so that messages can be randomized
        public readonly Random random = new Random();

        //Create User Object so that name can be added into it
        public readonly User myUser = new User();

        //Create a TaskWorker object so that tasks can be handled
        private TaskWorker myTasks = new TaskWorker();

        //Create QuizWorker object
        public QuizWorker quizWorker = new QuizWorker();

        //create textmatch object
        private TextMatch myText = new TextMatch();

        //Create Activity log object
        public ActivityLog myLog = new ActivityLog();

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///     Chatbot output structure to reduce code
        /// </summary>
        /// <param name="output"></param>
        public static void ChatbotDisplay(string output, RichTextBox chatBox)
        {
            // Optional: Set text color to make bot messages stand out
            chatBox.SelectionColor = Color.DarkRed;

            // Decorative panel-style formatting
            chatBox.AppendText("╭──────────── ChatBot ────────────╮\n");
            chatBox.AppendText("│ " + output + "\n");
            chatBox.AppendText("╰─────────────────────────────────╯\n\n");

            // Reset color to default
            chatBox.SelectionColor = chatBox.ForeColor;
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///     Checks that the user input isnt null or empty
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool CheckEmpty(string Input, RichTextBox outputBox)
        {
            //checks if the user has entered something that isn't null or 
            if (string.IsNullOrWhiteSpace(Input))
            {
                //Prompt the user with a random message with a border around it
                ChatbotDisplay(Response.NullOutput[random.Next(Response.NullOutput.Count)], outputBox);

                return false;
            }

            return true;
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if what was inputted is recognised or not if recognised it will return the right output
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        public void CheckRecognised(string Input, RichTextBox outputBox)
        {
            //Add user input to the RichTextbox
            outputBox.AppendText(myUser.UserName + ": " + Input + "\n\n");


            if (myUser.awaitingTopicInterest)
            {
                // Don't continue chatbot logic if waiting for a yes/no
                return;
            }

            if (CheckEmpty(Input, outputBox))
            {
                // Check for exact/topic-specific questions first
                if (Phishing(Input, outputBox)) return;
                if (SafePassword(Input, outputBox)) return;
                if (SuspiciousLink(Input, outputBox)) return;

                switch (Input)
                {
                    //To greet
                    case string s when myText.Hi(s):
                        ChatbotDisplay("\nHello " + myUser.UserName + "\n"
                                       + Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                        //add input to list
                        myUser.userQuestionHistory.Add(Input);
                        break;
                    //Ask how you are doing
                    case string s when myText.HowAre(s):
                        ChatbotDisplay("\nI'm doing as good as a computer can be\n"
                                       + Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                        //add input to list
                        myUser.userQuestionHistory.Add(Input);
                        break;
                    //What th user can ask
                    case string s when myText.WhatAsk(s):
                        ChatbotDisplay(
                            "\nYou can ask me about phishing emails, safe password practices or recognising suspicious links and other cybersecurity topics\n"
                            + Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                        //add input to list
                        myUser.userQuestionHistory.Add(Input);
                        break;
                    //How you can exit
                    case string s when myText.HowExit(s):
                        ChatbotDisplay("\nTo exit the chatbot just type 'bye' or 'exit'\n"
                                       + Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                        //add input to list
                        myUser.userQuestionHistory.Add(Input);
                        break;
                    //Saying goodbye to user
                    case string s when myText.Exit(s):
                        ChatbotDisplay("\nGoodbye " + myUser.UserName + " see you soon!\n", outputBox);
                        break;
                    //If the user is confused about a topic
                    case string s when myText.Confused(s):
                        DisplayLastTopic(outputBox, Input);
                        //add input to list
                        myUser.userQuestionHistory.Add(Input);
                        break;
                    //If the user wants to view their history
                    case string s when myText.History(s):
                        //call the method
                        DisplayHistory(outputBox);
                        break;
                    // For the user to add a task
                    case string s when myText.AddTask(s):
                        HandleAddTask(Input, outputBox);
                        break;
                    //Displays the users tasks if they have any
                    case string s when myText.ViewTask(s):
                        ChatbotDisplay(myTasks.ViewTasks(), outputBox);
                        break;
                    // To mark a task as complete
                    case string s when myText.CompleteTask(s):
                        HandleCompleteTask(Input, outputBox);
                        break;
                    // Allows the user to delete a task
                    case string s when myText.DeleteTask(s):
                        HandleDeleteTask(Input, outputBox);
                        break;
                    case string s when myText.StartQuiz(s):
                        // Set the user to be in quiz mode
                        myUser.IsInQuiz = true;
                        // Get the first question
                        string firstQuestion = AskQuizQuestion();
                        // Display the first question
                        ChatbotDisplay(firstQuestion, outputBox);
                        break;
                    //view the activity log 
                    case string s when myText.Activity(s):
                        myLog.DisplayLog(myUser.UserName, outputBox);
                        break;

                    default:
                        //if nothing matches the other topics can be displayed
                        if (!GetRandomResponse(Input, outputBox))
                        {
                            ChatbotDisplay(Response.UserOutput[random.Next(Response.UserOutput.Count)], outputBox);
                        }
                        break;
                }
            }

        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Single method to reduce code for Phishing, SafePassword and SuspiciousLinks methods as the code for each was pretty identical other than the dictionaries used
        /// Returns true or false and if true additionally returns a predefined response
        /// </summary>
        /// <param name="input"></param>
        /// <param name="responses"></param>
        /// <param name="topic"></param>
        /// <returns></returns>
        private bool HandleTopic(string input, Dictionary<string, string> responses, string topic,
            RichTextBox outputBox)
        {
            string cleanedInput = input.TrimEnd('?');

            if (responses.TryGetValue(cleanedInput, out string response))
            {
                ChatbotDisplay(
                    response + "\n" + Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                    outputBox);

                myUser.Topic = topic;
                myUser.userQuestionHistory.Add(input);

                if (TopicFrequency(outputBox))
                {
                    return true;
                }

                return true;
            }

            return false;
        }


        //------------------------------------------------------------------------------------------//

        /// <summary>
        ///    (Phishing Emails) Looks at user input then gives a relevant response regarding Phishing if no response is relevant
        ///    it returns false.
        ///    Uses HandleTopic to reduce generic code
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool Phishing(string input, RichTextBox outputBox)
        {
            return HandleTopic(input, Response.PhishingResponses, "PhishingResponses", outputBox);
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///     (Safe Password Practices) Looks at user input then gives a relevant response regarding Safe Password practices if
        ///     no response is relevant it returns false.
        ///     Uses HandleTopic to reduce generic code
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool SafePassword(string input, RichTextBox outputBox)
        {
            return HandleTopic(input, Response.SafePasswordResponses, "SafePasswordResponses", outputBox);
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///    (Suspicious Links) Looks at user input then gives a relevant response regarding Suspicious links practices if no
        ///    response is relevant it returns false.
        ///    Uses HandleTopic to reduce generic code
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool SuspiciousLink(string input, RichTextBox outputBox)
        {
            return HandleTopic(input, Response.SuspiciousLinkResponses, "SuspiciousLinkResponses", outputBox);
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        ///  Random Keyword Response , Checks if the input matches a keyword then randomly outputs one of its predefined responses
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool GetRandomResponse(string Input, RichTextBox outputBox)
        {
            //change input to lowercase
            string lowerInput = Input.ToLower();
            string extra = Sentient(Input);

            //search each key value pair in keyword response
            foreach (var kvp in Response.keywordResponses)
            {
                string keyword = kvp.Key;

                if (lowerInput.Contains(keyword))
                {
                    // Initialize if this keyword hasn’t been asked before
                    if (!myUser.keywordResponseTracker.ContainsKey(keyword) ||
                        myUser.keywordResponseTracker[keyword].Count == 0)
                    {
                        // Shuffle and enqueue
                        var shuffled = kvp.Value.OrderBy(_ => random.Next()).ToList();
                        myUser.keywordResponseTracker[keyword] = new Queue<string>(shuffled);
                    }

                    string responseToUse = myUser.keywordResponseTracker[keyword].Dequeue(); // Use next in queue

                    ChatbotDisplay(extra + responseToUse + "\n" +
                                   Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                        outputBox);

                    //Sets the last topic
                    myUser.Topic = keyword;
                    //Adds input to list
                    myUser.userQuestionHistory.Add(Input);

                    //checks if topic has been asked twice and asked the user if they want to know more
                    if (TopicFrequency(outputBox))
                    {
                        return true;
                    }

                    return true;
                }
            }

            return false;
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Reduces code for DisplayLastTopic for the if statement PhishingResponses, SafePasswordResponses and SuspiciousLinkResponses
        /// </summary>
        /// <param name="responses"></param>
        private void LastTopicResponse(Dictionary<string, string> responses, RichTextBox outputBox, string input)
        {
            var responseList = responses.Values.ToList();
            string randomResponse = responseList[random.Next(responses.Count)];

            // Display topic summary
            ChatbotDisplay(
                "This might help you get a better understanding about " + myUser.Topic + "\n" +
                randomResponse +
                Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                outputBox);

            // Ask if they want to know more
            if (TopicFrequency(outputBox))
            {

            }
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Displays the last topic asked if the user is confused or doesn't understand
        /// </summary>
        private void DisplayLastTopic(RichTextBox outputBox, string input)
        {
            //create topic string
            string myTopic = myUser.Topic;

            //if the user hasn't asked about a topic yet
            if (string.IsNullOrEmpty(myTopic))
            {
                ChatbotDisplay(
                    "I am unsure of what you don't understand as you haven't asked about a cybersecurity topic, please ask a question so that I can help you.",
                    outputBox);
            }
            //Phishing
            else if (myTopic == "PhishingResponses")
            {
                LastTopicResponse(Response.PhishingResponses, outputBox, input);
            }
            //Safe Password
            else if (myTopic == "SafePasswordResponses")
            {
                LastTopicResponse(Response.SafePasswordResponses, outputBox, input);
            }
            //Suspicious Links 
            else if (myTopic == "SuspiciousLinkResponses")
            {
                LastTopicResponse(Response.SuspiciousLinkResponses, outputBox, input);
            }
            //One of the other topics
            else
            {
                foreach (var kvp in Response.keywordResponses)
                {
                    if (kvp.Key == myTopic)
                    {
                        //Checks if the response hasn't been asked before
                        if (!myUser.keywordResponseTracker.ContainsKey(kvp.Key) ||
                            myUser.keywordResponseTracker[kvp.Key].Count == 0)
                        {
                            var shuffled = kvp.Value.OrderBy(_ => random.Next()).ToList();
                            myUser.keywordResponseTracker[kvp.Key] = new Queue<string>(shuffled);
                        }

                        string randomResponse = myUser.keywordResponseTracker[kvp.Key].Dequeue();

                        //display the topic and RePrompt the user 
                        ChatbotDisplay(
                            "This might help you get a better understanding about " + myTopic + "\n" +
                            randomResponse +
                            Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                            outputBox);

                        //if user wants to know more about the topic
                        if (TopicFrequency(outputBox))
                        {

                        }

                        //break once the keyword has been found
                        break;
                    }
                }
            }
        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Displays the user's question history in a RichTextBox
        /// </summary>
        private void DisplayHistory(RichTextBox outputBox)
        {
            // Checks if the user history is empty
            if (myUser.userQuestionHistory.Count == 0)
            {
                ChatbotDisplay("Your chat history is currently empty\n" +
                               Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                return;
            }

            // Build a simple bordered panel for the chat history
            outputBox.SelectionColor = Color.Green;
            outputBox.AppendText("╭───────────── " + myUser.UserName + "'s Chat History ─────────────╮\n");

            int count = 1;
            foreach (var question in myUser.userQuestionHistory)
            {
                // Format like a two-column table using padding
                outputBox.AppendText($"│ {count,2}. {question}\n");
                count++;
            }

            outputBox.AppendText("╰──────────────────────────────────────────────────────────────╯\n\n");
            outputBox.SelectionColor = outputBox.ForeColor;

            // Re-prompt the user using ChatbotDisplay()
            ChatbotDisplay(Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
        }

        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Check if a topic is in the dictionary and if it is then it will increment its value,
        /// once the topic frequency reaches 2 then the chatbot will ask the user if they want to hear more about that topic
        /// </summary>
        private bool TopicFrequency(RichTextBox outputBox)
        {
            // If the topic doesn't exist yet then its counter is set to 1 as it has just been used
            if (!myUser.topicFrequency.ContainsKey(myUser.Topic))
            {
                myUser.topicFrequency[myUser.Topic] = 1;
            }
            else
            {
                //increment the topic
                myUser.topicFrequency[myUser.Topic]++;

                // if the topic's counter is 2 then it will ask the user
                if (myUser.topicFrequency[myUser.Topic] == 2)
                {
                    ChatbotDisplay(
                        "You seem to be quite interested in " + myUser.Topic +
                        ", would you like to know more? \nType yes/no", outputBox);
                    myUser.awaitingTopicInterest = true;
                    return true;
                }
            }

            return false;
        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        ///  Checks if the user input contains a positive word or negative word for sentient detection
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private string SentientDetection(string input)
        {
            //ensure input is lower case
            input = input.ToLower();

            //if the word is positive
            if (Response.NegativeKeywords.Any(word => input.Contains(word)))
            {
                return "negative";
            }
            //if the word is negative
            else if (Response.PositiveKeywords.Any(word => input.Contains(word)))
            {
                return "positive";
            }
            //if its neither
            else
            {
                return "neutral";
            }


        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        ///  Checks user input for positive and negative word using the SentientDetection method and returns the relevant string to be used in getRandomResponse
        ///  as it uses keywords unlike the other methods
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private string Sentient(string input)
        {
            string sentiment = SentientDetection(input);

            if (Response.SentimentResponses.ContainsKey(sentiment))
            {
                var options = Response.SentimentResponses[sentiment];
                if (options.Count > 0 && !string.IsNullOrEmpty(options[0]))
                {
                    return options[random.Next(options.Count)] + "\n"; // Random pick
                }
            }

            return "";
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Retrieves a follow-up response for the current user topic.
        /// </summary>
        /// <returns></returns>
        public string GetFollowUpResponseForTopic()
        {
            string topic = myUser.Topic;

            // Check for keyword-based responses
            if (Response.keywordResponses.ContainsKey(topic))
            {
                var responses = Response.keywordResponses[topic];

                if (!myUser.keywordResponseTracker.ContainsKey(topic) ||
                    myUser.keywordResponseTracker[topic].Count == 0)
                {
                    myUser.keywordResponseTracker[topic] = new Queue<string>(responses.OrderBy(x => random.Next()));
                }

                return myUser.keywordResponseTracker[topic].Dequeue();
            }

            // Handle dictionary-based topics like phishing/passwords/links
            Dictionary<string, string> topicDict = topic switch
            {
                "PhishingResponses" => Response.PhishingResponses,
                "SafePasswordResponses" => Response.SafePasswordResponses,
                "SuspiciousLinkResponses" => Response.SuspiciousLinkResponses,
                _ => null
            };

            // If a dictionary was found, return a random response from it
            if (topicDict != null)
            {
                var values = topicDict.Values.ToList();
                return values[random.Next(values.Count)];
            }

            return "Sorry, I don't have more info on that topic right now.";
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Handles the addition of a new task from user input, including optional reminders.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="outputBox"></param>
        private void HandleAddTask(string input, RichTextBox outputBox)
        {
            //new style regex, captures title and optional description
            var match = Regex.Match(input, @".*?(?:(add\s+(a|the)?\s*task)|" +
                                           @"(add\s+(a|the)?\s*reminder)|" +
                                           @"(remind\s+(me)?\s*(to|about)?)|" +
                                           @".*?\bset\b.*?\breminder\b)" +
                                           @"(?:\s+(?:to|for|about)\s*)?" +
                                           @"""(?<title>.*?)""" +
                                           @"(?:\s+""(?<desc>.*?)"")?" +
                                           @"(?:\s+(?:in|for|remind(?:\s+(me)?)?(?:\s+(to|in|about))?(?:\s+(after)?)?)\s+(?<days>\d+)(?:\s*(?:day|days))?)?", RegexOptions.IgnoreCase);
            //successful match
            if (match.Success && match.Groups["title"].Success)
            {
                string title = match.Groups["title"].Value.Trim();
                string description = match.Groups["desc"].Success
                    ? match.Groups["desc"].Value.Trim()
                    : title;

                DateTime? reminder = null;

                if (match.Groups["days"].Success && int.TryParse(match.Groups["days"].Value, out int days))
                {
                    reminder = DateTime.Now.AddDays(days);
                }

                ChatbotDisplay(myTasks.AddTask(title, description, reminder), outputBox);
                //Add task activity
                myLog.UserActivityLog.Add("Task added at" + " [Timestamp: " + DateTime.Now + "]" + $" Title:{title}, Description: {description}, Reminder: {reminder}");
                //add task to user task list
                myUser.Tasks.Add($" Title:{title}, Description: {description}, Reminder: {reminder}");
                return;
            }

            // Fallback to old-style "add task | title | description | reminder"
            var parts = input.Split('|');

            // Ensure at least title and description are provided
            if (parts.Length < 3)
            {
                ChatbotDisplay("Please use one of these formats:\n" +
                               "- New: add task \"Title\" \"Description\" in [x] days\n" +
                               "- New: remind me to \"Title\" in [x] days\n" +
                               "- Old: add task | Title | Description | optional: remind in [x] days",
                    outputBox);
                return;
            }

            string oldTitle = parts[1].Trim();
            string oldDescription = parts[2].Trim();
            DateTime? oldReminder = null;

            // Check for optional reminder info
            if (parts.Length >= 4 && parts[3].Trim().ToLower().StartsWith("remind in"))
            {
                var words = parts[3].Trim().Split(' ');

                // Try to parse the number of days for the reminder
                if (int.TryParse(words[2], out int days))
                {
                    oldReminder = DateTime.Now.AddDays(days);
                }
            }

            // Add task using task manager and display confirmation
            ChatbotDisplay(myTasks.AddTask(oldTitle, oldDescription, oldReminder), outputBox);
            //Add task activity
            myLog.UserActivityLog.Add("Task added at" + " [Timestamp: " + DateTime.Now + "]" + $" Title:{oldTitle}, Description: {oldDescription}, Reminder: {oldReminder}");
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Handles deleting a task based on its index provided by the user.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="outputBox"></param>
        private void HandleDeleteTask(string input, RichTextBox outputBox)
        {
            var match = Regex.Match(input, @"delete\s+(?:the\s+)?task\s+(?:number\s+)?(\d+)", RegexOptions.IgnoreCase);

            if (!match.Success || !int.TryParse(match.Groups[1].Value, out int taskNumber))
            {
                ChatbotDisplay("Please use a format like: delete task 3", outputBox);
                return;
            }

            // Convert user input to zero-based index
            int index = taskNumber - 1;

            //Get the task information BEFORE deleting
            var taskInfo = myUser.Tasks[index];

            var result = myTasks.DeleteTask(index);

            // add to activity log
            myLog.UserActivityLog.Add($"Task deleted at [Timestamp: {DateTime.Now}], Task Info: {taskInfo}");
            //remove the task from the list
            myUser.Tasks.RemoveAt(index);

            ChatbotDisplay(result, outputBox);
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Marks a task as completed based on user input.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="outputBox"></param>
        private void HandleCompleteTask(string input, RichTextBox outputBox)
        {
            var match = Regex.Match(input, @"(complete|mark|set).*task.*(\d+).*(completed|done)?", RegexOptions.IgnoreCase);

            //fallback if it doesn't understand
            if (!match.Success || !int.TryParse(match.Groups[2].Value, out int taskNumber))
            {
                ChatbotDisplay("Please use a format like: complete task 3", outputBox);
                return;
            }

            // Convert user input to zero-based index
            int index = taskNumber - 1;
            //Add task activity
            myLog.UserActivityLog.Add("Task completed at" + " [Timestamp: " + DateTime.Now + "]" + myUser.Tasks[index]);
            ChatbotDisplay(myTasks.CompleteTask(index), outputBox);

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// To allow reminders to be returned
        /// </summary>
        /// <returns></returns>
        public List<TaskItem> CheckReminders()
        {
            return myTasks.GetDueReminders();
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// To initiate the quiz
        /// </summary>
        /// <returns></returns>
        private string AskQuizQuestion()
        {
            var question = quizWorker.GetNextQuestion();
            //Add quiz activity
            myLog.UserActivityLog.Add("Quiz started at" + " [Timestamp: " + DateTime.Now + "]");
            //fail-safe if there are no question (missing json)
            if (question == null)
            {
                myUser.IsInQuiz = false;
                return "Oops! No quiz questions available.";
            }

            string formatted = question.Question + "\n";
            foreach (var choice in question.Choices)
            {
                formatted += $"{choice.Key.ToUpper()}: {choice.Value}\n";
            }

            return formatted;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Returns the feedback based on quiz score
        /// </summary>
        /// <returns></returns>
        public string QuizScoreReturn()
        {
            string QuizScore = "";
            int score = myUser.QuizScore;

            if (score == 0)
            {
                QuizScore = "I think that you need to do a bit more practice";
            }

            if (score >= 0 && score <= 10)
            {
                QuizScore = "I think you can do a bit better";
            }

            if (score >= 10 && score < 14)
            {
                QuizScore = "Great Job!";
            }

            if (score >= 14)
            {
                QuizScore = " You're a cybersecurity expert";
            }

            return QuizScore;
        }
    }
}

//---------------------END OF FILE------------------------------------------------------------------//