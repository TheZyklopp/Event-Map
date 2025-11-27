namespace Event_Map
{
    partial class Erinnerung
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
            KartenausschnittLabel1 = new Label();
            KartenausschnittLabel2 = new Label();
            KartenausschnittLabel3 = new Label();
            KartenausschnittLabel4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            SuspendLayout();
            // 
            // KartenausschnittLabel1
            // 
            KartenausschnittLabel1.AutoSize = true;
            KartenausschnittLabel1.Location = new Point(12, 15);
            KartenausschnittLabel1.Name = "KartenausschnittLabel1";
            KartenausschnittLabel1.Size = new Size(91, 50);
            KartenausschnittLabel1.TabIndex = 0;
            KartenausschnittLabel1.Text = "Karten-\r\nausschnitt";
            // 
            // KartenausschnittLabel2
            // 
            KartenausschnittLabel2.AutoSize = true;
            KartenausschnittLabel2.Location = new Point(12, 185);
            KartenausschnittLabel2.Name = "KartenausschnittLabel2";
            KartenausschnittLabel2.Size = new Size(91, 50);
            KartenausschnittLabel2.TabIndex = 1;
            KartenausschnittLabel2.Text = "Karten-\r\nausschnitt";
            // 
            // KartenausschnittLabel3
            // 
            KartenausschnittLabel3.AutoSize = true;
            KartenausschnittLabel3.Location = new Point(29, 355);
            KartenausschnittLabel3.Name = "KartenausschnittLabel3";
            KartenausschnittLabel3.Size = new Size(91, 50);
            KartenausschnittLabel3.TabIndex = 2;
            KartenausschnittLabel3.Text = "Karten-\r\nausschnitt";
            // 
            // KartenausschnittLabel4
            // 
            KartenausschnittLabel4.AutoSize = true;
            KartenausschnittLabel4.Location = new Point(29, 532);
            KartenausschnittLabel4.Name = "KartenausschnittLabel4";
            KartenausschnittLabel4.Size = new Size(91, 50);
            KartenausschnittLabel4.TabIndex = 3;
            KartenausschnittLabel4.Text = "Karten-\r\nausschnitt";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(178, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 150);
            textBox1.TabIndex = 4;
            textBox1.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(178, 182);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 150);
            textBox2.TabIndex = 5;
            textBox2.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(178, 352);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 150);
            textBox3.TabIndex = 6;
            textBox3.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n";
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(178, 532);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 150);
            textBox4.TabIndex = 7;
            textBox4.Text = "Hier kommt \r\ndie Event \r\nInfos rein\r\n";
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // Erinnerung
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(340, 691);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(KartenausschnittLabel4);
            Controls.Add(KartenausschnittLabel3);
            Controls.Add(KartenausschnittLabel2);
            Controls.Add(KartenausschnittLabel1);
            Name = "Erinnerung";
            Text = "Erinnerung";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label KartenausschnittLabel1;
        private Label KartenausschnittLabel2;
        private Label KartenausschnittLabel3;
        private Label KartenausschnittLabel4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
    }
}