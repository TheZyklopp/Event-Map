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
            AnmeldButton.Location = new Point(12, 284);
            AnmeldButton.Name = "AnmeldButton";
            AnmeldButton.Size = new Size(112, 34);
            AnmeldButton.TabIndex = 0;
            AnmeldButton.Text = "Anmelden";
            AnmeldButton.UseVisualStyleBackColor = true;
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(482, 284);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(112, 34);
            AbbrechenButton.TabIndex = 1;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            // 
            // EMailadresseLabel
            // 
            EMailadresseLabel.AutoSize = true;
            EMailadresseLabel.Location = new Point(213, 36);
            EMailadresseLabel.Name = "EMailadresseLabel";
            EMailadresseLabel.Size = new Size(203, 25);
            EMailadresseLabel.TabIndex = 2;
            EMailadresseLabel.Text = "E-Mailadresse eingeben:";
            EMailadresseLabel.Click += EMailadresseLabel_Click;
            // 
            // PasswortLabel
            // 
            PasswortLabel.AutoSize = true;
            PasswortLabel.Location = new Point(232, 148);
            PasswortLabel.Name = "PasswortLabel";
            PasswortLabel.Size = new Size(164, 25);
            PasswortLabel.TabIndex = 3;
            PasswortLabel.Text = "Passwort eingeben:";
            // 
            // EMailadresseTextBox
            // 
            EMailadresseTextBox.Location = new Point(239, 76);
            EMailadresseTextBox.Name = "EMailadresseTextBox";
            EMailadresseTextBox.Size = new Size(150, 31);
            EMailadresseTextBox.TabIndex = 4;
            EMailadresseTextBox.Text = "E-Mail...";
            // 
            // PasswortTextBox
            // 
            PasswortTextBox.Location = new Point(239, 188);
            PasswortTextBox.Name = "PasswortTextBox";
            PasswortTextBox.Size = new Size(150, 31);
            PasswortTextBox.TabIndex = 5;
            PasswortTextBox.Text = "Passwort...";
            // 
            // Anmelden
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(606, 352);
            Controls.Add(PasswortTextBox);
            Controls.Add(EMailadresseTextBox);
            Controls.Add(PasswortLabel);
            Controls.Add(EMailadresseLabel);
            Controls.Add(AbbrechenButton);
            Controls.Add(AnmeldButton);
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