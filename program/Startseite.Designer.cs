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
            mapPanel = new Panel();
            UpdateDBButton = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { EventFilter, DatumFilter, AnmeldenButton, RegistrierenButton, InfoButton, InfoEigButton, UpdateDBButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 4, 0);
            toolStrip1.Size = new Size(1059, 42);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // EventFilter
            // 
            EventFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EventFilter.Image = (Image)resources.GetObject("EventFilter.Image");
            EventFilter.ImageTransparentColor = Color.Magenta;
            EventFilter.Name = "EventFilter";
            EventFilter.Size = new Size(155, 36);
            EventFilter.Text = "Event Filter";
            // 
            // DatumFilter
            // 
            DatumFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DatumFilter.Image = (Image)resources.GetObject("DatumFilter.Image");
            DatumFilter.ImageTransparentColor = Color.Magenta;
            DatumFilter.Name = "DatumFilter";
            DatumFilter.Size = new Size(168, 36);
            DatumFilter.Text = "Datum Filter";
            // 
            // AnmeldenButton
            // 
            AnmeldenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AnmeldenButton.Image = (Image)resources.GetObject("AnmeldenButton.Image");
            AnmeldenButton.ImageTransparentColor = Color.Magenta;
            AnmeldenButton.Name = "AnmeldenButton";
            AnmeldenButton.Size = new Size(128, 36);
            AnmeldenButton.Text = "Anmelden";
            AnmeldenButton.Click += AnmeldenButton_Click;
            // 
            // RegistrierenButton
            // 
            RegistrierenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            RegistrierenButton.Image = (Image)resources.GetObject("RegistrierenButton.Image");
            RegistrierenButton.ImageTransparentColor = Color.Magenta;
            RegistrierenButton.Name = "RegistrierenButton";
            RegistrierenButton.Size = new Size(144, 36);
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
            InfoButton.Size = new Size(60, 36);
            InfoButton.Text = "Info";
            InfoButton.Click += InfoButton_Click;
            // 
            // InfoEigButton
            // 
            InfoEigButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            InfoEigButton.Image = (Image)resources.GetObject("InfoEigButton.Image");
            InfoEigButton.ImageTransparentColor = Color.Magenta;
            InfoEigButton.Name = "InfoEigButton";
            InfoEigButton.Size = new Size(104, 36);
            InfoEigButton.Text = "Info Eig.";
            InfoEigButton.Click += InfoEigButton_Click;
            // 
            // EventErstellenButton
            // 
            EventErstellenButton.Location = new Point(891, 64);
            EventErstellenButton.Margin = new Padding(4, 4, 4, 4);
            EventErstellenButton.Name = "EventErstellenButton";
            EventErstellenButton.Size = new Size(156, 94);
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Location = new Point(891, 166);
            ErinnerungButton.Margin = new Padding(4, 4, 4, 4);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(156, 77);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += EventErstellenButton_Click;
            // 
            // RouteButton
            // 
            RouteButton.Location = new Point(891, 269);
            RouteButton.Margin = new Padding(4, 4, 4, 4);
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(156, 77);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
            AbmeldenButton.Location = new Point(891, 625);
            AbmeldenButton.Margin = new Padding(4, 4, 4, 4);
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(156, 45);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // mapPanel
            // 
            mapPanel.Location = new Point(22, 96);
            mapPanel.Margin = new Padding(6, 6, 6, 6);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(810, 565);
            mapPanel.TabIndex = 5;
            // 
            // UpdateDBButton
            // 
            UpdateDBButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateDBButton.Image = (Image)resources.GetObject("UpdateDBButton.Image");
            UpdateDBButton.ImageTransparentColor = Color.Magenta;
            UpdateDBButton.Name = "UpdateDBButton";
            UpdateDBButton.Size = new Size(126, 36);
            UpdateDBButton.Text = "UpdateDB";
            UpdateDBButton.Click += UpdateDBButton_Click;
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1059, 687);
            Controls.Add(mapPanel);
            Controls.Add(AbmeldenButton);
            Controls.Add(RouteButton);
            Controls.Add(ErinnerungButton);
            Controls.Add(EventErstellenButton);
            Controls.Add(toolStrip1);
            Margin = new Padding(4, 4, 4, 4);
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
        private ToolStripDropDownButton EventFilter;
        private ToolStripDropDownButton DatumFilter;
        private ToolStripButton AnmeldenButton;
        private ToolStripButton RegistrierenButton;
        private ToolStripButton InfoButton;
        private ToolStripButton InfoEigButton;
        private Panel mapPanel;
        private ToolStripButton UpdateDBButton;
    }
}
