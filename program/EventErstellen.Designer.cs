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
            StraßeLabel = new Label();
            textBox1 = new TextBox();
            StraßeTextBox = new TextBox();
            BeschreibungTextBox = new TextBox();
            VeranstaltungComboBox = new ComboBox();
            TeilnehmerZahlComboBox = new ComboBox();
            SpeichernButton = new Button();
            AbbrechenButton = new Button();
            Startdatum = new DateTimePicker();
            Enddatum = new DateTimePicker();
            Startuhrzeit = new DateTimePicker();
            Enduhrzeit = new DateTimePicker();
            HausNummerTextBox = new TextBox();
            PLZTextBox = new TextBox();
            HausNummerLabel = new Label();
            PLZLabel = new Label();
            SuspendLayout();
            // 
            // VeranstaltungLabel
            // 
            VeranstaltungLabel.AutoSize = true;
            VeranstaltungLabel.Location = new Point(17, 15);
            VeranstaltungLabel.Margin = new Padding(2, 0, 2, 0);
            VeranstaltungLabel.Name = "VeranstaltungLabel";
            VeranstaltungLabel.Size = new Size(137, 15);
            VeranstaltungLabel.TabIndex = 0;
            VeranstaltungLabel.Text = "Name der Veranstaltung:";
            // 
            // DatumLabel
            // 
            DatumLabel.AutoSize = true;
            DatumLabel.Location = new Point(17, 75);
            DatumLabel.Margin = new Padding(2, 0, 2, 0);
            DatumLabel.Name = "DatumLabel";
            DatumLabel.Size = new Size(46, 15);
            DatumLabel.TabIndex = 1;
            DatumLabel.Text = "Datum:";
            // 
            // UhrzeitLabel
            // 
            UhrzeitLabel.AutoSize = true;
            UhrzeitLabel.Location = new Point(19, 159);
            UhrzeitLabel.Margin = new Padding(2, 0, 2, 0);
            UhrzeitLabel.Name = "UhrzeitLabel";
            UhrzeitLabel.Size = new Size(44, 15);
            UhrzeitLabel.TabIndex = 2;
            UhrzeitLabel.Text = "Uhrzeit";
            // 
            // StraßeLabel
            // 
            StraßeLabel.AutoSize = true;
            StraßeLabel.Location = new Point(44, 243);
            StraßeLabel.Margin = new Padding(2, 0, 2, 0);
            StraßeLabel.Name = "StraßeLabel";
            StraßeLabel.Size = new Size(40, 15);
            StraßeLabel.TabIndex = 3;
            StraßeLabel.Text = "Straße";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(17, 39);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(211, 23);
            textBox1.TabIndex = 4;
            textBox1.Text = "Bitte Info eingeben...";
            // 
            // StraßeTextBox
            // 
            StraßeTextBox.Location = new Point(19, 267);
            StraßeTextBox.Margin = new Padding(2);
            StraßeTextBox.Name = "StraßeTextBox";
            StraßeTextBox.Size = new Size(101, 23);
            StraßeTextBox.TabIndex = 7;
            // 
            // BeschreibungTextBox
            // 
            BeschreibungTextBox.Location = new Point(17, 363);
            BeschreibungTextBox.Margin = new Padding(2);
            BeschreibungTextBox.Multiline = true;
            BeschreibungTextBox.Name = "BeschreibungTextBox";
            BeschreibungTextBox.Size = new Size(211, 156);
            BeschreibungTextBox.TabIndex = 8;
            BeschreibungTextBox.Text = "Beschreibung der Veranstaltung";
            // 
            // VeranstaltungComboBox
            // 
            VeranstaltungComboBox.FormattingEnabled = true;
            VeranstaltungComboBox.Location = new Point(17, 302);
            VeranstaltungComboBox.Margin = new Padding(2);
            VeranstaltungComboBox.Name = "VeranstaltungComboBox";
            VeranstaltungComboBox.Size = new Size(129, 23);
            VeranstaltungComboBox.TabIndex = 9;
            VeranstaltungComboBox.Text = "Art der Veranstaltung";
            // 
            // TeilnehmerZahlComboBox
            // 
            TeilnehmerZahlComboBox.FormattingEnabled = true;
            TeilnehmerZahlComboBox.Location = new Point(17, 327);
            TeilnehmerZahlComboBox.Margin = new Padding(2);
            TeilnehmerZahlComboBox.Name = "TeilnehmerZahlComboBox";
            TeilnehmerZahlComboBox.Size = new Size(129, 23);
            TeilnehmerZahlComboBox.TabIndex = 10;
            TeilnehmerZahlComboBox.Text = "Teilnehmerzahl";
            // 
            // SpeichernButton
            // 
            SpeichernButton.Location = new Point(19, 530);
            SpeichernButton.Margin = new Padding(2);
            SpeichernButton.Name = "SpeichernButton";
            SpeichernButton.Size = new Size(78, 20);
            SpeichernButton.TabIndex = 11;
            SpeichernButton.Text = "Speichern";
            SpeichernButton.UseVisualStyleBackColor = true;
            SpeichernButton.Click += SpeichernButton_Click;

            // c2af52386a34447affd2eabf5b56f5c519f9dcb6
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(150, 530);
            AbbrechenButton.Margin = new Padding(2);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(78, 20);
            AbbrechenButton.TabIndex = 12;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            // 
            // Startdatum
            // 
            Startdatum.Location = new Point(17, 99);
            Startdatum.Margin = new Padding(2);
            Startdatum.Name = "Startdatum";
            Startdatum.Size = new Size(211, 23);
            Startdatum.TabIndex = 13;
            // 
            // Enddatum
            // 
            Enddatum.Location = new Point(17, 123);
            Enddatum.Margin = new Padding(2);
            Enddatum.Name = "Enddatum";
            Enddatum.Size = new Size(211, 23);
            Enddatum.TabIndex = 14;
            // 
            // Startuhrzeit
            // 
            Startuhrzeit.Format = DateTimePickerFormat.Time;
            Startuhrzeit.Location = new Point(19, 183);
            Startuhrzeit.Margin = new Padding(2);
            Startuhrzeit.Name = "Startuhrzeit";
            Startuhrzeit.ShowUpDown = true;
            Startuhrzeit.Size = new Size(211, 23);
            Startuhrzeit.TabIndex = 15;
            // 
            // Enduhrzeit
            // 
            Enduhrzeit.Format = DateTimePickerFormat.Time;
            Enduhrzeit.Location = new Point(19, 207);
            Enduhrzeit.Margin = new Padding(2);
            Enduhrzeit.Name = "Enduhrzeit";
            Enduhrzeit.ShowUpDown = true;
            Enduhrzeit.Size = new Size(211, 23);
            Enduhrzeit.TabIndex = 16;
            // 
            // HausNummerTextBox
            // 
            HausNummerTextBox.Location = new Point(125, 267);
            HausNummerTextBox.Name = "HausNummerTextBox";
            HausNummerTextBox.Size = new Size(41, 23);
            HausNummerTextBox.TabIndex = 17;
            // 
            // PLZTextBox
            // 
            PLZTextBox.Location = new Point(186, 267);
            PLZTextBox.Name = "PLZTextBox";
            PLZTextBox.Size = new Size(69, 23);
            PLZTextBox.TabIndex = 18;
            // 
            // HausNummerLabel
            // 
            HausNummerLabel.AutoSize = true;
            HausNummerLabel.Location = new Point(105, 243);
            HausNummerLabel.Name = "HausNummerLabel";
            HausNummerLabel.Size = new Size(80, 15);
            HausNummerLabel.TabIndex = 19;
            HausNummerLabel.Text = "Hausnummer";
            // 
            // PLZLabel
            // 
            PLZLabel.AutoSize = true;
            PLZLabel.Location = new Point(203, 243);
            PLZLabel.Name = "PLZLabel";
            PLZLabel.Size = new Size(27, 15);
            PLZLabel.TabIndex = 20;
            PLZLabel.Text = "PLZ";
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(267, 562);
            Controls.Add(PLZLabel);
            Controls.Add(HausNummerLabel);
            Controls.Add(PLZTextBox);
            Controls.Add(HausNummerTextBox);
            Controls.Add(Enduhrzeit);
            Controls.Add(Startuhrzeit);
            Controls.Add(Enddatum);
            Controls.Add(Startdatum);
            Controls.Add(AbbrechenButton);
            Controls.Add(SpeichernButton);
            Controls.Add(TeilnehmerZahlComboBox);
            Controls.Add(VeranstaltungComboBox);
            Controls.Add(BeschreibungTextBox);
            Controls.Add(StraßeTextBox);
            Controls.Add(textBox1);
            Controls.Add(StraßeLabel);
            Controls.Add(UhrzeitLabel);
            Controls.Add(DatumLabel);
            Controls.Add(VeranstaltungLabel);
            Margin = new Padding(2);
            Name = "EventErstellen";
            Text = "EventErstellen";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label VeranstaltungLabel;
        private Label DatumLabel;
        private Label UhrzeitLabel;
        private Label StraßeLabel;
        private TextBox textBox1;
        private TextBox StraßeTextBox;
        private TextBox BeschreibungTextBox;
        private ComboBox VeranstaltungComboBox;
        private ComboBox TeilnehmerZahlComboBox;
        private Button SpeichernButton;
        private Button AbbrechenButton;
        private DateTimePicker Startdatum;
        private DateTimePicker Enddatum;
        private DateTimePicker Startuhrzeit;
        private DateTimePicker Enduhrzeit;
        private TextBox HausNummerTextBox;
        private TextBox PLZTextBox;
        private Label HausNummerLabel;
        private Label PLZLabel;
    }
}