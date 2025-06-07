namespace ST10444262_Part3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            Home = new TabPage();
            btnSignUp = new Button();
            btnLogin = new Button();
            TaskReminder = new TabPage();
            btnTaskList = new Button();
            btnAddTask = new Button();
            TaskListBox = new ListBox();
            CybersecurityQuiz = new TabPage();
            btnRetry = new Button();
            txtScore = new TextBox();
            lblScore = new Label();
            lblAnswer = new Label();
            lblQuestion = new Label();
            RbtnD = new RadioButton();
            RbtnC = new RadioButton();
            lblD = new Label();
            lblC = new Label();
            RbtnB = new RadioButton();
            lblB = new Label();
            lblA = new Label();
            RbtnA = new RadioButton();
            btnStartQuiz = new Button();
            btnQuizBack = new Button();
            Chatbot = new TabPage();
            btnEnter = new Button();
            txtUserInput = new TextBox();
            RichTxtChatbot = new RichTextBox();
            ActivityLog = new TabPage();
            ActivityListBox = new ListBox();
            Login = new TabPage();
            btnLoginBack = new Button();
            btnUserLogin = new Button();
            lblLogin = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            txtPassword = new TextBox();
            TxtUserName = new TextBox();
            SignUp = new TabPage();
            lblSignup = new Label();
            txtSignupConfirmPass = new TextBox();
            txtSignupPassword = new TextBox();
            txtSignupName = new TextBox();
            txtSignupUsername = new TextBox();
            lblSignupConfirmPass = new Label();
            lblSignupPassword = new Label();
            lblName = new Label();
            lblUserSignup = new Label();
            btnUserBack = new Button();
            btnSignupConfirm = new Button();
            Welcome = new TabPage();
            btnLogout = new Button();
            lblWelcome = new Label();
            TaskList = new TabPage();
            btnTaskListBack = new Button();
            btnHome = new Button();
            btnTaskReminder = new Button();
            btnCybersecurityQuiz = new Button();
            btnChatbot = new Button();
            btnActivityLog = new Button();
            btnExit = new Button();
            pctboxLogo = new PictureBox();
            lblTitle = new Label();
            lblLogged = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lblDateTime = new Label();
            tabControl1.SuspendLayout();
            Home.SuspendLayout();
            TaskReminder.SuspendLayout();
            CybersecurityQuiz.SuspendLayout();
            Chatbot.SuspendLayout();
            ActivityLog.SuspendLayout();
            Login.SuspendLayout();
            SignUp.SuspendLayout();
            Welcome.SuspendLayout();
            TaskList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctboxLogo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Home);
            tabControl1.Controls.Add(TaskReminder);
            tabControl1.Controls.Add(CybersecurityQuiz);
            tabControl1.Controls.Add(Chatbot);
            tabControl1.Controls.Add(ActivityLog);
            tabControl1.Controls.Add(Login);
            tabControl1.Controls.Add(SignUp);
            tabControl1.Controls.Add(Welcome);
            tabControl1.Controls.Add(TaskList);
            tabControl1.Location = new Point(156, 42);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(643, 405);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 0;
            // 
            // Home
            // 
            Home.BackColor = Color.WhiteSmoke;
            Home.BackgroundImageLayout = ImageLayout.None;
            Home.BorderStyle = BorderStyle.Fixed3D;
            Home.Controls.Add(btnSignUp);
            Home.Controls.Add(btnLogin);
            Home.Location = new Point(4, 24);
            Home.Name = "Home";
            Home.Padding = new Padding(3);
            Home.Size = new Size(635, 377);
            Home.TabIndex = 0;
            Home.Text = "Home";
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.LightBlue;
            btnSignUp.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignUp.Location = new Point(208, 195);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(183, 40);
            btnSignUp.TabIndex = 1;
            btnSignUp.Text = "Sign up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.LightBlue;
            btnLogin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(208, 108);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(183, 40);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // TaskReminder
            // 
            TaskReminder.Controls.Add(btnTaskList);
            TaskReminder.Controls.Add(btnAddTask);
            TaskReminder.Controls.Add(TaskListBox);
            TaskReminder.Location = new Point(4, 24);
            TaskReminder.Name = "TaskReminder";
            TaskReminder.Padding = new Padding(3);
            TaskReminder.Size = new Size(635, 377);
            TaskReminder.TabIndex = 1;
            TaskReminder.Text = "Task & Reminder";
            TaskReminder.UseVisualStyleBackColor = true;
            // 
            // btnTaskList
            // 
            btnTaskList.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaskList.Location = new Point(15, 326);
            btnTaskList.Name = "btnTaskList";
            btnTaskList.Size = new Size(161, 31);
            btnTaskList.TabIndex = 3;
            btnTaskList.Text = "Task List";
            btnTaskList.UseVisualStyleBackColor = true;
            // 
            // btnAddTask
            // 
            btnAddTask.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.Location = new Point(296, 326);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(161, 31);
            btnAddTask.TabIndex = 2;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;
            // 
            // TaskListBox
            // 
            TaskListBox.FormattingEnabled = true;
            TaskListBox.ItemHeight = 15;
            TaskListBox.Location = new Point(6, 15);
            TaskListBox.Name = "TaskListBox";
            TaskListBox.Size = new Size(457, 274);
            TaskListBox.TabIndex = 1;
            // 
            // CybersecurityQuiz
            // 
            CybersecurityQuiz.Controls.Add(btnRetry);
            CybersecurityQuiz.Controls.Add(txtScore);
            CybersecurityQuiz.Controls.Add(lblScore);
            CybersecurityQuiz.Controls.Add(lblAnswer);
            CybersecurityQuiz.Controls.Add(lblQuestion);
            CybersecurityQuiz.Controls.Add(RbtnD);
            CybersecurityQuiz.Controls.Add(RbtnC);
            CybersecurityQuiz.Controls.Add(lblD);
            CybersecurityQuiz.Controls.Add(lblC);
            CybersecurityQuiz.Controls.Add(RbtnB);
            CybersecurityQuiz.Controls.Add(lblB);
            CybersecurityQuiz.Controls.Add(lblA);
            CybersecurityQuiz.Controls.Add(RbtnA);
            CybersecurityQuiz.Controls.Add(btnStartQuiz);
            CybersecurityQuiz.Controls.Add(btnQuizBack);
            CybersecurityQuiz.Location = new Point(4, 24);
            CybersecurityQuiz.Name = "CybersecurityQuiz";
            CybersecurityQuiz.Padding = new Padding(3);
            CybersecurityQuiz.Size = new Size(635, 377);
            CybersecurityQuiz.TabIndex = 2;
            CybersecurityQuiz.Text = "Cybersecurity Quiz";
            CybersecurityQuiz.UseVisualStyleBackColor = true;
            // 
            // btnRetry
            // 
            btnRetry.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRetry.Location = new Point(194, 334);
            btnRetry.Name = "btnRetry";
            btnRetry.Size = new Size(161, 37);
            btnRetry.TabIndex = 14;
            btnRetry.Text = "Retry";
            btnRetry.UseVisualStyleBackColor = true;
            // 
            // txtScore
            // 
            txtScore.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtScore.Location = new Point(340, 266);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(38, 33);
            txtScore.TabIndex = 13;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(337, 246);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(41, 17);
            lblScore.TabIndex = 12;
            lblScore.Text = "Score";
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAnswer.Location = new Point(18, 211);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(52, 17);
            lblAnswer.TabIndex = 11;
            lblAnswer.Text = "Answer";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(15, 18);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(63, 17);
            lblQuestion.TabIndex = 10;
            lblQuestion.Text = "Question";
            // 
            // RbtnD
            // 
            RbtnD.AutoSize = true;
            RbtnD.Location = new Point(45, 176);
            RbtnD.Name = "RbtnD";
            RbtnD.Size = new Size(14, 13);
            RbtnD.TabIndex = 9;
            RbtnD.TabStop = true;
            RbtnD.UseVisualStyleBackColor = true;
            // 
            // RbtnC
            // 
            RbtnC.AutoSize = true;
            RbtnC.Location = new Point(45, 146);
            RbtnC.Name = "RbtnC";
            RbtnC.Size = new Size(14, 13);
            RbtnC.TabIndex = 8;
            RbtnC.TabStop = true;
            RbtnC.UseVisualStyleBackColor = true;
            // 
            // lblD
            // 
            lblD.AutoSize = true;
            lblD.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblD.Location = new Point(13, 168);
            lblD.Name = "lblD";
            lblD.Size = new Size(26, 25);
            lblD.TabIndex = 7;
            lblD.Text = "D";
            // 
            // lblC
            // 
            lblC.AutoSize = true;
            lblC.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblC.Location = new Point(15, 137);
            lblC.Name = "lblC";
            lblC.Size = new Size(24, 25);
            lblC.TabIndex = 6;
            lblC.Text = "C";
            // 
            // RbtnB
            // 
            RbtnB.AutoSize = true;
            RbtnB.Location = new Point(45, 117);
            RbtnB.Name = "RbtnB";
            RbtnB.Size = new Size(14, 13);
            RbtnB.TabIndex = 5;
            RbtnB.TabStop = true;
            RbtnB.UseVisualStyleBackColor = true;
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblB.Location = new Point(15, 108);
            lblB.Name = "lblB";
            lblB.Size = new Size(24, 25);
            lblB.TabIndex = 4;
            lblB.Text = "B";
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblA.Location = new Point(14, 79);
            lblA.Name = "lblA";
            lblA.Size = new Size(25, 25);
            lblA.TabIndex = 3;
            lblA.Text = "A";
            // 
            // RbtnA
            // 
            RbtnA.AutoSize = true;
            RbtnA.Location = new Point(45, 88);
            RbtnA.Name = "RbtnA";
            RbtnA.Size = new Size(14, 13);
            RbtnA.TabIndex = 2;
            RbtnA.TabStop = true;
            RbtnA.UseVisualStyleBackColor = true;
            // 
            // btnStartQuiz
            // 
            btnStartQuiz.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            btnStartQuiz.Location = new Point(220, 141);
            btnStartQuiz.Name = "btnStartQuiz";
            btnStartQuiz.Size = new Size(158, 35);
            btnStartQuiz.TabIndex = 1;
            btnStartQuiz.Text = "Start Quiz";
            btnStartQuiz.UseVisualStyleBackColor = true;
            // 
            // btnQuizBack
            // 
            btnQuizBack.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuizBack.Location = new Point(6, 334);
            btnQuizBack.Name = "btnQuizBack";
            btnQuizBack.Size = new Size(161, 37);
            btnQuizBack.TabIndex = 0;
            btnQuizBack.Text = "Back";
            btnQuizBack.UseVisualStyleBackColor = true;
            // 
            // Chatbot
            // 
            Chatbot.Controls.Add(btnEnter);
            Chatbot.Controls.Add(txtUserInput);
            Chatbot.Controls.Add(RichTxtChatbot);
            Chatbot.Location = new Point(4, 24);
            Chatbot.Name = "Chatbot";
            Chatbot.Padding = new Padding(3);
            Chatbot.Size = new Size(635, 377);
            Chatbot.TabIndex = 3;
            Chatbot.Text = "Chatbot";
            Chatbot.UseVisualStyleBackColor = true;
            // 
            // btnEnter
            // 
            btnEnter.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnter.Location = new Point(374, 278);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(75, 34);
            btnEnter.TabIndex = 3;
            btnEnter.Text = "Enter";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // txtUserInput
            // 
            txtUserInput.BackColor = SystemColors.InactiveCaption;
            txtUserInput.Location = new Point(21, 286);
            txtUserInput.Name = "txtUserInput";
            txtUserInput.Size = new Size(308, 23);
            txtUserInput.TabIndex = 2;
            // 
            // RichTxtChatbot
            // 
            RichTxtChatbot.BackColor = SystemColors.ActiveCaption;
            RichTxtChatbot.Location = new Point(21, 6);
            RichTxtChatbot.Name = "RichTxtChatbot";
            RichTxtChatbot.ReadOnly = true;
            RichTxtChatbot.Size = new Size(545, 262);
            RichTxtChatbot.TabIndex = 1;
            RichTxtChatbot.Text = "";
            // 
            // ActivityLog
            // 
            ActivityLog.Controls.Add(ActivityListBox);
            ActivityLog.Location = new Point(4, 24);
            ActivityLog.Name = "ActivityLog";
            ActivityLog.Padding = new Padding(3);
            ActivityLog.Size = new Size(635, 377);
            ActivityLog.TabIndex = 4;
            ActivityLog.Text = "Activity Log";
            ActivityLog.UseVisualStyleBackColor = true;
            // 
            // ActivityListBox
            // 
            ActivityListBox.FormattingEnabled = true;
            ActivityListBox.ItemHeight = 15;
            ActivityListBox.Location = new Point(51, 34);
            ActivityListBox.Name = "ActivityListBox";
            ActivityListBox.Size = new Size(542, 304);
            ActivityListBox.TabIndex = 0;
            // 
            // Login
            // 
            Login.Controls.Add(btnLoginBack);
            Login.Controls.Add(btnUserLogin);
            Login.Controls.Add(lblLogin);
            Login.Controls.Add(lblPassword);
            Login.Controls.Add(lblUsername);
            Login.Controls.Add(txtPassword);
            Login.Controls.Add(TxtUserName);
            Login.Location = new Point(4, 24);
            Login.Name = "Login";
            Login.Padding = new Padding(3);
            Login.Size = new Size(635, 377);
            Login.TabIndex = 5;
            Login.Text = "Login";
            Login.UseVisualStyleBackColor = true;
            // 
            // btnLoginBack
            // 
            btnLoginBack.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoginBack.Location = new Point(456, 321);
            btnLoginBack.Name = "btnLoginBack";
            btnLoginBack.Size = new Size(149, 35);
            btnLoginBack.TabIndex = 6;
            btnLoginBack.Text = "Back";
            btnLoginBack.UseVisualStyleBackColor = true;
            btnLoginBack.Click += btnLoginBack_Click;
            // 
            // btnUserLogin
            // 
            btnUserLogin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserLogin.Location = new Point(44, 245);
            btnUserLogin.Name = "btnUserLogin";
            btnUserLogin.Size = new Size(149, 35);
            btnUserLogin.TabIndex = 5;
            btnUserLogin.Text = "Login";
            btnUserLogin.UseVisualStyleBackColor = true;
            btnUserLogin.Click += btnUserLogin_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Unispace", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(23, 16);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(170, 58);
            lblLogin.TabIndex = 4;
            lblLogin.Text = "Login";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(44, 178);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(44, 108);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(82, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username ";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(44, 201);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(149, 23);
            txtPassword.TabIndex = 1;
            // 
            // TxtUserName
            // 
            TxtUserName.Location = new Point(44, 131);
            TxtUserName.Name = "TxtUserName";
            TxtUserName.Size = new Size(149, 23);
            TxtUserName.TabIndex = 0;
            // 
            // SignUp
            // 
            SignUp.Controls.Add(lblSignup);
            SignUp.Controls.Add(txtSignupConfirmPass);
            SignUp.Controls.Add(txtSignupPassword);
            SignUp.Controls.Add(txtSignupName);
            SignUp.Controls.Add(txtSignupUsername);
            SignUp.Controls.Add(lblSignupConfirmPass);
            SignUp.Controls.Add(lblSignupPassword);
            SignUp.Controls.Add(lblName);
            SignUp.Controls.Add(lblUserSignup);
            SignUp.Controls.Add(btnUserBack);
            SignUp.Controls.Add(btnSignupConfirm);
            SignUp.Location = new Point(4, 24);
            SignUp.Name = "SignUp";
            SignUp.Padding = new Padding(3);
            SignUp.Size = new Size(635, 377);
            SignUp.TabIndex = 6;
            SignUp.Text = "SignUp";
            SignUp.UseVisualStyleBackColor = true;
            // 
            // lblSignup
            // 
            lblSignup.AutoSize = true;
            lblSignup.Font = new Font("Unispace", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignup.Location = new Point(6, 13);
            lblSignup.Name = "lblSignup";
            lblSignup.Size = new Size(199, 58);
            lblSignup.TabIndex = 10;
            lblSignup.Text = "SignUp";
            // 
            // txtSignupConfirmPass
            // 
            txtSignupConfirmPass.Location = new Point(37, 275);
            txtSignupConfirmPass.Name = "txtSignupConfirmPass";
            txtSignupConfirmPass.Size = new Size(149, 23);
            txtSignupConfirmPass.TabIndex = 9;
            // 
            // txtSignupPassword
            // 
            txtSignupPassword.Location = new Point(37, 217);
            txtSignupPassword.Name = "txtSignupPassword";
            txtSignupPassword.Size = new Size(149, 23);
            txtSignupPassword.TabIndex = 8;
            // 
            // txtSignupName
            // 
            txtSignupName.Location = new Point(37, 160);
            txtSignupName.Name = "txtSignupName";
            txtSignupName.Size = new Size(149, 23);
            txtSignupName.TabIndex = 7;
            // 
            // txtSignupUsername
            // 
            txtSignupUsername.Location = new Point(37, 105);
            txtSignupUsername.Name = "txtSignupUsername";
            txtSignupUsername.Size = new Size(149, 23);
            txtSignupUsername.TabIndex = 6;
            // 
            // lblSignupConfirmPass
            // 
            lblSignupConfirmPass.AutoSize = true;
            lblSignupConfirmPass.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignupConfirmPass.Location = new Point(37, 252);
            lblSignupConfirmPass.Name = "lblSignupConfirmPass";
            lblSignupConfirmPass.Size = new Size(137, 20);
            lblSignupConfirmPass.TabIndex = 5;
            lblSignupConfirmPass.Text = "Confirm Password";
            // 
            // lblSignupPassword
            // 
            lblSignupPassword.AutoSize = true;
            lblSignupPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignupPassword.Location = new Point(37, 194);
            lblSignupPassword.Name = "lblSignupPassword";
            lblSignupPassword.Size = new Size(76, 20);
            lblSignupPassword.TabIndex = 4;
            lblSignupPassword.Text = "Password";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(37, 137);
            lblName.Name = "lblName";
            lblName.Size = new Size(51, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name";
            // 
            // lblUserSignup
            // 
            lblUserSignup.AutoSize = true;
            lblUserSignup.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserSignup.Location = new Point(37, 82);
            lblUserSignup.Name = "lblUserSignup";
            lblUserSignup.Size = new Size(141, 20);
            lblUserSignup.TabIndex = 2;
            lblUserSignup.Text = "Create a Username";
            // 
            // btnUserBack
            // 
            btnUserBack.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserBack.Location = new Point(456, 321);
            btnUserBack.Name = "btnUserBack";
            btnUserBack.Size = new Size(149, 35);
            btnUserBack.TabIndex = 1;
            btnUserBack.Text = "Back";
            btnUserBack.UseVisualStyleBackColor = true;
            btnUserBack.Click += btnUserBack_Click;
            // 
            // btnSignupConfirm
            // 
            btnSignupConfirm.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignupConfirm.Location = new Point(29, 321);
            btnSignupConfirm.Name = "btnSignupConfirm";
            btnSignupConfirm.Size = new Size(149, 35);
            btnSignupConfirm.TabIndex = 0;
            btnSignupConfirm.Text = "Confirm";
            btnSignupConfirm.UseVisualStyleBackColor = true;
            btnSignupConfirm.Click += btnSignupConfirm_Click;
            // 
            // Welcome
            // 
            Welcome.Controls.Add(btnLogout);
            Welcome.Controls.Add(lblWelcome);
            Welcome.Location = new Point(4, 24);
            Welcome.Name = "Welcome";
            Welcome.Padding = new Padding(3);
            Welcome.Size = new Size(635, 377);
            Welcome.TabIndex = 7;
            Welcome.Text = "Welcome";
            Welcome.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(46, 320);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(149, 35);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Unispace", 23.9999962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(46, 79);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(157, 39);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // TaskList
            // 
            TaskList.Controls.Add(btnTaskListBack);
            TaskList.Location = new Point(4, 24);
            TaskList.Name = "TaskList";
            TaskList.Padding = new Padding(3);
            TaskList.Size = new Size(635, 377);
            TaskList.TabIndex = 8;
            TaskList.Text = "Task List";
            TaskList.UseVisualStyleBackColor = true;
            // 
            // btnTaskListBack
            // 
            btnTaskListBack.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaskListBack.Location = new Point(6, 327);
            btnTaskListBack.Name = "btnTaskListBack";
            btnTaskListBack.Size = new Size(127, 32);
            btnTaskListBack.TabIndex = 0;
            btnTaskListBack.Text = "Back";
            btnTaskListBack.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            btnHome.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(13, 145);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(127, 23);
            btnHome.TabIndex = 1;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // btnTaskReminder
            // 
            btnTaskReminder.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTaskReminder.Location = new Point(13, 174);
            btnTaskReminder.Name = "btnTaskReminder";
            btnTaskReminder.Size = new Size(127, 23);
            btnTaskReminder.TabIndex = 2;
            btnTaskReminder.Text = "Task and Reminders";
            btnTaskReminder.UseVisualStyleBackColor = true;
            // 
            // btnCybersecurityQuiz
            // 
            btnCybersecurityQuiz.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCybersecurityQuiz.Location = new Point(14, 203);
            btnCybersecurityQuiz.Name = "btnCybersecurityQuiz";
            btnCybersecurityQuiz.Size = new Size(126, 23);
            btnCybersecurityQuiz.TabIndex = 3;
            btnCybersecurityQuiz.Text = "Cybersecurity Quiz";
            btnCybersecurityQuiz.UseVisualStyleBackColor = true;
            // 
            // btnChatbot
            // 
            btnChatbot.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChatbot.Location = new Point(14, 232);
            btnChatbot.Name = "btnChatbot";
            btnChatbot.Size = new Size(126, 23);
            btnChatbot.TabIndex = 4;
            btnChatbot.Text = "Chatbot";
            btnChatbot.UseVisualStyleBackColor = true;
            btnChatbot.Click += btnChatbot_Click;
            // 
            // btnActivityLog
            // 
            btnActivityLog.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActivityLog.Location = new Point(14, 261);
            btnActivityLog.Name = "btnActivityLog";
            btnActivityLog.Size = new Size(126, 23);
            btnActivityLog.TabIndex = 5;
            btnActivityLog.Text = "Activity Log";
            btnActivityLog.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.Desktop;
            btnExit.FlatStyle = FlatStyle.System;
            btnExit.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(13, 415);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(126, 23);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pctboxLogo
            // 
            pctboxLogo.Image = (Image)resources.GetObject("pctboxLogo.Image");
            pctboxLogo.Location = new Point(30, 12);
            pctboxLogo.Name = "pctboxLogo";
            pctboxLogo.Size = new Size(99, 108);
            pctboxLogo.TabIndex = 7;
            pctboxLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.ActiveCaptionText;
            lblTitle.Font = new Font("Unispace", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(156, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 23);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "Cybersecurity Helper";
            // 
            // lblLogged
            // 
            lblLogged.AutoSize = true;
            lblLogged.BackColor = SystemColors.ActiveCaptionText;
            lblLogged.Font = new Font("Unispace", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogged.ForeColor = SystemColors.ControlLightLight;
            lblLogged.Location = new Point(13, 335);
            lblLogged.Name = "lblLogged";
            lblLogged.Size = new Size(70, 14);
            lblLogged.TabIndex = 9;
            lblLogged.Text = "logged in";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = SystemColors.ActiveCaptionText;
            lblDateTime.Font = new Font("Unispace", 6.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = SystemColors.ControlLightLight;
            lblDateTime.Location = new Point(588, 12);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(59, 11);
            lblDateTime.TabIndex = 10;
            lblDateTime.Text = "Date/Time";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(800, 450);
            Controls.Add(pctboxLogo);
            Controls.Add(lblDateTime);
            Controls.Add(lblLogged);
            Controls.Add(lblTitle);
            Controls.Add(btnExit);
            Controls.Add(btnActivityLog);
            Controls.Add(btnChatbot);
            Controls.Add(btnCybersecurityQuiz);
            Controls.Add(btnTaskReminder);
            Controls.Add(btnHome);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            Home.ResumeLayout(false);
            TaskReminder.ResumeLayout(false);
            CybersecurityQuiz.ResumeLayout(false);
            CybersecurityQuiz.PerformLayout();
            Chatbot.ResumeLayout(false);
            Chatbot.PerformLayout();
            ActivityLog.ResumeLayout(false);
            Login.ResumeLayout(false);
            Login.PerformLayout();
            SignUp.ResumeLayout(false);
            SignUp.PerformLayout();
            Welcome.ResumeLayout(false);
            Welcome.PerformLayout();
            TaskList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pctboxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Home;
        private TabPage TaskReminder;
        private TabPage CybersecurityQuiz;
        private TabPage Chatbot;
        private TabPage ActivityLog;
        private Button btnHome;
        private Button btnTaskReminder;
        private Button btnCybersecurityQuiz;
        private Button btnChatbot;
        private Button btnActivityLog;
        private Button btnExit;
        private PictureBox pctboxLogo;
        private Label lblTitle;
        private Label lblLogged;
        private System.Windows.Forms.Timer timer1;
        private Label lblDateTime;
        private Button btnSignUp;
        private Button btnLogin;
        private TabPage Login;
        private TabPage SignUp;
        private TabPage Welcome;
        private TabPage TaskList;
        private ListBox TaskListBox;
        private Button btnTaskListBack;
        private Button btnTaskList;
        private Button btnAddTask;
        private Button btnQuizBack;
        private Button btnEnter;
        private TextBox txtUserInput;
        private RichTextBox RichTxtChatbot;
        private RadioButton RbtnB;
        private Label lblB;
        private Label lblA;
        private RadioButton RbtnA;
        private Button btnStartQuiz;
        private Label lblScore;
        private Label lblAnswer;
        private Label lblQuestion;
        private RadioButton RbtnD;
        private RadioButton RbtnC;
        private Label lblD;
        private Label lblC;
        private Button btnRetry;
        private TextBox txtScore;
        private ListBox ActivityListBox;
        private Label lblPassword;
        private Label lblUsername;
        private TextBox txtPassword;
        private TextBox TxtUserName;
        private Button btnLoginBack;
        private Button btnUserLogin;
        private Label lblLogin;
        private Button btnUserBack;
        private Button btnSignupConfirm;
        private Label lblSignupConfirmPass;
        private Label lblSignupPassword;
        private Label lblName;
        private Label lblUserSignup;
        private Label lblSignup;
        private TextBox txtSignupConfirmPass;
        private TextBox txtSignupPassword;
        private TextBox txtSignupName;
        private TextBox txtSignupUsername;
        private Label lblWelcome;
        private Button btnLogout;
    }
}
