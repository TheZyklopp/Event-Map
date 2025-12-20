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
            EventFilterDropDownButton = new ToolStripDropDownButton();
            AlleEventsMenuItem = new ToolStripMenuItem();
            StrassenfestMenuItem = new ToolStripMenuItem();
            WeihnachtsmarktMenuItem = new ToolStripMenuItem();
            KonzertMenuItem = new ToolStripMenuItem();
            KunstMenuItem = new ToolStripMenuItem();
            SportMenuItem = new ToolStripMenuItem();
            VerschiedenesMenuItem = new ToolStripMenuItem();
            DatumFilterDropDownButton = new ToolStripDropDownButton();
            AnmeldenButton = new ToolStripButton();
            RegistrierenButton = new ToolStripButton();
            InfoButton = new ToolStripButton();
            InfoEigButton = new ToolStripButton();
            UpdateDBButton = new ToolStripButton();
            UpdateCoordinatesButton = new ToolStripButton();
            EventErstellenButton = new Button();
            ErinnerungButton = new Button();
            RouteButton = new Button();
            AbmeldenButton = new Button();
            mapPanel = new Panel();
            buttonStandortAngeben = new Button();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { EventFilterDropDownButton, DatumFilterDropDownButton, AnmeldenButton, RegistrierenButton, InfoButton, InfoEigButton, UpdateDBButton, UpdateCoordinatesButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 2, 0);
            toolStrip1.Size = new Size(651, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // EventFilterDropDownButton
            // 
            EventFilterDropDownButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EventFilterDropDownButton.DropDownItems.AddRange(new ToolStripItem[] { AlleEventsMenuItem, StrassenfestMenuItem, WeihnachtsmarktMenuItem, KonzertMenuItem, KunstMenuItem, SportMenuItem, VerschiedenesMenuItem });
            EventFilterDropDownButton.Image = (Image)resources.GetObject("EventFilterDropDownButton.Image");
            EventFilterDropDownButton.ImageTransparentColor = Color.Magenta;
            EventFilterDropDownButton.Name = "EventFilterDropDownButton";
            EventFilterDropDownButton.Size = new Size(96, 24);
            EventFilterDropDownButton.Text = "Event Filter";
            EventFilterDropDownButton.Click += EventFilterDropDownButton_Click;
            // 
            // AlleEventsMenuItem
            // 
            AlleEventsMenuItem.CheckOnClick = true;
            AlleEventsMenuItem.Name = "AlleEventsMenuItem";
            AlleEventsMenuItem.Size = new Size(205, 26);
            AlleEventsMenuItem.Text = "Alle Events";
            // 
            // StrassenfestMenuItem
            // 
            StrassenfestMenuItem.CheckOnClick = true;
            StrassenfestMenuItem.Name = "StrassenfestMenuItem";
            StrassenfestMenuItem.Size = new Size(205, 26);
            StrassenfestMenuItem.Text = "Straßenfest";
            // 
            // WeihnachtsmarktMenuItem
            // 
            WeihnachtsmarktMenuItem.CheckOnClick = true;
            WeihnachtsmarktMenuItem.Name = "WeihnachtsmarktMenuItem";
            WeihnachtsmarktMenuItem.Size = new Size(205, 26);
            WeihnachtsmarktMenuItem.Text = "Weihnachtsmarkt";
            // 
            // KonzertMenuItem
            // 
            KonzertMenuItem.CheckOnClick = true;
            KonzertMenuItem.Name = "KonzertMenuItem";
            KonzertMenuItem.Size = new Size(205, 26);
            KonzertMenuItem.Text = "Konzert";
            KonzertMenuItem.Click += KonzertMenuItem_Click;
            // 
            // KunstMenuItem
            // 
            KunstMenuItem.CheckOnClick = true;
            KunstMenuItem.Name = "KunstMenuItem";
            KunstMenuItem.Size = new Size(205, 26);
            KunstMenuItem.Text = "Kunst/ Theater";
            // 
            // SportMenuItem
            // 
            SportMenuItem.CheckOnClick = true;
            SportMenuItem.Name = "SportMenuItem";
            SportMenuItem.Size = new Size(205, 26);
            SportMenuItem.Text = "Sport";
            // 
            // VerschiedenesMenuItem
            // 
            VerschiedenesMenuItem.CheckOnClick = true;
            VerschiedenesMenuItem.Name = "VerschiedenesMenuItem";
            VerschiedenesMenuItem.Size = new Size(205, 26);
            VerschiedenesMenuItem.Text = "Verschiedenes";
            // 
            // DatumFilterDropDownButton
            // 
            DatumFilterDropDownButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DatumFilterDropDownButton.Image = (Image)resources.GetObject("DatumFilterDropDownButton.Image");
            DatumFilterDropDownButton.ImageTransparentColor = Color.Magenta;
            DatumFilterDropDownButton.Name = "DatumFilterDropDownButton";
            DatumFilterDropDownButton.Size = new Size(105, 24);
            DatumFilterDropDownButton.Text = "Datum Filter";
            DatumFilterDropDownButton.Click += DatumFilter_Click;
            // 
            // AnmeldenButton
            // 
            AnmeldenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AnmeldenButton.Image = (Image)resources.GetObject("AnmeldenButton.Image");
            AnmeldenButton.ImageTransparentColor = Color.Magenta;
            AnmeldenButton.Name = "AnmeldenButton";
            AnmeldenButton.Size = new Size(81, 24);
            AnmeldenButton.Text = "Anmelden";
            AnmeldenButton.Click += AnmeldenButton_Click;
            // 
            // RegistrierenButton
            // 
            RegistrierenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            RegistrierenButton.Image = (Image)resources.GetObject("RegistrierenButton.Image");
            RegistrierenButton.ImageTransparentColor = Color.Magenta;
            RegistrierenButton.Name = "RegistrierenButton";
            RegistrierenButton.Size = new Size(92, 24);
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
            InfoButton.Size = new Size(39, 24);
            InfoButton.Text = "Info";
            InfoButton.Click += InfoButton_Click;
            // 
            // InfoEigButton
            // 
            InfoEigButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            InfoEigButton.Image = (Image)resources.GetObject("InfoEigButton.Image");
            InfoEigButton.ImageTransparentColor = Color.Magenta;
            InfoEigButton.Name = "InfoEigButton";
            InfoEigButton.Size = new Size(67, 24);
            InfoEigButton.Text = "Info Eig.";
            InfoEigButton.Click += InfoEigButton_Click;
            // 
            // UpdateDBButton
            // 
            UpdateDBButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateDBButton.Image = (Image)resources.GetObject("UpdateDBButton.Image");
            UpdateDBButton.ImageTransparentColor = Color.Magenta;
            UpdateDBButton.Name = "UpdateDBButton";
            UpdateDBButton.Size = new Size(82, 24);
            UpdateDBButton.Text = "UpdateDB";
            UpdateDBButton.Click += UpdateDBButton_Click;
            // 
            // UpdateCoordinatesButton
            // 
            UpdateCoordinatesButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateCoordinatesButton.Image = (Image)resources.GetObject("UpdateCoordinatesButton.Image");
            UpdateCoordinatesButton.ImageTransparentColor = Color.Magenta;
            UpdateCoordinatesButton.Name = "UpdateCoordinatesButton";
            UpdateCoordinatesButton.Size = new Size(142, 31);
            UpdateCoordinatesButton.Text = "UpdateCoordinates";
            UpdateCoordinatesButton.Click += UpdateCoordinatesButton_Click;
            // 
            // EventErstellenButton
            // 
            EventErstellenButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            EventErstellenButton.Location = new Point(549, 178);
            EventErstellenButton.Margin = new Padding(2, 2, 2, 2);
            EventErstellenButton.Name = "EventErstellenButton";
            EventErstellenButton.Size = new Size(96, 58);
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ErinnerungButton.Location = new Point(549, 290);
            ErinnerungButton.Margin = new Padding(2, 2, 2, 2);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(96, 48);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += ErinnerungButton_Click;
            // 
            // RouteButton
            // 
            RouteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RouteButton.Location = new Point(549, 102);
            RouteButton.Margin = new Padding(2, 2, 2, 2);
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(96, 48);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
            AbmeldenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AbmeldenButton.Location = new Point(549, 390);
            AbmeldenButton.Margin = new Padding(2, 2, 2, 2);
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(96, 28);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // mapPanel
            // 
            mapPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mapPanel.Location = new Point(14, 60);
            mapPanel.Margin = new Padding(5, 4, 5, 4);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(498, 354);
            mapPanel.TabIndex = 5;
            // 
            // buttonStandortAngeben
            // 
            buttonStandortAngeben.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonStandortAngeben.Location = new Point(549, 38);
            buttonStandortAngeben.Margin = new Padding(3, 4, 3, 4);
            buttonStandortAngeben.Name = "buttonStandortAngeben";
            buttonStandortAngeben.Size = new Size(96, 56);
            buttonStandortAngeben.TabIndex = 7;
            buttonStandortAngeben.Text = "Standort angeben";
            buttonStandortAngeben.UseVisualStyleBackColor = true;
            buttonStandortAngeben.Click += buttonStandortAnzeigen_Click;
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(651, 430);
            Controls.Add(buttonStandortAngeben);
            Controls.Add(mapPanel);
            Controls.Add(AbmeldenButton);
            Controls.Add(RouteButton);
            Controls.Add(ErinnerungButton);
            Controls.Add(EventErstellenButton);
            Controls.Add(toolStrip1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Startseite";
            Text = "Event Map";
            Load += Startseite_Load;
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
        private ToolStripDropDownButton EventFilterDropDownButton;
        private ToolStripDropDownButton DatumFilterDropDownButton;
        private ToolStripButton AnmeldenButton;
        private ToolStripButton RegistrierenButton;
        private ToolStripButton InfoButton;
        private ToolStripButton InfoEigButton;
        private Panel mapPanel;
        private ToolStripButton UpdateDBButton;
        private ToolStripMenuItem StrassenfestMenuItem;
        private ToolStripMenuItem WeihnachtsmarktMenuItem;
        private ToolStripMenuItem AlleEventsMenuItem;
        private ToolStripButton UpdateCoordinatesButton;
        private ToolStripMenuItem KonzertMenuItem;
        private Button buttonStandortAngeben;
        private ToolStripMenuItem KunstMenuItem;
        private ToolStripMenuItem SportMenuItem;
        private ToolStripMenuItem VerschiedenesMenuItem;
    }
}
