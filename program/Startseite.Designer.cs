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
            LoeschenButten = new Button();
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
            toolStrip1.Padding = new Padding(0, 0, 3, 0);
            toolStrip1.Size = new Size(814, 34);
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
            EventFilterDropDownButton.Size = new Size(116, 29);
            EventFilterDropDownButton.Text = "Event Filter";
            EventFilterDropDownButton.Click += EventFilterDropDownButton_Click;
            // 
            // AlleEventsMenuItem
            // 
            AlleEventsMenuItem.CheckOnClick = true;
            AlleEventsMenuItem.Name = "AlleEventsMenuItem";
            AlleEventsMenuItem.Size = new Size(270, 34);
            AlleEventsMenuItem.Text = "Alle Events";
            // 
            // StrassenfestMenuItem
            // 
            StrassenfestMenuItem.CheckOnClick = true;
            StrassenfestMenuItem.Name = "StrassenfestMenuItem";
            StrassenfestMenuItem.Size = new Size(270, 34);
            StrassenfestMenuItem.Text = "Straßenfest";
            // 
            // WeihnachtsmarktMenuItem
            // 
            WeihnachtsmarktMenuItem.CheckOnClick = true;
            WeihnachtsmarktMenuItem.Name = "WeihnachtsmarktMenuItem";
            WeihnachtsmarktMenuItem.Size = new Size(270, 34);
            WeihnachtsmarktMenuItem.Text = "Weihnachtsmarkt";
            // 
            // KonzertMenuItem
            // 
            KonzertMenuItem.CheckOnClick = true;
            KonzertMenuItem.Name = "KonzertMenuItem";
            KonzertMenuItem.Size = new Size(270, 34);
            KonzertMenuItem.Text = "Konzert";
            KonzertMenuItem.Click += KonzertMenuItem_Click;
            // 
            // KunstMenuItem
            // 
            KunstMenuItem.CheckOnClick = true;
            KunstMenuItem.Name = "KunstMenuItem";
            KunstMenuItem.Size = new Size(270, 34);
            KunstMenuItem.Text = "Kunst/ Theater";
            // 
            // SportMenuItem
            // 
            SportMenuItem.CheckOnClick = true;
            SportMenuItem.Name = "SportMenuItem";
            SportMenuItem.Size = new Size(270, 34);
            SportMenuItem.Text = "Sport";
            // 
            // VerschiedenesMenuItem
            // 
            VerschiedenesMenuItem.CheckOnClick = true;
            VerschiedenesMenuItem.Name = "VerschiedenesMenuItem";
            VerschiedenesMenuItem.Size = new Size(270, 34);
            VerschiedenesMenuItem.Text = "Verschiedenes";
            // 
            // DatumFilterDropDownButton
            // 
            DatumFilterDropDownButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DatumFilterDropDownButton.Image = (Image)resources.GetObject("DatumFilterDropDownButton.Image");
            DatumFilterDropDownButton.ImageTransparentColor = Color.Magenta;
            DatumFilterDropDownButton.Name = "DatumFilterDropDownButton";
            DatumFilterDropDownButton.Size = new Size(127, 29);
            DatumFilterDropDownButton.Text = "Datum Filter";
            DatumFilterDropDownButton.Click += DatumFilter_Click;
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
            // UpdateDBButton
            // 
            UpdateDBButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateDBButton.Image = (Image)resources.GetObject("UpdateDBButton.Image");
            UpdateDBButton.ImageTransparentColor = Color.Magenta;
            UpdateDBButton.Name = "UpdateDBButton";
            UpdateDBButton.Size = new Size(97, 29);
            UpdateDBButton.Text = "UpdateDB";
            UpdateDBButton.Click += UpdateDBButton_Click;
            // 
            // UpdateCoordinatesButton
            // 
            UpdateCoordinatesButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateCoordinatesButton.Image = (Image)resources.GetObject("UpdateCoordinatesButton.Image");
            UpdateCoordinatesButton.ImageTransparentColor = Color.Magenta;
            UpdateCoordinatesButton.Name = "UpdateCoordinatesButton";
            UpdateCoordinatesButton.Size = new Size(170, 29);
            UpdateCoordinatesButton.Text = "UpdateCoordinates";
            UpdateCoordinatesButton.Click += UpdateCoordinatesButton_Click;
            // 
            // EventErstellenButton
            // 
            EventErstellenButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            EventErstellenButton.Location = new Point(686, 222);
            EventErstellenButton.Name = "EventErstellenButton";
            EventErstellenButton.Size = new Size(120, 73);
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ErinnerungButton.Location = new Point(686, 362);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(120, 60);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += ErinnerungButton_Click;
            // 
            // RouteButton
            // 
            RouteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RouteButton.Location = new Point(686, 127);
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(120, 60);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
            AbmeldenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AbmeldenButton.Location = new Point(686, 487);
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(120, 35);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // mapPanel
            // 
            mapPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mapPanel.Location = new Point(17, 75);
            mapPanel.Margin = new Padding(6, 5, 6, 5);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(623, 443);
            mapPanel.TabIndex = 5;
            // 
            // LoeschenButten
            // 
            LoeschenButten.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            LoeschenButten.FlatStyle = FlatStyle.System;
            LoeschenButten.Location = new Point(686, 302);
            LoeschenButten.Margin = new Padding(4, 3, 4, 3);
            LoeschenButten.Name = "LoeschenButten";
            LoeschenButten.Size = new Size(120, 53);
            LoeschenButten.TabIndex = 6;
            LoeschenButten.Text = "Löschen";
            LoeschenButten.UseVisualStyleBackColor = true;
            LoeschenButten.Click += LoeschenButten_Click;
            // 
            // buttonStandortAngeben
            // 
            buttonStandortAngeben.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonStandortAngeben.Location = new Point(686, 48);
            buttonStandortAngeben.Margin = new Padding(4, 5, 4, 5);
            buttonStandortAngeben.Name = "buttonStandortAngeben";
            buttonStandortAngeben.Size = new Size(120, 70);
            buttonStandortAngeben.TabIndex = 7;
            buttonStandortAngeben.Text = "Standort angeben";
            buttonStandortAngeben.UseVisualStyleBackColor = true;
            buttonStandortAngeben.Click += buttonStandortAnzeigen_Click;
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(814, 537);
            Controls.Add(buttonStandortAngeben);
            Controls.Add(LoeschenButten);
            Controls.Add(mapPanel);
            Controls.Add(AbmeldenButton);
            Controls.Add(RouteButton);
            Controls.Add(ErinnerungButton);
            Controls.Add(EventErstellenButton);
            Controls.Add(toolStrip1);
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
        private Button LoeschenButten;
        private Button buttonStandortAngeben;
        private ToolStripMenuItem KunstMenuItem;
        private ToolStripMenuItem SportMenuItem;
        private ToolStripMenuItem VerschiedenesMenuItem;
    }
}
