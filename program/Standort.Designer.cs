namespace Event_Map
{
    partial class Standort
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
            buttonStandortSpeichern = new Button();
            label1 = new Label();
            textBoxStraße = new TextBox();
            label2 = new Label();
            textBoxHausnummer = new TextBox();
            textBoxPostleitzahl = new TextBox();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // buttonStandortSpeichern
            // 
            buttonStandortSpeichern.Location = new Point(177, 211);
            buttonStandortSpeichern.Name = "buttonStandortSpeichern";
            buttonStandortSpeichern.Size = new Size(86, 35);
            buttonStandortSpeichern.TabIndex = 0;
            buttonStandortSpeichern.Text = "Speichern";
            buttonStandortSpeichern.UseVisualStyleBackColor = true;
            buttonStandortSpeichern.Click += buttonStandortSpeichern_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(260, 17);
            label1.TabIndex = 1;
            label1.Text = "Geben Sie an, wo Sie sich gerade befinden.";
            // 
            // textBoxStraße
            // 
            textBoxStraße.Location = new Point(3, 57);
            textBoxStraße.Name = "textBoxStraße";
            textBoxStraße.Size = new Size(192, 23);
            textBoxStraße.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 39);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 3;
            label2.Text = "Straße";
            // 
            // textBoxHausnummer
            // 
            textBoxHausnummer.Location = new Point(3, 112);
            textBoxHausnummer.Name = "textBoxHausnummer";
            textBoxHausnummer.Size = new Size(192, 23);
            textBoxHausnummer.TabIndex = 4;
            // 
            // textBoxPostleitzahl
            // 
            textBoxPostleitzahl.Location = new Point(3, 165);
            textBoxPostleitzahl.Name = "textBoxPostleitzahl";
            textBoxPostleitzahl.Size = new Size(192, 23);
            textBoxPostleitzahl.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 94);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 6;
            label3.Text = "Hausnummer";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 147);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 7;
            label4.Text = "Postleitzahl";
            // 
            // Standort
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(267, 251);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBoxPostleitzahl);
            Controls.Add(textBoxHausnummer);
            Controls.Add(label2);
            Controls.Add(textBoxStraße);
            Controls.Add(label1);
            Controls.Add(buttonStandortSpeichern);
            Name = "Standort";
            Text = "Standort";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonStandortSpeichern;
        private Label label1;
        private TextBox textBoxStraße;
        private Label label2;
        private TextBox textBoxHausnummer;
        private TextBox textBoxPostleitzahl;
        private Label label3;
        private Label label4;
    }
}