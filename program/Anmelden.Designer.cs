namespace Event_Map
{
    partial class Anmelden
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AnmeldButton = new Button();
            AbbrechenButton = new Button();
            EMailadresseLabel = new Label();
            PasswortLabel = new Label();
            EMailadresseTextBox = new TextBox();
            PasswortTextBox = new TextBox();
            SuspendLayout();
            // 
            // AnmeldButton
            // 
            AnmeldButton.Location = new Point(10, 227);
            AnmeldButton.Margin = new Padding(2);
            AnmeldButton.Name = "AnmeldButton";
            AnmeldButton.Size = new Size(90, 27);
            AnmeldButton.TabIndex = 0;
            AnmeldButton.Text = "Anmelden";
            AnmeldButton.UseVisualStyleBackColor = true;
            AnmeldButton.Click += AnmeldButton_Click;
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(386, 227);
            AbbrechenButton.Margin = new Padding(2);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(90, 27);
            AbbrechenButton.TabIndex = 1;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            AbbrechenButton.Click += AbbrechenButton_Click;
            // 
            // EMailadresseLabel
            // 
            EMailadresseLabel.AutoSize = true;
            EMailadresseLabel.Location = new Point(170, 29);
            EMailadresseLabel.Margin = new Padding(2, 0, 2, 0);
            EMailadresseLabel.Name = "EMailadresseLabel";
            EMailadresseLabel.Size = new Size(171, 20);
            EMailadresseLabel.TabIndex = 2;
            EMailadresseLabel.Text = "E-Mailadresse eingeben:";
            EMailadresseLabel.Click += EMailadresseLabel_Click;
            // 
            // PasswortLabel
            // 
            PasswortLabel.AutoSize = true;
            PasswortLabel.Location = new Point(186, 118);
            PasswortLabel.Margin = new Padding(2, 0, 2, 0);
            PasswortLabel.Name = "PasswortLabel";
            PasswortLabel.Size = new Size(135, 20);
            PasswortLabel.TabIndex = 3;
            PasswortLabel.Text = "Passwort eingeben:";
            // 
            // EMailadresseTextBox
            // 
            EMailadresseTextBox.Location = new Point(191, 61);
            EMailadresseTextBox.Margin = new Padding(2);
            EMailadresseTextBox.Name = "EMailadresseTextBox";
            EMailadresseTextBox.PlaceholderText = "Email eingeben";
            EMailadresseTextBox.Size = new Size(121, 27);
            EMailadresseTextBox.TabIndex = 4;
            // 
            // PasswortTextBox
            // 
            PasswortTextBox.Location = new Point(191, 150);
            PasswortTextBox.Margin = new Padding(2);
            PasswortTextBox.Name = "PasswortTextBox";
            PasswortTextBox.PlaceholderText = "Psaawort";
            PasswortTextBox.Size = new Size(121, 27);
            PasswortTextBox.TabIndex = 5;
            PasswortTextBox.UseSystemPasswordChar = true;
            // 
            // Anmelden
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(485, 282);
            Controls.Add(PasswortTextBox);
            Controls.Add(EMailadresseTextBox);
            Controls.Add(PasswortLabel);
            Controls.Add(EMailadresseLabel);
            Controls.Add(AbbrechenButton);
            Controls.Add(AnmeldButton);
            Margin = new Padding(2);
            Name = "Anmelden";
            Text = "Anmelden";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AnmeldButton;
        private Button AbbrechenButton;
        private Label EMailadresseLabel;
        private Label PasswortLabel;
        private TextBox EMailadresseTextBox;
        private TextBox PasswortTextBox;
    }
}