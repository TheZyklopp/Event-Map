namespace Event_Map
{
    partial class Startseite
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Startseite));
            toolStrip1 = new ToolStrip();
            EventFilter = new ToolStripDropDownButton();
            DatumFilter = new ToolStripDropDownButton();
            AnmeldenButton = new ToolStripButton();
            RegistrierenButton = new ToolStripButton();
            InfoButton = new ToolStripButton();
            InfoEigButton = new ToolStripButton();
            EventErstellenButton = new Button();
            ErinnerungButton = new Button();
            RouteButton = new Button();
            AbmeldenButton = new Button();
            GMapEinbindung = new Label();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { EventFilter, DatumFilter, AnmeldenButton, RegistrierenButton, InfoButton, InfoEigButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
<<<<<<< Updated upstream
            toolStrip1.Size = new Size(815, 34);
=======
            toolStrip1.Padding = new Padding(0, 0, 3, 0);
            toolStrip1.Size = new Size(814, 34);
>>>>>>> Stashed changes
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // EventFilter
            // 
            EventFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EventFilter.Image = (Image)resources.GetObject("EventFilter.Image");
            EventFilter.ImageTransparentColor = Color.Magenta;
            EventFilter.Name = "EventFilter";
            EventFilter.Size = new Size(116, 29);
            EventFilter.Text = "Event Filter";
            // 
            // DatumFilter
            // 
            DatumFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DatumFilter.Image = (Image)resources.GetObject("DatumFilter.Image");
            DatumFilter.ImageTransparentColor = Color.Magenta;
            DatumFilter.Name = "DatumFilter";
            DatumFilter.Size = new Size(127, 29);
            DatumFilter.Text = "Datum Filter";
            // 
            // AnmeldenButton
            // 
            AnmeldenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AnmeldenButton.Image = (Image)resources.GetObject("AnmeldenButton.Image");
            AnmeldenButton.ImageTransparentColor = Color.Magenta;
            AnmeldenButton.Name = "AnmeldenButton";
            AnmeldenButton.Size = new Size(97, 29);
            AnmeldenButton.Text = "Anmelden";
            AnmeldenButton.Click += AnmeldenButton_Click;
            // 
            // RegistrierenButton
            // 
            RegistrierenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            RegistrierenButton.Image = (Image)resources.GetObject("RegistrierenButton.Image");
            RegistrierenButton.ImageTransparentColor = Color.Magenta;
            RegistrierenButton.Name = "RegistrierenButton";
            RegistrierenButton.Size = new Size(108, 29);
            RegistrierenButton.Text = "Registrieren";
            RegistrierenButton.ToolTipText = "Registrieren";
            RegistrierenButton.Click += RegistrierenButton_Click;
            // 
            // InfoButton
            // 
            InfoButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            InfoButton.Image = (Image)resources.GetObject("InfoButton.Image");
            InfoButton.ImageTransparentColor = Color.Magenta;
            InfoButton.Name = "InfoButton";
            InfoButton.Size = new Size(48, 29);
            InfoButton.Text = "Info";
            InfoButton.Click += InfoButton_Click;
            // 
            // InfoEigButton
            // 
            InfoEigButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            InfoEigButton.Image = (Image)resources.GetObject("InfoEigButton.Image");
            InfoEigButton.ImageTransparentColor = Color.Magenta;
            InfoEigButton.Name = "InfoEigButton";
            InfoEigButton.Size = new Size(81, 29);
            InfoEigButton.Text = "Info Eig.";
            InfoEigButton.Click += InfoEigButton_Click;
            // 
            // EventErstellenButton
            // 
            EventErstellenButton.Location = new Point(686, 50);
            EventErstellenButton.Name = "EventErstellenButton";
<<<<<<< Updated upstream
            EventErstellenButton.Size = new Size(120, 60);
=======
            EventErstellenButton.Size = new Size(120, 73);
>>>>>>> Stashed changes
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Location = new Point(686, 130);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(120, 60);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += ErinnerungButton_Click;
            // 
            // RouteButton
            // 
<<<<<<< Updated upstream
            RouteButton.Location = new Point(686, 210);
=======
            RouteButton.Location = new Point(686, 200);
>>>>>>> Stashed changes
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(120, 60);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
<<<<<<< Updated upstream
            AbmeldenButton.Location = new Point(686, 489);
=======
            AbmeldenButton.Location = new Point(686, 488);
>>>>>>> Stashed changes
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(120, 35);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // GMapEinbindung
            // 
<<<<<<< Updated upstream
            GMapEinbindung.AutoSize = true;
            GMapEinbindung.Location = new Point(240, 228);
            GMapEinbindung.Name = "GMapEinbindung";
            GMapEinbindung.Size = new Size(155, 25);
            GMapEinbindung.TabIndex = 5;
            GMapEinbindung.Text = "GMap Einbindung";
=======
            mapPanel.Location = new Point(17, 75);
            mapPanel.Margin = new Padding(4, 5, 4, 5);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(623, 442);
            mapPanel.TabIndex = 5;
>>>>>>> Stashed changes
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
<<<<<<< Updated upstream
            ClientSize = new Size(815, 536);
            Controls.Add(GMapEinbindung);
=======
            ClientSize = new Size(814, 537);
            Controls.Add(mapPanel);
>>>>>>> Stashed changes
            Controls.Add(AbmeldenButton);
            Controls.Add(RouteButton);
            Controls.Add(ErinnerungButton);
            Controls.Add(EventErstellenButton);
            Controls.Add(toolStrip1);
            Name = "Startseite";
            Text = "Event Map";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private Button EventErstellenButton;
        private Button ErinnerungButton;
        private Button RouteButton;
        private Button AbmeldenButton;
        private ToolStripDropDownButton EventFilter;
        private ToolStripDropDownButton DatumFilter;
        private ToolStripButton AnmeldenButton;
        private ToolStripButton RegistrierenButton;
        private ToolStripButton InfoButton;
        private ToolStripButton InfoEigButton;
        private Label GMapEinbindung;
    }
}
