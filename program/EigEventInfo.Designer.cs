namespace Event_Map
{
    partial class EigEventInfo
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
            AnmeldenButton = new Button();
            TeilenButton = new Button();
            InfoTextBox = new TextBox();
            SchliessenButton = new Button();
            SuspendLayout();
            // 
            // AnmeldenButton
            // 
            AnmeldenButton.Location = new Point(124, 395);
            AnmeldenButton.Name = "AnmeldenButton";
            AnmeldenButton.Size = new Size(146, 43);
            AnmeldenButton.TabIndex = 0;
            AnmeldenButton.Text = "Anmelden";
            AnmeldenButton.UseVisualStyleBackColor = true;
            AnmeldenButton.Click += AnmeldenButton_Click;
            // 
            // TeilenButton
            // 
            TeilenButton.Location = new Point(124, 474);
            TeilenButton.Name = "TeilenButton";
            TeilenButton.Size = new Size(146, 43);
            TeilenButton.TabIndex = 1;
            TeilenButton.Text = "Teilen";
            TeilenButton.UseVisualStyleBackColor = true;
            // 
            // InfoTextBox
            // 
            InfoTextBox.Location = new Point(16, 16);
            InfoTextBox.Multiline = true;
            InfoTextBox.Name = "InfoTextBox";
            InfoTextBox.Size = new Size(345, 340);
            InfoTextBox.TabIndex = 3;
            InfoTextBox.Text = "Hier kommen die Event Infos rein";
            InfoTextBox.TextChanged += InfoTextBox_TextChanged;
            // 
            // SchliessenButton
            // 
            SchliessenButton.Location = new Point(124, 550);
            SchliessenButton.Name = "SchliessenButton";
            SchliessenButton.Size = new Size(146, 43);
            SchliessenButton.TabIndex = 4;
            SchliessenButton.Text = "Schließen";
            SchliessenButton.UseVisualStyleBackColor = true;
            SchliessenButton.Click += SchliessenButton_Click;
            // 
            // EigEventInfo
            // 
            AutoScaleDimensions = new SizeF(192F, 192F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(385, 621);
            Controls.Add(SchliessenButton);
            Controls.Add(InfoTextBox);
            Controls.Add(TeilenButton);
            Controls.Add(AnmeldenButton);
            Name = "EigEventInfo";
            Text = "EigEventInfo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AnmeldenButton;
        private Button TeilenButton;
        private TextBox InfoTextBox;
        private Button SchliessenButton;
    }
}