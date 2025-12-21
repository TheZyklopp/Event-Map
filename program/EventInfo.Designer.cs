namespace Event_Map
{
    partial class EventInfo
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
            EventInfoTextBox = new TextBox();
            TeilenButton = new Button();
            SchließenButton = new Button();
            Loeschen = new Button();
            SuspendLayout();
            // 
            // EventInfoTextBox
            // 
            EventInfoTextBox.Location = new Point(10, 20);
            EventInfoTextBox.Margin = new Padding(2, 2, 2, 2);
            EventInfoTextBox.Multiline = true;
            EventInfoTextBox.Name = "EventInfoTextBox";
            EventInfoTextBox.ScrollBars = ScrollBars.Both;
            EventInfoTextBox.Size = new Size(245, 170);
            EventInfoTextBox.TabIndex = 0;
            EventInfoTextBox.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n\r\n";
            EventInfoTextBox.TextChanged += EventInfoTextBox_TextChanged;
            // 
            // TeilenButton
            // 
            TeilenButton.Location = new Point(86, 249);
            TeilenButton.Margin = new Padding(2, 2, 2, 2);
            TeilenButton.Name = "TeilenButton";
            TeilenButton.Size = new Size(91, 27);
            TeilenButton.TabIndex = 1;
            TeilenButton.Text = "Teilen";
            TeilenButton.UseVisualStyleBackColor = true;
            TeilenButton.Click += TeilenButton_Click;
            // 
            // SchließenButton
            // 
            SchließenButton.Location = new Point(86, 289);
            SchließenButton.Margin = new Padding(2, 2, 2, 2);
            SchließenButton.Name = "SchließenButton";
            SchließenButton.Size = new Size(91, 27);
            SchließenButton.TabIndex = 2;
            SchließenButton.Text = "Schließen";
            SchließenButton.UseVisualStyleBackColor = true;
            SchließenButton.Click += SchließenButton_Click;
            // 
            // Loeschen
            // 
            Loeschen.Location = new Point(86, 205);
            Loeschen.Name = "Loeschen";
            Loeschen.Size = new Size(96, 29);
            Loeschen.TabIndex = 3;
            Loeschen.Text = "Löschen";
            Loeschen.UseVisualStyleBackColor = true;
            Loeschen.Click += Loeschen_Click;
            // 
            // EventInfo
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(263, 356);
            ControlBox = false;
            Controls.Add(Loeschen);
            Controls.Add(SchließenButton);
            Controls.Add(TeilenButton);
            Controls.Add(EventInfoTextBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EventInfo";
            Text = "EventInfo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox EventInfoTextBox;
        private Button TeilenButton;
        private Button SchließenButton;
        private Button Loeschen;
    }
}