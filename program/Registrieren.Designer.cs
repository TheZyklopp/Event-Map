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
            NameTextBox.Location = new Point(195, 44);
            NameTextBox.Margin = new Padding(2);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(121, 27);
            NameTextBox.TabIndex = 0;
            NameTextBox.Text = "Name...";
            NameTextBox.Enter += NameTextBox_Enter;
            NameTextBox.Leave += NameTextBox_Leave;
            // 
            // EMailTextBox
            // 
            EMailTextBox.Location = new Point(195, 118);
            EMailTextBox.Margin = new Padding(2);
            EMailTextBox.Name = "EMailTextBox";
            EMailTextBox.Size = new Size(121, 27);
            EMailTextBox.TabIndex = 1;
            EMailTextBox.Text = "E-Mail...";
            EMailTextBox.Enter += EMailTextBox_Enter;
            EMailTextBox.Leave += EMailTextBox_Leave;
            // 
            // PassTextBox
            // 
            PassTextBox.Location = new Point(195, 193);
            PassTextBox.Margin = new Padding(2);
            PassTextBox.Name = "PassTextBox";
            PassTextBox.Size = new Size(121, 27);
            PassTextBox.TabIndex = 2;
            PassTextBox.Text = "Passwort...";
            PassTextBox.Enter += PassTextBox_Enter;
            PassTextBox.Leave += PassTextBox_Leave;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(195, 14);
            NameLabel.Margin = new Padding(2, 0, 2, 0);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(118, 20);
            NameLabel.TabIndex = 3;
            NameLabel.Text = "Name eingeben:";
            // 
            // EMailLabel
            // 
            EMailLabel.AutoSize = true;
            EMailLabel.Location = new Point(195, 89);
            EMailLabel.Margin = new Padding(2, 0, 2, 0);
            EMailLabel.Name = "EMailLabel";
            EMailLabel.Size = new Size(171, 20);
            EMailLabel.TabIndex = 4;
            EMailLabel.Text = "E-Mailadresse eingeben:";
            // 
            // PassLabel
            // 
            PassLabel.AutoSize = true;
            PassLabel.Location = new Point(195, 163);
            PassLabel.Margin = new Padding(2, 0, 2, 0);
            PassLabel.Name = "PassLabel";
            PassLabel.Size = new Size(135, 20);
            PassLabel.TabIndex = 5;
            PassLabel.Text = "Passwort eingeben:";
            // 
            // RegistButton
            // 
            RegistButton.Location = new Point(10, 230);
            RegistButton.Margin = new Padding(2);
            RegistButton.Name = "RegistButton";
            RegistButton.Size = new Size(90, 27);
            RegistButton.TabIndex = 6;
            RegistButton.Text = "Registrieren";
            RegistButton.UseVisualStyleBackColor = true;
            RegistButton.Click += RegistButton_Click;
            // 
            // AbbButton
            // 
            AbbButton.Location = new Point(386, 230);
            AbbButton.Margin = new Padding(2);
            AbbButton.Name = "AbbButton";
            AbbButton.Size = new Size(90, 27);
            AbbButton.TabIndex = 7;
            AbbButton.Text = "Abbrechen";
            AbbButton.UseVisualStyleBackColor = true;
            AbbButton.Click += AbbButton_Click;
            // 
            // Registrieren
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(485, 282);
            Controls.Add(AbbButton);
            Controls.Add(RegistButton);
            Controls.Add(PassLabel);
            Controls.Add(EMailLabel);
            Controls.Add(NameLabel);
            Controls.Add(PassTextBox);
            Controls.Add(EMailTextBox);
            Controls.Add(NameTextBox);
            Margin = new Padding(2);
            Name = "Registrieren";
            Text = "Registrieren";
            Load += Registrieren_Load;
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

