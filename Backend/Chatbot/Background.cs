using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ST10444262_Part3.Backend.Chatbot
{
    internal class Background
    {
        //create soundplayer
        private SoundPlayer _jinglePlayer;
        private SoundPlayer _welcomePlayer;
        //------------------------------------------------------------------------------------------//
        //Default constructor
        public Background()
        {

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Shows the menu
        /// </summary>
        public void ShowMenu(RichTextBox outputBox, bool flag)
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

            //ensures audio is only played once when the user opens the chatbot closes and returns
            if (flag == false)
            {
                //Call the PlayWelcome audio method
                PlayWelcome();
            }
            //Call the PlayJingle audio method
            PlayJingle();

            //Create Worker Object 
            Worker myWorker = new Worker();

        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Play welcome audio file (.wav)
        /// </summary>
        private void PlayWelcome()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "ST10444262_Part3.ChatbotWelcome.wav";

            Stream? Stream = assembly.GetManifestResourceStream(resourceName);

            if (Stream != null)
            {
                _welcomePlayer = new SoundPlayer(Stream);
                Task.Run(() => _welcomePlayer.PlaySync());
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
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "ST10444262_Part3.Jingle.wav";

            Stream? stream = assembly.GetManifestResourceStream(resourceName);

            if (stream != null)
            {
                _jinglePlayer = new SoundPlayer(stream);
                Task.Run(() => _jinglePlayer.PlayLooping());
            }
            else
            {
                MessageBox.Show("Jingle audio resource not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stops the jingle/Welcome audio.
        /// </summary>
        public void StopJingle()
        {
            _jinglePlayer?.Stop();
            _welcomePlayer?.Stop();
        }
    }
}
//---------------------END OF FILE------------------------------------------------------------------//