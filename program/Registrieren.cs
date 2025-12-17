using Microsoft.Data.SqlClient; 
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows.Forms;

namespace Event_Map
{
    public partial class Registrieren : Form
    {
        public Registrieren()
        {
            InitializeComponent();
        }


        internal RegisteredUser NewRegisteredUser { get; private set; }
        //Gemini : wie laesst man den infotext in den textbox verschwinden beim draufklicken?
        // Konstanten für die Platzhalter-Texte

        private const string NamePlaceholder = "Name...";
        private const string EmailPlaceholder = "E-Mail...";
        private const string PasswordPlaceholder = "Passwort...";




        private void Registrieren_Load(object sender, EventArgs e)
        {
            // Setze die initialen Platzhalter für alle Felder beim Start
            SetPlaceholderInitial(NameTextBox, NamePlaceholder, false);
            SetPlaceholderInitial(EMailTextBox, EmailPlaceholder, false);
            SetPlaceholderInitial(PassTextBox, PasswordPlaceholder, true);
        }
        private void SetPlaceholderInitial(TextBox tb, string placeholder, bool isPassword)
        {
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;
            tb.UseSystemPasswordChar = false;
        }

        //remove the infotext from the place holder
        private void RemovePlaceholder(TextBox tb, string placeholder, bool isPassword)
        {
            if (tb.Text == placeholder)
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;

                if (isPassword)
                {
                    tb.UseSystemPasswordChar = true;
                }
            }
        }

        // ----------------------------------------------------
        // EVENT HANDLER (ENTER / LEAVE)
        // ----------------------------------------------------

        // ----------------- NAME TEXTBOX -----------------
        private void NameTextBox_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(NameTextBox, NamePlaceholder, false);
        }

        private void NameTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                SetPlaceholderInitial(NameTextBox, NamePlaceholder, false);
            }
        }

        // ----------------- EMAIL TEXTBOX -----------------
        private void EMailTextBox_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(EMailTextBox, EmailPlaceholder, false);
        }

        private void EMailTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EMailTextBox.Text))
            {
                SetPlaceholderInitial(EMailTextBox, EmailPlaceholder, false);
            }
        }

        // ----------------- PASS TEXTBOX -----------------
        private void PassTextBox_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(PassTextBox, PasswordPlaceholder, true);
        }

        private void PassTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PassTextBox.Text))
            {
                SetPlaceholderInitial(PassTextBox, PasswordPlaceholder, true);
            }
        }
        /// <summary>
        /// Handles the click event for the registration confirmation button.
        /// It validates input, hashes the password, creates the user object, and saves it to the database.
        /// </summary>
        private void RegistButton_Click(object sender, EventArgs e)
        {
             // 1. Read data from the GUI input fields
            string name = NameTextBox.Text;
            string email = EMailTextBox.Text;
            string password = PassTextBox.Text; // Plaintext password



            // Basic client-side validation
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields (Name, Email, Password).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (name == NamePlaceholder || email == EmailPlaceholder || password == PasswordPlaceholder)
            {
                MessageBox.Show("Please enter valid data in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Checks if it is a real email format
            var Checkemail = new EmailAddressAttribute();
            if(!Checkemail.IsValid(email) ) {
                MessageBox.Show("your email is not in the right Format ", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            // 2. Hash the password (CRITICAL SECURITY STEP!)
            try
            {

                IUserDatabase userManager = new UserDatabaseManager();




                // Requires the HashProvider class to be implemented (e.g., using BCrypt.Net)
                string passwordHash = HashProvider.HashPassword(password);



                // 3. Create the RegisteredUser object (Model)
                var newUser = new RegisteredUser()
                {
                    Name = name,
                    Email = email,
                    PasswordHash = passwordHash
                };

                // 4. Call the Database Manager to save the user

                bool success = userManager.SaveUser(newUser);

                if (success)
                {
                    // The manager has successfully inserted the user and written the new UserId back into the newUser object.
                    //MessageBox.Show($"Registration successful! Welcome, {newUser.Name}. ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // save the new user object in the system
                    this.NewRegisteredUser = newUser;

                    
                    this.DialogResult = DialogResult.OK;


                    // Close the registration window and potentially open the main application window
                    this.Close();
                }
                else
                {
                    // This typically handles database errors like unique constraint violation (Email already exists)
                    MessageBox.Show("Registration failed. The email might already be in use, or a database connection error occurred.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors (e.g., database connection failure, hashing error)
                MessageBox.Show($"An unexpected error occurred during registration: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                System.Diagnostics.Debug.WriteLine($"Error in registration process: {ex}");
            }
        }

        /// <summary>
        /// Handles the click event for the cancel button and closes the form immediately.
        /// </summary>
        private void AbbButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}