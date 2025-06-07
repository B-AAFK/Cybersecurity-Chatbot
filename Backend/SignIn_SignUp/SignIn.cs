using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Home
{
    internal class SignIn
    {
        /// <summary>
        /// Signs the user in if their input matches the data in the json
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Login(string username, string password, out string name)
        {
            name = string.Empty; // Initialize the output

            string filePath = "user_data.json";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No users found. Please sign up first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var users = JsonSerializer.Deserialize<List<UserData>>(json);

                //Checks if the username and password match
                var match = users.FirstOrDefault(u => u.User == username && u.Password == password);

                if (match != null)
                {
                    // Return the name of the matched user
                    name = match.Name; 
                    return true;
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading user data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }
}

//---------------------END OF FILE------------------------------------------------------------------//