using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ST10444262_Part3.Backend.Chatbot
{
    internal class Background
    {
        //------------------------------------------------------------------------------------------//
        //Default constructor
        public Background()
        {

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Shows the menu
        /// </summary>
        public void ShowMenu(RichTextBox outputBox)
        {
            
            //Chatbot logo
            outputBox.SelectionColor = Color.DarkCyan;
            outputBox.AppendText("╔══════════════════════════════════════════════╗\n");
            outputBox.AppendText("║     Welcome to your CyberSecurity ChatBot!   ║\n");
            outputBox.AppendText("╠══════════════════════════════════════════════╣\n");
            outputBox.AppendText("║  Feel free to ask me about phishing emails,  ║\n");
            outputBox.AppendText("║  safe password practices or recognising      ║\n");
            outputBox.AppendText("║  suspicious links and other cybersecurity    ║\n");
            outputBox.AppendText("║  topics.  \u2193                             ║\n");
            outputBox.AppendText("╚══════════════════════════════════════════════╝\n\n");
            outputBox.SelectionColor = outputBox.ForeColor;


            //Call the Play both audio methods
            PlayWelcome();
            PlayJingle();


            //Create Worker Object 
            Worker myWorker = new Worker();

        }
        //------------------------------------------------------------------------------------------//
        private SoundPlayer _welcomePlayer;
        /// <summary>
        /// Play welcome audio file (.wav)
        /// </summary>
        private void PlayWelcome()
        {

            //Dynamic audio file path can work regardless of which device
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "1 Chatbot Welcome (Ava).wav");

            //Check if file exists
            if (File.Exists(filePath))
            {
                Task.Run(() =>
                {
                    using (SoundPlayer bot = new SoundPlayer(filePath))
                    {
                        bot.PlaySync(); // Blocks, but now in background
                    }
                });
            }
            else
            {
                //Output error message if not found
                MessageBox.Show("Welcome Audio .wav does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Plays jingle throughout the chatbot
        /// </summary>
        private void PlayJingle()
        {
            //Dynamic audio file path can work regardless of which device
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Jingle.wav");

            //Check if file exists
            if (File.Exists(filePath))
            {

                //Create a new soundPlayer object and pass the file location through it
                SoundPlayer bot = new SoundPlayer(filePath);

                //Load the audio file
                bot.Load();

                //play task in the background
                Task.Run(() => bot.PlayLooping());
            }
            else
            {
                //Output error message if not found
                MessageBox.Show("ingle Audio .wav does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
//---------------------END OF FILE------------------------------------------------------------------//