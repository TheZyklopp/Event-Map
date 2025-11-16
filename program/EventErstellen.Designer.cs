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
            VeranstaltungLabel = new Label();
            DatumLabel = new Label();
            UhrzeitLabel = new Label();
            AdresseLabel = new Label();
            textBox1 = new TextBox();
            AdresseTextBox = new TextBox();
            BeschreibungTextBox = new TextBox();
            VeranstaltungComboBox = new ComboBox();
            TeilnehmerZahlComboBox = new ComboBox();
            SpeichernButton = new Button();
            AbbrechenButton = new Button();
            Startdatum = new DateTimePicker();
            Enddatum = new DateTimePicker();
            Startuhrzeit = new DateTimePicker();
            Enduhrzeit = new DateTimePicker();
            SuspendLayout();
            // 
            // VeranstaltungLabel
            // 
            VeranstaltungLabel.AutoSize = true;
            VeranstaltungLabel.Location = new Point(24, 25);
            VeranstaltungLabel.Name = "VeranstaltungLabel";
            VeranstaltungLabel.Size = new Size(207, 25);
            VeranstaltungLabel.TabIndex = 0;
            VeranstaltungLabel.Text = "Name der Veranstaltung:";
            // 
            // DatumLabel
            // 
            DatumLabel.AutoSize = true;
            DatumLabel.Location = new Point(24, 125);
            DatumLabel.Name = "DatumLabel";
            DatumLabel.Size = new Size(70, 25);
            DatumLabel.TabIndex = 1;
            DatumLabel.Text = "Datum:";
            // 
            // UhrzeitLabel
            // 
            UhrzeitLabel.AutoSize = true;
            UhrzeitLabel.Location = new Point(27, 265);
            UhrzeitLabel.Name = "UhrzeitLabel";
            UhrzeitLabel.Size = new Size(67, 25);
            UhrzeitLabel.TabIndex = 2;
            UhrzeitLabel.Text = "Uhrzeit";
            // 
            // AdresseLabel
            // 
            AdresseLabel.AutoSize = true;
            AdresseLabel.Location = new Point(27, 405);
            AdresseLabel.Name = "AdresseLabel";
            AdresseLabel.Size = new Size(75, 25);
            AdresseLabel.TabIndex = 3;
            AdresseLabel.Text = "Adresse";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(24, 65);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(300, 31);
            textBox1.TabIndex = 4;
            textBox1.Text = "Bitte Info eingeben...";
            // 
            // AdresseTextBox
            // 
            AdresseTextBox.Location = new Point(27, 445);
            AdresseTextBox.Name = "AdresseTextBox";
            AdresseTextBox.Size = new Size(297, 31);
            AdresseTextBox.TabIndex = 7;
            AdresseTextBox.Text = "Bitte Adresse eingeben...";
            // 
            // BeschreibungTextBox
            // 
            BeschreibungTextBox.Location = new Point(24, 605);
            BeschreibungTextBox.Multiline = true;
            BeschreibungTextBox.Name = "BeschreibungTextBox";
            BeschreibungTextBox.Size = new Size(300, 257);
            BeschreibungTextBox.TabIndex = 8;
            BeschreibungTextBox.Text = "Beschreibung der Veranstaltung";
            // 
            // VeranstaltungComboBox
            // 
            VeranstaltungComboBox.FormattingEnabled = true;
            VeranstaltungComboBox.Location = new Point(24, 504);
            VeranstaltungComboBox.Name = "VeranstaltungComboBox";
            VeranstaltungComboBox.Size = new Size(182, 33);
            VeranstaltungComboBox.TabIndex = 9;
            VeranstaltungComboBox.Text = "Art der Veranstaltung";
            // 
            // TeilnehmerZahlComboBox
            // 
            TeilnehmerZahlComboBox.FormattingEnabled = true;
            TeilnehmerZahlComboBox.Location = new Point(24, 545);
            TeilnehmerZahlComboBox.Name = "TeilnehmerZahlComboBox";
            TeilnehmerZahlComboBox.Size = new Size(182, 33);
            TeilnehmerZahlComboBox.TabIndex = 10;
            TeilnehmerZahlComboBox.Text = "Teilnehmerzahl";
            // 
            // SpeichernButton
            // 
            SpeichernButton.Location = new Point(27, 884);
            SpeichernButton.Name = "SpeichernButton";
            SpeichernButton.Size = new Size(112, 34);
            SpeichernButton.TabIndex = 11;
            SpeichernButton.Text = "Speichern";
            SpeichernButton.UseVisualStyleBackColor = true;
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(215, 884);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(112, 34);
            AbbrechenButton.TabIndex = 12;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            // 
            // Startdatum
            // 
            Startdatum.Location = new Point(24, 165);
            Startdatum.Name = "Startdatum";
            Startdatum.Size = new Size(300, 31);
            Startdatum.TabIndex = 13;
            // 
            // Enddatum
            // 
            Enddatum.Location = new Point(24, 205);
            Enddatum.Name = "Enddatum";
            Enddatum.Size = new Size(300, 31);
            Enddatum.TabIndex = 14;
            // 
            // Startuhrzeit
            // 
            Startuhrzeit.Format = DateTimePickerFormat.Time;
            Startuhrzeit.Location = new Point(27, 305);
            Startuhrzeit.Name = "Startuhrzeit";
            Startuhrzeit.ShowUpDown = true;
            Startuhrzeit.Size = new Size(300, 31);
            Startuhrzeit.TabIndex = 15;
            // 
            // Enduhrzeit
            // 
            Enduhrzeit.Format = DateTimePickerFormat.Time;
            Enduhrzeit.Location = new Point(27, 345);
            Enduhrzeit.Name = "Enduhrzeit";
            Enduhrzeit.ShowUpDown = true;
            Enduhrzeit.Size = new Size(300, 31);
            Enduhrzeit.TabIndex = 16;
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(382, 937);
            Controls.Add(Enduhrzeit);
            Controls.Add(Startuhrzeit);
            Controls.Add(Enddatum);
            Controls.Add(Startdatum);
            Controls.Add(AbbrechenButton);
            Controls.Add(SpeichernButton);
            Controls.Add(TeilnehmerZahlComboBox);
            Controls.Add(VeranstaltungComboBox);
            Controls.Add(BeschreibungTextBox);
            Controls.Add(AdresseTextBox);
            Controls.Add(textBox1);
            Controls.Add(AdresseLabel);
            Controls.Add(UhrzeitLabel);
            Controls.Add(DatumLabel);
            Controls.Add(VeranstaltungLabel);
            Name = "EventErstellen";
            Text = "EventErstellen";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label VeranstaltungLabel;
        private Label DatumLabel;
        private Label UhrzeitLabel;
        private Label AdresseLabel;
        private TextBox textBox1;
        private TextBox AdresseTextBox;
        private TextBox BeschreibungTextBox;
        private ComboBox VeranstaltungComboBox;
        private ComboBox TeilnehmerZahlComboBox;
        private Button SpeichernButton;
        private Button AbbrechenButton;
        private DateTimePicker Startdatum;
        private DateTimePicker Enddatum;
        private DateTimePicker Startuhrzeit;
        private DateTimePicker Enduhrzeit;
    }
}