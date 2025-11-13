namespace Event_Map
{
    partial class Registrieren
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
            NameTextBox = new TextBox();
            EMailTextBox = new TextBox();
            PassTextBox = new TextBox();
            NameLabel = new Label();
            EMailLabel = new Label();
            PassLabel = new Label();
            RegistButton = new Button();
            AbbButton = new Button();
            SuspendLayout();
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(244, 55);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(150, 31);
            NameTextBox.TabIndex = 0;
            NameTextBox.Text = "Name...";
            // 
            // EMailTextBox
            // 
            EMailTextBox.Location = new Point(244, 148);
            EMailTextBox.Name = "EMailTextBox";
            EMailTextBox.Size = new Size(150, 31);
            EMailTextBox.TabIndex = 1;
            EMailTextBox.Text = "E-Mail...";
            // 
            // PassTextBox
            // 
            PassTextBox.Location = new Point(244, 241);
            PassTextBox.Name = "PassTextBox";
            PassTextBox.Size = new Size(150, 31);
            PassTextBox.TabIndex = 2;
            PassTextBox.Text = "Passwort...";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(244, 18);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(141, 25);
            NameLabel.TabIndex = 3;
            NameLabel.Text = "Name eingeben:";
            // 
            // EMailLabel
            // 
            EMailLabel.AutoSize = true;
            EMailLabel.Location = new Point(244, 111);
            EMailLabel.Name = "EMailLabel";
            EMailLabel.Size = new Size(203, 25);
            EMailLabel.TabIndex = 4;
            EMailLabel.Text = "E-Mailadresse eingeben:";
            // 
            // PassLabel
            // 
            PassLabel.AutoSize = true;
            PassLabel.Location = new Point(244, 204);
            PassLabel.Name = "PassLabel";
            PassLabel.Size = new Size(164, 25);
            PassLabel.TabIndex = 5;
            PassLabel.Text = "Passwort eingeben:";
            // 
            // RegistButton
            // 
            RegistButton.Location = new Point(12, 288);
            RegistButton.Name = "RegistButton";
            RegistButton.Size = new Size(112, 34);
            RegistButton.TabIndex = 6;
            RegistButton.Text = "Registrieren";
            RegistButton.UseVisualStyleBackColor = true;
            // 
            // AbbButton
            // 
            AbbButton.Location = new Point(482, 288);
            AbbButton.Name = "AbbButton";
            AbbButton.Size = new Size(112, 34);
            AbbButton.TabIndex = 7;
            AbbButton.Text = "Abbrechen";
            AbbButton.UseVisualStyleBackColor = true;
            // 
            // Registrieren
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(606, 352);
            Controls.Add(AbbButton);
            Controls.Add(RegistButton);
            Controls.Add(PassLabel);
            Controls.Add(EMailLabel);
            Controls.Add(NameLabel);
            Controls.Add(PassTextBox);
            Controls.Add(EMailTextBox);
            Controls.Add(NameTextBox);
            Name = "Registrieren";
            Text = "Registrieren";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameTextBox;
        private TextBox EMailTextBox;
        private TextBox PassTextBox;
        private Label NameLabel;
        private Label EMailLabel;
        private Label PassLabel;
        private Button RegistButton;
        private Button AbbButton;
    }
}