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
            UpdateDBButton = new ToolStripButton();
            EventErstellenButton = new Button();
            ErinnerungButton = new Button();
            RouteButton = new Button();
            AbmeldenButton = new Button();
            mapPanel = new Panel();
            UpdateCoordinatesButton = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { EventFilter, DatumFilter, AnmeldenButton, RegistrierenButton, InfoButton, InfoEigButton, UpdateDBButton, UpdateCoordinatesButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 2, 0);
            toolStrip1.Size = new Size(570, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // EventFilter
            // 
            EventFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EventFilter.Image = (Image)resources.GetObject("EventFilter.Image");
            EventFilter.ImageTransparentColor = Color.Magenta;
            EventFilter.Name = "EventFilter";
            EventFilter.Size = new Size(78, 22);
            EventFilter.Text = "Event Filter";
            // 
            // DatumFilter
            // 
            DatumFilter.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DatumFilter.Image = (Image)resources.GetObject("DatumFilter.Image");
            DatumFilter.ImageTransparentColor = Color.Magenta;
            DatumFilter.Name = "DatumFilter";
            DatumFilter.Size = new Size(85, 22);
            DatumFilter.Text = "Datum Filter";
            DatumFilter.Click += DatumFilter_Click;
            // 
            // AnmeldenButton
            // 
            AnmeldenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AnmeldenButton.Image = (Image)resources.GetObject("AnmeldenButton.Image");
            AnmeldenButton.ImageTransparentColor = Color.Magenta;
            AnmeldenButton.Name = "AnmeldenButton";
            AnmeldenButton.Size = new Size(66, 22);
            AnmeldenButton.Text = "Anmelden";
            AnmeldenButton.Click += AnmeldenButton_Click;
            // 
            // RegistrierenButton
            // 
            RegistrierenButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            RegistrierenButton.Image = (Image)resources.GetObject("RegistrierenButton.Image");
            RegistrierenButton.ImageTransparentColor = Color.Magenta;
            RegistrierenButton.Name = "RegistrierenButton";
            RegistrierenButton.Size = new Size(73, 22);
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
            InfoButton.Size = new Size(32, 22);
            InfoButton.Text = "Info";
            InfoButton.Click += InfoButton_Click;
            // 
            // InfoEigButton
            // 
            InfoEigButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            InfoEigButton.Image = (Image)resources.GetObject("InfoEigButton.Image");
            InfoEigButton.ImageTransparentColor = Color.Magenta;
            InfoEigButton.Name = "InfoEigButton";
            InfoEigButton.Size = new Size(54, 22);
            InfoEigButton.Text = "Info Eig.";
            InfoEigButton.Click += InfoEigButton_Click;
            // 
            // UpdateDBButton
            // 
            UpdateDBButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateDBButton.Image = (Image)resources.GetObject("UpdateDBButton.Image");
            UpdateDBButton.ImageTransparentColor = Color.Magenta;
            UpdateDBButton.Name = "UpdateDBButton";
            UpdateDBButton.Size = new Size(64, 22);
            UpdateDBButton.Text = "UpdateDB";
            UpdateDBButton.Click += UpdateDBButton_Click;
            // 
            // EventErstellenButton
            // 
            EventErstellenButton.Location = new Point(480, 30);
            EventErstellenButton.Margin = new Padding(2, 2, 2, 2);
            EventErstellenButton.Name = "EventErstellenButton";
            EventErstellenButton.Size = new Size(84, 44);
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Location = new Point(480, 78);
            ErinnerungButton.Margin = new Padding(2, 2, 2, 2);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(84, 36);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += ErinnerungButton_Click;
            // 
            // RouteButton
            // 
            RouteButton.Location = new Point(480, 126);
            RouteButton.Margin = new Padding(2, 2, 2, 2);
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(84, 36);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
            AbmeldenButton.Location = new Point(480, 293);
            AbmeldenButton.Margin = new Padding(2, 2, 2, 2);
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(84, 21);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // mapPanel
            // 
            mapPanel.Location = new Point(12, 45);
            mapPanel.Margin = new Padding(4, 3, 4, 3);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(436, 265);
            mapPanel.TabIndex = 5;
            // 
            // UpdateCoordinatesButton
            // 
            UpdateCoordinatesButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UpdateCoordinatesButton.Image = (Image)resources.GetObject("UpdateCoordinatesButton.Image");
            UpdateCoordinatesButton.ImageTransparentColor = Color.Magenta;
            UpdateCoordinatesButton.Name = "UpdateCoordinatesButton";
            UpdateCoordinatesButton.Size = new Size(113, 19);
            UpdateCoordinatesButton.Text = "UpdateCoordinates";
            UpdateCoordinatesButton.Click += UpdateCoordinatesButton_Click;
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(570, 322);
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
        private ToolStripDropDownButton EventFilter;
        private ToolStripDropDownButton DatumFilter;
        private ToolStripButton AnmeldenButton;
        private ToolStripButton RegistrierenButton;
        private ToolStripButton InfoButton;
        private ToolStripButton InfoEigButton;
        private Panel mapPanel;
        private ToolStripButton UpdateDBButton;
        private ToolStripButton UpdateCoordinatesButton;
    }
}
