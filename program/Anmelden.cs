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
        internal RegisteredUser LoggedInUser { get; private set; }
        public Anmelden()
        {
            InitializeComponent();
        }


        private void EMailadresseLabel_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the login button click. Retrieves user credentials from the database and verifies the password hash.
        /// Assumes controls are named EmailTextBox and PasswordTextBox.
        /// </summary>
        private void AnmeldButton_Click(object sender, EventArgs e)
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
                        //MessageBox.Show($"Login successful! Welcome back, {credentials.name} ({credentials.role}).", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        string role = credentials.role; // Angenommen, das Feld existiert

                        // 1. if its admin :
                        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            // take that user as admin and make a new admin constroctur
                            LoggedInUser = new Admin(
                                credentials.userId,
                                credentials.name,
                                email,
                                credentials.storedHash
                            );
                        }
                        else
                        {
                            // for a normal user (not admin)
                            LoggedInUser = new RegisteredUser(
                                credentials.userId,
                                credentials.name,
                                email,
                                credentials.storedHash,
                                role 
                            );
                        }

                        DialogResult = DialogResult.OK;
                        Close();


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

            DialogResult = DialogResult.Cancel;
            Close();
        }


    }
}
