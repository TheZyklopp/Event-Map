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
            VeranstaltungLabel.Location = new Point(19, 20);
            VeranstaltungLabel.Margin = new Padding(2, 0, 2, 0);
            VeranstaltungLabel.Name = "VeranstaltungLabel";
            VeranstaltungLabel.Size = new Size(172, 20);
            VeranstaltungLabel.TabIndex = 0;
            VeranstaltungLabel.Text = "Name der Veranstaltung:";
            // 
            // DatumLabel
            // 
            DatumLabel.AutoSize = true;
            DatumLabel.Location = new Point(19, 100);
            DatumLabel.Margin = new Padding(2, 0, 2, 0);
            DatumLabel.Name = "DatumLabel";
            DatumLabel.Size = new Size(57, 20);
            DatumLabel.TabIndex = 1;
            DatumLabel.Text = "Datum:";
            // 
            // UhrzeitLabel
            // 
            UhrzeitLabel.AutoSize = true;
            UhrzeitLabel.Location = new Point(22, 212);
            UhrzeitLabel.Margin = new Padding(2, 0, 2, 0);
            UhrzeitLabel.Name = "UhrzeitLabel";
            UhrzeitLabel.Size = new Size(56, 20);
            UhrzeitLabel.TabIndex = 2;
            UhrzeitLabel.Text = "Uhrzeit";
            // 
            // AdresseLabel
            // 
            AdresseLabel.AutoSize = true;
            AdresseLabel.Location = new Point(22, 324);
            AdresseLabel.Margin = new Padding(2, 0, 2, 0);
            AdresseLabel.Name = "AdresseLabel";
            AdresseLabel.Size = new Size(61, 20);
            AdresseLabel.TabIndex = 3;
            AdresseLabel.Text = "Adresse";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(19, 52);
            textBox1.Margin = new Padding(2, 2, 2, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(241, 27);
            textBox1.TabIndex = 4;
            textBox1.Text = "Bitte Info eingeben...";
            // 
            // AdresseTextBox
            // 
            AdresseTextBox.Location = new Point(22, 356);
            AdresseTextBox.Margin = new Padding(2, 2, 2, 2);
            AdresseTextBox.Name = "AdresseTextBox";
            AdresseTextBox.Size = new Size(238, 27);
            AdresseTextBox.TabIndex = 7;
            AdresseTextBox.Text = "Bitte Adresse eingeben...";
            // 
            // BeschreibungTextBox
            // 
            BeschreibungTextBox.Location = new Point(19, 484);
            BeschreibungTextBox.Margin = new Padding(2, 2, 2, 2);
            BeschreibungTextBox.Multiline = true;
            BeschreibungTextBox.Name = "BeschreibungTextBox";
            BeschreibungTextBox.Size = new Size(241, 206);
            BeschreibungTextBox.TabIndex = 8;
            BeschreibungTextBox.Text = "Beschreibung der Veranstaltung";
            // 
            // VeranstaltungComboBox
            // 
            VeranstaltungComboBox.FormattingEnabled = true;
            VeranstaltungComboBox.Location = new Point(19, 403);
            VeranstaltungComboBox.Margin = new Padding(2, 2, 2, 2);
            VeranstaltungComboBox.Name = "VeranstaltungComboBox";
            VeranstaltungComboBox.Size = new Size(146, 28);
            VeranstaltungComboBox.TabIndex = 9;
            VeranstaltungComboBox.Text = "Art der Veranstaltung";
            // 
            // TeilnehmerZahlComboBox
            // 
            TeilnehmerZahlComboBox.FormattingEnabled = true;
            TeilnehmerZahlComboBox.Location = new Point(19, 436);
            TeilnehmerZahlComboBox.Margin = new Padding(2, 2, 2, 2);
            TeilnehmerZahlComboBox.Name = "TeilnehmerZahlComboBox";
            TeilnehmerZahlComboBox.Size = new Size(146, 28);
            TeilnehmerZahlComboBox.TabIndex = 10;
            TeilnehmerZahlComboBox.Text = "Teilnehmerzahl";
            // 
            // SpeichernButton
            // 
            SpeichernButton.Location = new Point(22, 707);
            SpeichernButton.Margin = new Padding(2, 2, 2, 2);
            SpeichernButton.Name = "SpeichernButton";
            SpeichernButton.Size = new Size(90, 27);
            SpeichernButton.TabIndex = 11;
            SpeichernButton.Text = "Speichern";
            SpeichernButton.UseVisualStyleBackColor = true;
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(172, 707);
            AbbrechenButton.Margin = new Padding(2, 2, 2, 2);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(90, 27);
            AbbrechenButton.TabIndex = 12;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            // 
            // Startdatum
            // 
            Startdatum.Location = new Point(19, 132);
            Startdatum.Margin = new Padding(2, 2, 2, 2);
            Startdatum.Name = "Startdatum";
            Startdatum.Size = new Size(241, 27);
            Startdatum.TabIndex = 13;
            // 
            // Enddatum
            // 
            Enddatum.Location = new Point(19, 164);
            Enddatum.Margin = new Padding(2, 2, 2, 2);
            Enddatum.Name = "Enddatum";
            Enddatum.Size = new Size(241, 27);
            Enddatum.TabIndex = 14;
            // 
            // Startuhrzeit
            // 
            Startuhrzeit.Format = DateTimePickerFormat.Time;
            Startuhrzeit.Location = new Point(22, 244);
            Startuhrzeit.Margin = new Padding(2, 2, 2, 2);
            Startuhrzeit.Name = "Startuhrzeit";
            Startuhrzeit.ShowUpDown = true;
            Startuhrzeit.Size = new Size(241, 27);
            Startuhrzeit.TabIndex = 15;
            Startuhrzeit.ValueChanged += Startuhrzeit_ValueChanged;
            // 
            // Enduhrzeit
            // 
            Enduhrzeit.Format = DateTimePickerFormat.Time;
            Enduhrzeit.Location = new Point(22, 276);
            Enduhrzeit.Margin = new Padding(2, 2, 2, 2);
            Enduhrzeit.Name = "Enduhrzeit";
            Enduhrzeit.ShowUpDown = true;
            Enduhrzeit.Size = new Size(241, 27);
            Enduhrzeit.TabIndex = 16;
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(306, 750);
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
            Margin = new Padding(2, 2, 2, 2);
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