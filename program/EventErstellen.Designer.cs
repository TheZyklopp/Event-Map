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
            // StraßeLabel
            // 
            StraßeLabel.AutoSize = true;
            StraßeLabel.Location = new Point(50, 324);
            StraßeLabel.Margin = new Padding(2, 0, 2, 0);
            StraßeLabel.Name = "StraßeLabel";
            StraßeLabel.Size = new Size(51, 20);
            StraßeLabel.TabIndex = 3;
            StraßeLabel.Text = "Straße";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(19, 52);
            textBox1.Margin = new Padding(2, 3, 2, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(241, 27);
            textBox1.TabIndex = 4;
            textBox1.Text = "Bitte Info eingeben...";
            // 
            // StraßeTextBox
            // 
            StraßeTextBox.Location = new Point(22, 356);
            StraßeTextBox.Margin = new Padding(2, 3, 2, 3);
            StraßeTextBox.Name = "StraßeTextBox";
            StraßeTextBox.Size = new Size(115, 27);
            StraßeTextBox.TabIndex = 7;
            // 
            // BeschreibungTextBox
            // 
            BeschreibungTextBox.Location = new Point(19, 484);
            BeschreibungTextBox.Margin = new Padding(2, 3, 2, 3);
            BeschreibungTextBox.Multiline = true;
            BeschreibungTextBox.Name = "BeschreibungTextBox";
            BeschreibungTextBox.Size = new Size(241, 207);
            BeschreibungTextBox.TabIndex = 8;
            BeschreibungTextBox.Text = "Beschreibung der Veranstaltung";
            // 
            // VeranstaltungComboBox
            // 
            VeranstaltungComboBox.FormattingEnabled = true;
            VeranstaltungComboBox.Location = new Point(19, 403);
            VeranstaltungComboBox.Margin = new Padding(2, 3, 2, 3);
            VeranstaltungComboBox.Name = "VeranstaltungComboBox";
            VeranstaltungComboBox.Size = new Size(147, 28);
            VeranstaltungComboBox.TabIndex = 9;
            VeranstaltungComboBox.Text = "Art der Veranstaltung";
            VeranstaltungComboBox.SelectedIndexChanged += VeranstaltungComboBox_SelectedIndexChanged;
            // 
            // TeilnehmerZahlComboBox
            // 
            TeilnehmerZahlComboBox.FormattingEnabled = true;
            TeilnehmerZahlComboBox.Location = new Point(19, 436);
            TeilnehmerZahlComboBox.Margin = new Padding(2, 3, 2, 3);
            TeilnehmerZahlComboBox.Name = "TeilnehmerZahlComboBox";
            TeilnehmerZahlComboBox.Size = new Size(147, 28);
            TeilnehmerZahlComboBox.TabIndex = 10;
            TeilnehmerZahlComboBox.Text = "Teilnehmerzahl";
            TeilnehmerZahlComboBox.SelectedIndexChanged += TeilnehmerZahlComboBox_SelectedIndexChanged;
            // 
            // SpeichernButton
            // 
            SpeichernButton.Location = new Point(22, 707);
            SpeichernButton.Margin = new Padding(2, 3, 2, 3);
            SpeichernButton.Name = "SpeichernButton";
            SpeichernButton.Size = new Size(89, 27);
            SpeichernButton.TabIndex = 11;
            SpeichernButton.Text = "Speichern";
            SpeichernButton.UseVisualStyleBackColor = true;
            SpeichernButton.Click += SpeichernButton_Click;
            // 
            // AbbrechenButton
            // 
            AbbrechenButton.Location = new Point(171, 707);
            AbbrechenButton.Margin = new Padding(2, 3, 2, 3);
            AbbrechenButton.Name = "AbbrechenButton";
            AbbrechenButton.Size = new Size(89, 27);
            AbbrechenButton.TabIndex = 12;
            AbbrechenButton.Text = "Abbrechen";
            AbbrechenButton.UseVisualStyleBackColor = true;
            // 
            // Startdatum
            // 
            Startdatum.Location = new Point(19, 132);
            Startdatum.Margin = new Padding(2, 3, 2, 3);
            Startdatum.Name = "Startdatum";
            Startdatum.Size = new Size(241, 27);
            Startdatum.TabIndex = 13;
            // 
            // Enddatum
            // 
            Enddatum.Location = new Point(19, 164);
            Enddatum.Margin = new Padding(2, 3, 2, 3);
            Enddatum.Name = "Enddatum";
            Enddatum.Size = new Size(241, 27);
            Enddatum.TabIndex = 14;
            // 
            // Startuhrzeit
            // 
            Startuhrzeit.Format = DateTimePickerFormat.Time;
            Startuhrzeit.Location = new Point(22, 244);
            Startuhrzeit.Margin = new Padding(2, 3, 2, 3);
            Startuhrzeit.Name = "Startuhrzeit";
            Startuhrzeit.ShowUpDown = true;
            Startuhrzeit.Size = new Size(241, 27);
            Startuhrzeit.TabIndex = 15;
            // 
            // Enduhrzeit
            // 
            Enduhrzeit.Format = DateTimePickerFormat.Time;
            Enduhrzeit.Location = new Point(22, 276);
            Enduhrzeit.Margin = new Padding(2, 3, 2, 3);
            Enduhrzeit.Name = "Enduhrzeit";
            Enduhrzeit.ShowUpDown = true;
            Enduhrzeit.Size = new Size(241, 27);
            Enduhrzeit.TabIndex = 16;
            // 
            // HausNummerTextBox
            // 
            HausNummerTextBox.Location = new Point(143, 356);
            HausNummerTextBox.Margin = new Padding(3, 4, 3, 4);
            HausNummerTextBox.Name = "HausNummerTextBox";
            HausNummerTextBox.Size = new Size(46, 27);
            HausNummerTextBox.TabIndex = 17;
            // 
            // PLZTextBox
            // 
            PLZTextBox.Location = new Point(213, 356);
            PLZTextBox.Margin = new Padding(3, 4, 3, 4);
            PLZTextBox.Name = "PLZTextBox";
            PLZTextBox.Size = new Size(78, 27);
            PLZTextBox.TabIndex = 18;
            // 
            // HausNummerLabel
            // 
            HausNummerLabel.AutoSize = true;
            HausNummerLabel.Location = new Point(120, 324);
            HausNummerLabel.Name = "HausNummerLabel";
            HausNummerLabel.Size = new Size(97, 20);
            HausNummerLabel.TabIndex = 19;
            HausNummerLabel.Text = "Hausnummer";
            // 
            // PLZLabel
            // 
            PLZLabel.AutoSize = true;
            PLZLabel.Location = new Point(232, 324);
            PLZLabel.Name = "PLZLabel";
            PLZLabel.Size = new Size(33, 20);
            PLZLabel.TabIndex = 20;
            PLZLabel.Text = "PLZ";
            // 
            // EventErstellen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(305, 749);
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
            Margin = new Padding(2, 3, 2, 3);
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