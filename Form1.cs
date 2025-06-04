using ST10444262_Part3.Backend.Chatbot;
using ST10444262_Part3.Backend.ChatBot_Responses;
using System;

namespace ST10444262_Part3
{
    public partial class Form1 : Form
    {
        //Create worker and user instance
        private Worker myWorker = new Worker();
        //Create a Random object so that messages can be randomized
        private readonly Random random = new Random();


        public Form1()
        {
            InitializeComponent();
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Initiate the chatbot
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnChatbot_Click(object sender, EventArgs e)
        {
            //Switch to the chatbot page
            tabControl1.SelectedIndex = 3;

            //Call the chatbot and initiate the chat
            Background myBackground = new Background();
            myBackground.ShowMenu(RichTxtChatbot);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Passes the user input to the chatbot
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEnter_Click(object sender, EventArgs e)
        {
            ProcessUserInput(txtUserInput.Text, RichTxtChatbot);

            //Clear the field
            txtUserInput.Clear();
        }
        //------------------------------------------------------------------------------------------//
        private void ProcessUserInput(string userInput, RichTextBox outputBox)
        {
            userInput = userInput.Trim().ToLower();

            if (myWorker.myUser.awaitingTopicInterest)
            {
                myWorker.myUser.awaitingTopicInterest = false;

                if (userInput == "yes")
                {
                    string followUp = myWorker.GetFollowUpResponseForTopic();
                    myWorker.ChatbotDisplay("Awesome! Here's more about " + myWorker.myUser.Topic + ":\n" +
                                            followUp + "\n" +
                                            Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                }
                else
                {
                    myWorker.ChatbotDisplay("That's alright, I'll take that as a no.\n" +
                                            Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                        outputBox);
                }

                return;
            }

            myWorker.CheckRecognised(userInput, outputBox);
        }



    }

}
//---------------------END OF FILE------------------------------------------------------------------//