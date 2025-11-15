namespace Event_Map
{
    partial class EventErstellen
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
            textBoxAdress = new TextBox();
            label1 = new Label();
            buttonSpeichern = new Button();
            SuspendLayout();
            // 
            // textBoxAdress
            // 
            textBoxAdress.Location = new Point(101, 54);
            textBoxAdress.Name = "textBoxAdress";
            textBoxAdress.Size = new Size(124, 23);
            textBoxAdress.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 57);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 1;
            label1.Text = "Adresse";
            // 
            // buttonSpeichern
            // 
            buttonSpeichern.Location = new Point(233, 379);
            buttonSpeichern.Name = "buttonSpeichern";
            buttonSpeichern.Size = new Size(77, 37);
            buttonSpeichern.TabIndex = 2;
            buttonSpeichern.Text = "Speichern";
            buttonSpeichern.UseVisualStyleBackColor = true;
            buttonSpeichern.Click += buttonSpeichern_Click;
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 451);
            Controls.Add(buttonSpeichern);
            Controls.Add(label1);
            Controls.Add(textBoxAdress);
            Name = "EventErstellen";
            Text = "EventErstellen";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAdress;
        private Label label1;
        private Button buttonSpeichern;
    }
}