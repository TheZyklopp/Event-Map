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
        /// Handles the login button click. Uses the unified LoginUser method to verify credentials 
        /// and retrieve the correct RegisteredUser or Admin object.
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

            // 2. Instantiate the Database Manager
            try
            {
                IUserDatabase userManager = new UserDatabaseManager();

                // 3. USE THE UNIFIED LOGIN METHOD: This single call handles:
                //    a) Retrieving UserId, Hash, Role from DB.
                //    b) Verifying the password hash.
                //    c) Creating the correct object (RegisteredUser or Admin) via LoadUser(userId).
                RegisteredUser loggedInUser = userManager.LoginUser(email, password);

                if (loggedInUser != null)
                {
                    // 4. LOGIN SUCCESSFUL
                    MessageBox.Show($"Login successful! Welcome back, {loggedInUser.Name} ({loggedInUser.GetRole()}).", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. CRITICAL STEP: OPEN MAIN FORM AND PASS THE USER OBJECT
                    // Pass the fully loaded object to the main application for session and RBAC management.

                    // Beispiel: Angenommen, Ihre Hauptform heißt MapMainForm
                    // var mainForm = new MapMainForm(loggedInUser);
                    // mainForm.Show();

                        LoggedInUser = new RegisteredUser
                        {
                            UserId = credentials.userId,      // kommt aus GetUserCredentialsByEmail
                            Name = credentials.name,
                            Email = email,
                            PasswordHash = credentials.storedHash
                            // joinedEvents bleibt erstmal leer – ist für Event-Anmeldung egal
                        };

                        DialogResult = DialogResult.OK;
                        Close();
                        // TODO: Here, open the main application form (e.g., MapController) 
                        // and pass the UserId or the whole user object for session management.
                        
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
                    this.Close();
                }
                else
                {
                    // Login failed (User not found OR Password incorrect)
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