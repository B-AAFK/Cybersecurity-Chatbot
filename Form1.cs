using Microsoft.VisualBasic.Logging;
using ST10444262_Part3.Backend.Chatbot;
using ST10444262_Part3.Backend.ChatBot_Responses;
using ST10444262_Part3.Backend.Home;
using System;

namespace ST10444262_Part3
{
    public partial class Form1 : Form
    {
        //Create worker and user instance
        private Worker myWorker = new Worker();
        //Create a Random object so that messages can be randomized
        private readonly Random random = new Random();
        //create object to call method
        private Background myBackground = new Background();
        //create flag for when chatbot is initially opened
        private bool ChatbotFlag = false;
        //------------------------------------------------------------------------------------------//

        public Form1()
        {
            InitializeComponent();
            //Ensure the Homepage is shown
            tabControl1.SelectedIndex = 0;
            //hide the logged label
            lblLogged.Visible = false;
            //Disable all buttons and hide them
            btnHome.Hide();
            btnChatbot.Hide();
            btnHome.Enabled = false;
            btnChatbot.Enabled = false;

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
            tabControl1.SelectedIndex = 1;
            txtUserInput.Select();

            //Call the chatbot and initiate the chat
            myBackground.ShowMenu(RichTxtChatbot,ChatbotFlag);
            //Set flag as chatbot has been opened
            ChatbotFlag = true;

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
            txtUserInput.Select();
            //Automatically scroll to bottom of rich
            RichTxtChatbot.SelectionStart = RichTxtChatbot.Text.Length;
            RichTxtChatbot.ScrollToCaret();
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// ChatBot 
        /// Processes the user's input and determines the appropriate response based on the current state of the
        /// conversation.
        /// </summary>
        /// <remarks>If the user is awaiting a response to a topic of interest, this method handles the
        /// response accordingly. Otherwise, it delegates the input to be checked for recognized commands or
        /// patterns.</remarks>
        /// <param name="userInput">The input provided by the user. This value is trimmed and converted to lowercase before processing.</param>
        /// <param name="outputBox">The <see cref="RichTextBox"/> where the chatbot's response will be displayed.</param>
        private void ProcessUserInput(string userInput, RichTextBox outputBox)
        {
            userInput = userInput.Trim().ToLower();


            //Checks if the user is using the quiz feature
            if (myWorker.myUser.IsInQuiz)
            {
                outputBox.AppendText(myWorker.myUser.UserName + ": " + userInput + "\n\n");
                //add to question history
                myWorker.myUser.userQuestionHistory.Add(userInput);
                // Check the answer to the current question
                var (isCorrect, feedback) = myWorker.quizWorker.CheckAnswer(userInput);
                Worker.ChatbotDisplay(feedback, outputBox);

                // Increase score if correct
                if (isCorrect)
                {
                    myWorker.myUser.QuizScore++;
                }
                // Get the next question after answering
                var nextQuestion = myWorker.quizWorker.GetNextQuestion();

                if (nextQuestion == null)
                {
                    myWorker.myUser.IsInQuiz = false;
                    //Displays the score and feedback
                    Worker.ChatbotDisplay($"🎉 Quiz complete! Your score: {myWorker.myUser.QuizScore} /15 \n{myWorker.QuizScoreReturn()}", outputBox);

                    //Add quiz activity
                    myWorker.myLog.UserActivityLog.Add("Quiz ended at" + " [Timestamp: " + DateTime.Now + "]" + $"Score : {myWorker.myUser.QuizScore} /15 {myWorker.QuizScoreReturn()}");
                }
                else
                {
                    string fullMessage = nextQuestion.Question + "\n";
                    foreach (var choice in nextQuestion.Choices)
                    {
                        fullMessage += $"{choice.Key.ToUpper()}: {choice.Value}\n";
                    }
                    Worker.ChatbotDisplay(fullMessage.Trim(), outputBox);
                }

                return;
            }

            //checks if it is waiting for a topic interest response
            if (myWorker.myUser.awaitingTopicInterest)
            {
                //sets the flag to false
                myWorker.myUser.awaitingTopicInterest = false;

                outputBox.AppendText(myWorker.myUser.UserName + ": " + userInput + "\n\n");

                if (userInput == "yes")
                {
                    string followUp = myWorker.GetFollowUpResponseForTopic();
                    Worker.ChatbotDisplay("Awesome! Here's more about " + myWorker.myUser.Topic + ":\n" +
                                            followUp + "\n" +
                                            Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)], outputBox);
                }
                else
                {
                    Worker.ChatbotDisplay("That's alright, I'll take that as a no.\n" +
                                            Response.RePromptUserOutput[random.Next(Response.RePromptUserOutput.Count)],
                        outputBox);
                }

                return;
            }

            myWorker.CheckRecognised(userInput, outputBox);
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Signs up the user if all fields are filled in correctly
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSignupConfirm_Click(object sender, EventArgs e)
        {
            //Create object and pass user data through
            SignUp mySignUp = new SignUp();
            var Sign = mySignUp.SignupUser(txtSignupUsername.Text, txtSignupName.Text, txtSignupPassword.Text, txtSignupConfirmPass.Text);

            if (Sign)
            {
                //Adds the users data to a json
                mySignUp.PopulateUser(txtSignupUsername.Text, txtSignupName.Text, txtSignupPassword.Text);
                //ensure the chatbot has access to the users name for memory
                myWorker.myUser.UserName = txtSignupName.Text;
                //change the tab to the welcome page
                tabControl1.SelectedIndex = 4;
                //Sets the logged label heading and show it
                lblLogged.Text = "Logged in as:\n" + TxtUserName.Text;
                lblLogged.Visible = true;
                //Set the welcome with user name
                lblWelcome.Text = "Welcome " + myWorker.myUser.UserName;
                //Clear all fields
                txtSignupUsername.Text = "";
                txtSignupName.Text = "";
                txtSignupPassword.Text = "";
                txtSignupConfirmPass.Text = "";
                //Enable all buttons
                btnHome.Show();
                btnChatbot.Show();
                btnHome.Enabled = true;
                btnChatbot.Enabled = true;
            }

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Takes user back to home page from SignUp page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUserBack_Click(object sender, EventArgs e)
        {
            //takes user back to home page
            tabControl1.SelectedIndex = 0;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Logs the user in if they have an account
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUserLogin_Click(object sender, EventArgs e)
        {
            //Create SignIn instance
            SignIn mySignIn = new SignIn();

            //Create variable to store the name
            string name = "";

            if (mySignIn.Login(TxtUserName.Text, txtPassword.Text, out name))
            {
                //change the tab to the welcome page
                tabControl1.SelectedIndex = 4;
                //Sets the logged label heading and show it
                lblLogged.Text = "Logged in as:\n" + name;
                lblLogged.Visible = true;
                //ensure the chatbot has access to the users name for memory
                myWorker.myUser.UserName = name;
                //Set the welcome with user name
                lblWelcome.Text = "Welcome " + myWorker.myUser.UserName;
                //Clear all fields
                TxtUserName.Text = "";
                txtPassword.Text = "";
                //Enable all buttons
                btnHome.Show();
                btnChatbot.Show();
                btnHome.Enabled = true;
                btnChatbot.Enabled = true;

            }
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Takes the user back to home page from SignIn page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLoginBack_Click(object sender, EventArgs e)
        {
            //takes user back to home page
            tabControl1.SelectedIndex = 0;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Takes user to login page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            //takes user to login page
            tabControl1.SelectedIndex = 2;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Takes user to SignUp page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            //takes user to sign up page
            tabControl1.SelectedIndex = 3;
        }
        //------------------------------------------------------------------------------------------//
        private void btnLogout_Click(object sender, EventArgs e)
        {
            //takes the user to the home page
            tabControl1.SelectedIndex = 0;
            //changes the lblLogged
            lblLogged.Text = "";
            lblLogged.Visible = false;
            //Disable all buttons and hide them
            btnHome.Hide();
            btnChatbot.Hide();
            btnHome.Enabled = false;
            btnChatbot.Enabled = false;
            //set flag to false as new user
            ChatbotFlag = false;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Sets the date and time to be displayed and checks for task reminders
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt");

            // Check for task reminders
            var dueTasks = myWorker.CheckReminders();
            foreach (var reminder in dueTasks)
            {
                Worker.ChatbotDisplay($"🔔 Reminder: \"{reminder.Title}\" is due!\n{reminder.Description}", RichTxtChatbot);
            }
        }
        //------------------------------------------------------------------------------------------//
        //Close the application
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Takes the user to the home page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnHome_Click(object sender, EventArgs e)
        {
            // Stop music if it's playing
            myBackground?.StopJingle();
            //change tabs
            tabControl1.SelectedIndex = 4;
            //clear the richtextbox
            RichTxtChatbot.Clear();
            //Ensure the quiz doesn't keep going
            myWorker.myUser.IsInQuiz = false;
            //reset quiz score
            myWorker.myUser.QuizScore = 0;
            //Clear the field
            txtUserInput.Clear();
        }
    }

}
//---------------------END OF FILE------------------------------------------------------------------//