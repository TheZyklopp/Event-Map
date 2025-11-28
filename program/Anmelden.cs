//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Event_Map
//{
//    public partial class Anmelden : Form
//    {
//        public Anmelden()
//        {
//            InitializeComponent();
//        }

//        private void EMailadresseLabel_Click(object sender, EventArgs e)
//        {

//        }

//        private void AbbrechenButton_Click(object sender, EventArgs e)
//        {

//        }
//    }
//}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Map
{
    public partial class Anmelden : Form
    {
        public Anmelden()
        {
            InitializeComponent();
        }

        private void EMailadresseLabel_Click(object sender, EventArgs e)
        {
            // Event handler for the label (usually left empty)
        }

        /// <summary>
        /// Handles the login button click. Retrieves user credentials from the database and verifies the password hash.
        /// Assumes controls are named EmailTextBox and PasswordTextBox.
        /// </summary>
        private void AnmeldenButton_Click(object sender, EventArgs e)
        {
            // 1. Read data from the GUI input fields
            string email = EMailadresseTextBox.Text;
            string password = PasswortTextBox.Text; // Plaintext password

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Instantiate the Database Manager and retrieve stored credentials
            try
            {
                IUserDatabase userManager = new UserDatabaseManager();

                // Get UserId, stored Hash, Role, and Name from the database
                var credentials = userManager.GetUserCredentialsByEmail(email);

                if (credentials.success)
                {
                    // 3. Verify the password hash (CRITICAL SECURITY STEP!)
                    // Compares the entered password against the stored hash.
                    bool isPasswordValid = HashProvider.VerifyPassword(password, credentials.storedHash);

                    if (isPasswordValid)
                    {
                        // 4. LOGIN SUCCESSFUL
                        MessageBox.Show($"Login successful! Welcome back, {credentials.name} ({credentials.role}).", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // TODO: Here, open the main application form (e.g., MapController) 
                        // and pass the UserId or the whole user object for session management.
                        this.Close();
                    }
                    else
                    {
                        // Password hash does not match
                        MessageBox.Show("Invalid email or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // User (Email) was not found in the database
                    MessageBox.Show("Invalid email or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors (e.g., database connection failure)
                MessageBox.Show($"An unexpected error occurred during login: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                System.Diagnostics.Debug.WriteLine($"Error during login process: {ex}");
            }
        }

        /// <summary>
        /// Closes the login form when the cancel button is clicked.
        /// </summary>
        private void AbbrechenButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EMailadresseTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}