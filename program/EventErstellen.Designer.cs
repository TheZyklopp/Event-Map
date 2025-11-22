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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxHouseNumber = new TextBox();
            textBoxPostalCode = new TextBox();
            textBoxCity = new TextBox();
            CreateCoordinatesButton = new Button();
            SuspendLayout();
            // 
            // textBoxAdress
            // 
            textBoxAdress.Location = new Point(94, 54);
            textBoxAdress.Name = "textBoxAdress";
            textBoxAdress.Size = new Size(130, 23);
            textBoxAdress.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 57);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 1;
            label1.Text = "Straße";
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-1, 100);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 3;
            label2.Text = "Hausnummer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 142);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 4;
            label3.Text = "Postleitzahl";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 178);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 5;
            label4.Text = "Stadt";
            // 
            // textBoxHouseNumber
            // 
            textBoxHouseNumber.Location = new Point(93, 97);
            textBoxHouseNumber.Name = "textBoxHouseNumber";
            textBoxHouseNumber.Size = new Size(131, 23);
            textBoxHouseNumber.TabIndex = 6;
            // 
            // textBoxPostalCode
            // 
            textBoxPostalCode.Location = new Point(94, 137);
            textBoxPostalCode.Name = "textBoxPostalCode";
            textBoxPostalCode.Size = new Size(129, 23);
            textBoxPostalCode.TabIndex = 7;
            // 
            // textBoxCity
            // 
            textBoxCity.Location = new Point(93, 170);
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Size = new Size(132, 23);
            textBoxCity.TabIndex = 8;
            // 
            // CreateCoordinatesButton
            // 
            CreateCoordinatesButton.Location = new Point(63, 379);
            CreateCoordinatesButton.Name = "CreateCoordinatesButton";
            CreateCoordinatesButton.Size = new Size(133, 23);
            CreateCoordinatesButton.TabIndex = 9;
            CreateCoordinatesButton.Text = "Create Coordinates";
            CreateCoordinatesButton.UseVisualStyleBackColor = true;
            CreateCoordinatesButton.Click += CreateCoordinatesButton_Click;
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 451);
            Controls.Add(CreateCoordinatesButton);
            Controls.Add(textBoxCity);
            Controls.Add(textBoxPostalCode);
            Controls.Add(textBoxHouseNumber);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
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
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxHouseNumber;
        private TextBox textBoxPostalCode;
        private TextBox textBoxCity;
        private Button CreateCoordinatesButton;
    }
}