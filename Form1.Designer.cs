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
            Chatbot = new TabPage();
            btnEnter = new Button();
            txtUserInput = new TextBox();
            RichTxtChatbot = new RichTextBox();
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
            btnHome = new Button();
            btnChatbot = new Button();
            btnExit = new Button();
            pctboxLogo = new PictureBox();
            lblTitle = new Label();
            lblLogged = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lblDateTime = new Label();
            tabControl1.SuspendLayout();
            Home.SuspendLayout();
            Chatbot.SuspendLayout();
            Login.SuspendLayout();
            SignUp.SuspendLayout();
            Welcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctboxLogo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Home);
            tabControl1.Controls.Add(Chatbot);
            tabControl1.Controls.Add(Login);
            tabControl1.Controls.Add(SignUp);
            tabControl1.Controls.Add(Welcome);
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.Location = new Point(156, 42);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(733, 483);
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
            Home.Location = new Point(4, 5);
            Home.Name = "Home";
            Home.Padding = new Padding(3);
            Home.Size = new Size(725, 474);
            Home.TabIndex = 0;
            Home.Text = "Home";
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.LightBlue;
            btnSignUp.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignUp.Location = new Point(262, 194);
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
            btnLogin.Location = new Point(262, 108);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(183, 40);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Chatbot
            // 
            Chatbot.Controls.Add(btnEnter);
            Chatbot.Controls.Add(txtUserInput);
            Chatbot.Controls.Add(RichTxtChatbot);
            Chatbot.Location = new Point(4, 5);
            Chatbot.Name = "Chatbot";
            Chatbot.Padding = new Padding(3);
            Chatbot.Size = new Size(725, 474);
            Chatbot.TabIndex = 3;
            Chatbot.Text = "Chatbot";
            Chatbot.UseVisualStyleBackColor = true;
            // 
            // btnEnter
            // 
            btnEnter.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnter.Location = new Point(613, 396);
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
            txtUserInput.Location = new Point(21, 396);
            txtUserInput.Name = "txtUserInput";
            txtUserInput.Size = new Size(575, 23);
            txtUserInput.TabIndex = 2;
            // 
            // RichTxtChatbot
            // 
            RichTxtChatbot.BackColor = SystemColors.ActiveCaption;
            RichTxtChatbot.Location = new Point(21, 6);
            RichTxtChatbot.Name = "RichTxtChatbot";
            RichTxtChatbot.ReadOnly = true;
            RichTxtChatbot.Size = new Size(687, 365);
            RichTxtChatbot.TabIndex = 1;
            RichTxtChatbot.Text = "";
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
            Login.Location = new Point(4, 5);
            Login.Name = "Login";
            Login.Padding = new Padding(3);
            Login.Size = new Size(725, 474);
            Login.TabIndex = 5;
            Login.Text = "Login";
            Login.UseVisualStyleBackColor = true;
            // 
            // btnLoginBack
            // 
            btnLoginBack.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoginBack.Location = new Point(549, 400);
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
            SignUp.Location = new Point(4, 5);
            SignUp.Name = "SignUp";
            SignUp.Padding = new Padding(3);
            SignUp.Size = new Size(725, 474);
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
            btnUserBack.Location = new Point(549, 400);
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
            Welcome.Location = new Point(4, 5);
            Welcome.Name = "Welcome";
            Welcome.Padding = new Padding(3);
            Welcome.Size = new Size(725, 474);
            Welcome.TabIndex = 7;
            Welcome.Text = "Welcome";
            Welcome.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(46, 393);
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
            lblWelcome.Location = new Point(130, 183);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(157, 39);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnHome
            // 
            btnHome.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(12, 160);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(127, 34);
            btnHome.TabIndex = 1;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnChatbot
            // 
            btnChatbot.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChatbot.Location = new Point(14, 230);
            btnChatbot.Name = "btnChatbot";
            btnChatbot.Size = new Size(126, 34);
            btnChatbot.TabIndex = 4;
            btnChatbot.Text = "Chatbot";
            btnChatbot.UseVisualStyleBackColor = true;
            btnChatbot.Click += btnChatbot_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.Desktop;
            btnExit.FlatStyle = FlatStyle.System;
            btnExit.Font = new Font("Ebrima", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(12, 478);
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
            lblLogged.Location = new Point(14, 311);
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
            lblDateTime.Location = new Point(709, 12);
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
            ClientSize = new Size(901, 537);
            Controls.Add(pctboxLogo);
            Controls.Add(lblDateTime);
            Controls.Add(lblLogged);
            Controls.Add(lblTitle);
            Controls.Add(btnExit);
            Controls.Add(btnChatbot);
            Controls.Add(btnHome);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            Home.ResumeLayout(false);
            Chatbot.ResumeLayout(false);
            Chatbot.PerformLayout();
            Login.ResumeLayout(false);
            Login.PerformLayout();
            SignUp.ResumeLayout(false);
            SignUp.PerformLayout();
            Welcome.ResumeLayout(false);
            Welcome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctboxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Home;
        private TabPage Chatbot;
        private Button btnHome;
        private Button btnChatbot;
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
        private Button btnEnter;
        private TextBox txtUserInput;
        private RichTextBox RichTxtChatbot;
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
