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
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { EventFilter, DatumFilter, AnmeldenButton, RegistrierenButton, InfoButton, InfoEigButton, UpdateDBButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 3, 0);
            toolStrip1.Size = new Size(815, 34);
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
            DatumFilter.Click += DatumFilter_Click;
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
            // EventErstellenButton
            // 
            EventErstellenButton.Location = new Point(685, 50);
            EventErstellenButton.Name = "EventErstellenButton";
            EventErstellenButton.Size = new Size(120, 73);
            EventErstellenButton.TabIndex = 1;
            EventErstellenButton.Text = "Event erstellen";
            EventErstellenButton.UseVisualStyleBackColor = true;
            EventErstellenButton.Click += EventErstellenButton_Click;
            // 
            // ErinnerungButton
            // 
            ErinnerungButton.Location = new Point(685, 130);
            ErinnerungButton.Name = "ErinnerungButton";
            ErinnerungButton.Size = new Size(120, 60);
            ErinnerungButton.TabIndex = 2;
            ErinnerungButton.Text = "Erinnerung";
            ErinnerungButton.UseVisualStyleBackColor = true;
            ErinnerungButton.Click += ErinnerungButton_Click;
            // 
            // RouteButton
            // 
            RouteButton.Location = new Point(685, 210);
            RouteButton.Name = "RouteButton";
            RouteButton.Size = new Size(120, 60);
            RouteButton.TabIndex = 3;
            RouteButton.Text = "Route anzeigen";
            RouteButton.UseVisualStyleBackColor = true;
            RouteButton.Click += RouteButton_Click;
            // 
            // AbmeldenButton
            // 
            AbmeldenButton.Location = new Point(685, 488);
            AbmeldenButton.Name = "AbmeldenButton";
            AbmeldenButton.Size = new Size(120, 35);
            AbmeldenButton.TabIndex = 4;
            AbmeldenButton.Text = "Abmelden";
            AbmeldenButton.UseVisualStyleBackColor = true;
            AbmeldenButton.Click += AbmeldenButton_Click;
            // 
            // mapPanel
            // 
            mapPanel.Location = new Point(17, 75);
            mapPanel.Margin = new Padding(5, 5, 5, 5);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(623, 441);
            mapPanel.TabIndex = 5;
            // 
            // Startseite
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(815, 537);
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
