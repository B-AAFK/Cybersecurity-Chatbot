using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.Home
{
    internal class SignUp
    {
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Check if the fields are not null
        /// </summary>
        /// <param name="Input"></param>
        /// <returns></returns>
        private bool CheckEmpty(String Input)
        {
            //checks if the user has entered something that isn't null or 
            if (string.IsNullOrWhiteSpace(Input))
            {
                MessageBox.Show("You have left a field/s out please fill in to continue", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            return true;
        }

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Checks if all fields have been filled in and that the passwords are matching
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Name"></param>
        /// <param name="Password"></param>
        /// <param name="ConfirmPassword"></param>
        /// <returns></returns>
        public bool SignupUser(String UserName, String Name, String Password, String ConfirmPassword)
        {
            //Checks that all fields are filled
            if (!CheckEmpty(UserName) || !CheckEmpty(Name) || !CheckEmpty(Password) || !CheckEmpty(ConfirmPassword))
            {
                return false;
            }
            // Check if passwords match
            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Passwords do not match. Please try again.", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            //if all passed then return true
            return true;
        }
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Populates a Json file with the user data to sign in again
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        public void PopulateUser(string username, String name, string password)
        {
            string filePath = "user_data.json";

            // Create a new user object
            var user = new UserData
            {
                User = username,
                Name = name,
                Password = password
            };

            List<UserData> users;

            // Check if file exists and load existing users
            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);
                try
                {
                    users = JsonSerializer.Deserialize<List<UserData>>(existingJson) ?? new List<UserData>();
                }
                catch
                {
                    // Fallback if file is corrupted or not a list
                    users = new List<UserData>();
                }
            }
            else
            {
                users = new List<UserData>();
            }

            // Add new user
            users.Add(user);

            // Serialize and save
            string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, updatedJson);
        }

    }
}
//---------------------END OF FILE------------------------------------------------------------------//