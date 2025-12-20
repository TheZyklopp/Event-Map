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
            SuspendLayout();
            // 
            // EventInfoTextBox
            // 
            EventInfoTextBox.Location = new Point(12, 25);
            EventInfoTextBox.Multiline = true;
            EventInfoTextBox.Name = "EventInfoTextBox";
            EventInfoTextBox.ScrollBars = ScrollBars.Both;
            EventInfoTextBox.Size = new Size(300, 211);
            EventInfoTextBox.TabIndex = 0;
            EventInfoTextBox.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n\r\n";
            EventInfoTextBox.TextChanged += EventInfoTextBox_TextChanged;
            // 
            // TeilenButton
            // 
            TeilenButton.Location = new Point(106, 283);
            TeilenButton.Name = "TeilenButton";
            TeilenButton.Size = new Size(112, 34);
            TeilenButton.TabIndex = 1;
            TeilenButton.Text = "Teilen";
            TeilenButton.UseVisualStyleBackColor = true;
            TeilenButton.Click += TeilenButton_Click;
            // 
            // SchließenButton
            // 
            SchließenButton.Location = new Point(106, 348);
            SchließenButton.Name = "SchließenButton";
            SchließenButton.Size = new Size(112, 34);
            SchließenButton.TabIndex = 2;
            SchließenButton.Text = "Schließen";
            SchließenButton.UseVisualStyleBackColor = true;
            SchließenButton.Click += SchließenButton_Click;
            // 
            // EventInfo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(324, 409);
            ControlBox = false;
            Controls.Add(SchließenButton);
            Controls.Add(TeilenButton);
            Controls.Add(EventInfoTextBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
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
    }
}