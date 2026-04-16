using language;
namespace GrafoCastle.Windows_Forms
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.applicationMenu1 = new DevExpress.XtraBars.Ribbon.ApplicationMenu(this.components);
            this.barButtonGroup1 = new DevExpress.XtraBars.BarButtonGroup();
            this.barButtonGroup2 = new DevExpress.XtraBars.BarButtonGroup();
            this.barButtonGroup3 = new DevExpress.XtraBars.BarButtonGroup();
            this.tomarMuestraBto = new DevExpress.XtraBars.BarButtonItem();
            this.abrirMuestraBto = new DevExpress.XtraBars.BarButtonItem();
            this.nuevaPersonaBto = new DevExpress.XtraBars.BarButtonItem();
            this.verPersonasBto = new DevExpress.XtraBars.BarButtonItem();
            this.ayudaBto = new DevExpress.XtraBars.BarButtonItem();
            this.listarMuestrasBto = new DevExpress.XtraBars.BarButtonItem();
            this.acercaDeBto = new DevExpress.XtraBars.BarButtonItem();
            this.wizardBto = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.Personas = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.clientPanel = new DevExpress.XtraEditors.PanelControl();
            this.logoFlash = new AxShockwaveFlashObjects.AxShockwaveFlash();
            this.label1 = new System.Windows.Forms.Label();
            this.defaultBarAndDockingController1 = new DevExpress.XtraBars.DefaultBarAndDockingController(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tomarMuestraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirMuestraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarMuestrasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nuevaPersonaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarPersonasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ayudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationMenu1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientPanel)).BeginInit();
            this.clientPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoFlash)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationButtonDropDownControl = this.applicationMenu1;
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonGroup1,
            this.barButtonGroup2,
            this.barButtonGroup3,
            this.tomarMuestraBto,
            this.abrirMuestraBto,
            this.nuevaPersonaBto,
            this.verPersonasBto,
            this.ayudaBto,
            this.listarMuestrasBto,
            this.acercaDeBto,
            this.wizardBto});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 25;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.SelectedPage = this.ribbonPage1;
            this.ribbon.Size = new System.Drawing.Size(680, 148);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // applicationMenu1
            // 
            this.applicationMenu1.BottomPaneControlContainer = null;
            this.applicationMenu1.Name = "applicationMenu1";
            this.applicationMenu1.Ribbon = this.ribbon;
            this.applicationMenu1.RightPaneControlContainer = null;
            // 
            // barButtonGroup1
            // 
            this.barButtonGroup1.Caption = "barButtonGroup1";
            this.barButtonGroup1.Id = 5;
            this.barButtonGroup1.Name = "barButtonGroup1";
            // 
            // barButtonGroup2
            // 
            this.barButtonGroup2.Caption = "barButtonGroup2";
            this.barButtonGroup2.Id = 6;
            this.barButtonGroup2.Name = "barButtonGroup2";
            // 
            // barButtonGroup3
            // 
            this.barButtonGroup3.Caption = "barButtonGroup3";
            this.barButtonGroup3.Glyph = global::GrafoCastle.Properties.Resources.carpeta_mac;
            this.barButtonGroup3.Id = 7;
            this.barButtonGroup3.Name = "barButtonGroup3";
            // 
            // tomarMuestraBto
            // 
            this.tomarMuestraBto.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tomarMuestraBto.Appearance.Options.UseFont = true;
            this.tomarMuestraBto.Caption = "Tomar Muestra";
            this.tomarMuestraBto.Id = 11;
            this.tomarMuestraBto.LargeGlyph = global::GrafoCastle.Properties.Resources.Vista__228_;
            this.tomarMuestraBto.LargeWidth = 70;
            this.tomarMuestraBto.Name = "tomarMuestraBto";
            this.tomarMuestraBto.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.tomarMuestraBto.SmallWithoutTextWidth = 1000;
            this.tomarMuestraBto.SmallWithTextWidth = 1000;
            this.tomarMuestraBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.tomarMuestraBto_ItemClick);
            // 
            // abrirMuestraBto
            // 
            this.abrirMuestraBto.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.abrirMuestraBto.Appearance.Options.UseFont = true;
            this.abrirMuestraBto.Caption = "Abrir Muestra";
            this.abrirMuestraBto.Id = 13;
            this.abrirMuestraBto.LargeGlyph = global::GrafoCastle.Properties.Resources.abrirMuestra_ico;
            this.abrirMuestraBto.LargeWidth = 70;
            this.abrirMuestraBto.Name = "abrirMuestraBto";
            this.abrirMuestraBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.abrirMuestraBto_ItemClick);
            // 
            // nuevaPersonaBto
            // 
            this.nuevaPersonaBto.Caption = "Nueva Persona";
            this.nuevaPersonaBto.Id = 14;
            this.nuevaPersonaBto.LargeGlyph = global::GrafoCastle.Properties.Resources.nuevaPersona_ico;
            this.nuevaPersonaBto.LargeWidth = 70;
            this.nuevaPersonaBto.Name = "nuevaPersonaBto";
            this.nuevaPersonaBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.nuevaPersonaBto_ItemClick);
            // 
            // verPersonasBto
            // 
            this.verPersonasBto.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verPersonasBto.Appearance.Options.UseFont = true;
            this.verPersonasBto.Caption = "ListarPersonas";
            this.verPersonasBto.Id = 16;
            this.verPersonasBto.LargeGlyph = global::GrafoCastle.Properties.Resources.Vista__41_;
            this.verPersonasBto.LargeWidth = 70;
            this.verPersonasBto.Name = "verPersonasBto";
            this.verPersonasBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.verPersonasBto_ItemClick);
            // 
            // ayudaBto
            // 
            this.ayudaBto.Caption = "Ayuda";
            this.ayudaBto.Id = 17;
            this.ayudaBto.LargeGlyph = global::GrafoCastle.Properties.Resources.Vista__33_;
            this.ayudaBto.LargeWidth = 70;
            this.ayudaBto.Name = "ayudaBto";
            this.ayudaBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ayudaBto_ItemClick);
            // 
            // listarMuestrasBto
            // 
            this.listarMuestrasBto.Caption = "Listar Muestras";
            this.listarMuestrasBto.Id = 18;
            this.listarMuestrasBto.LargeGlyph = global::GrafoCastle.Properties.Resources.listarMuestras_ico;
            this.listarMuestrasBto.LargeWidth = 70;
            this.listarMuestrasBto.Name = "listarMuestrasBto";
            this.listarMuestrasBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.listarMuestrasBto_ItemClick);
            // 
            // acercaDeBto
            // 
            this.acercaDeBto.Caption = "Acerca De";
            this.acercaDeBto.Id = 19;
            this.acercaDeBto.LargeGlyph = global::GrafoCastle.Properties.Resources.Vista__45_;
            this.acercaDeBto.LargeWidth = 70;
            this.acercaDeBto.Name = "acercaDeBto";
            this.acercaDeBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.acercaDeBto_ItemClick);
            // 
            // wizardBto
            // 
            this.wizardBto.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wizardBto.Appearance.Options.UseFont = true;
            this.wizardBto.Caption = "Configuración";
            this.wizardBto.Id = 21;
            this.wizardBto.LargeGlyph = global::GrafoCastle.Properties.Resources.settings_ico;
            this.wizardBto.Name = "wizardBto";
            this.wizardBto.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.wizardBto_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.Personas,
            this.ribbonPageGroup2});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Menu";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.tomarMuestraBto);
            this.ribbonPageGroup1.ItemLinks.Add(this.abrirMuestraBto);
            this.ribbonPageGroup1.ItemLinks.Add(this.listarMuestrasBto);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "Muestras";
            // 
            // Personas
            // 
            this.Personas.ItemLinks.Add(this.nuevaPersonaBto);
            this.Personas.ItemLinks.Add(this.verPersonasBto);
            this.Personas.Name = "Personas";
            this.Personas.Text = "Personas";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.ItemLinks.Add(this.wizardBto);
            this.ribbonPageGroup2.ItemLinks.Add(this.ayudaBto);
            this.ribbonPageGroup2.ItemLinks.Add(this.acercaDeBto);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            this.ribbonPageGroup2.Text = "Programa";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 619);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(680, 23);
            // 
            // clientPanel
            // 
            this.clientPanel.Appearance.BackColor = System.Drawing.Color.White;
            this.clientPanel.Appearance.Options.UseBackColor = true;
            this.clientPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.clientPanel.Controls.Add(this.logoFlash);
            this.clientPanel.Controls.Add(this.label1);
            this.clientPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clientPanel.Location = new System.Drawing.Point(0, 148);
            this.clientPanel.Name = "clientPanel";
            this.clientPanel.Size = new System.Drawing.Size(680, 471);
            this.clientPanel.TabIndex = 2;
            // 
            // logoFlash
            // 
            this.logoFlash.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.logoFlash.Enabled = true;
            this.logoFlash.Location = new System.Drawing.Point(148, 25);
            this.logoFlash.Name = "logoFlash";
            this.logoFlash.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("logoFlash.OcxState")));
            this.logoFlash.Size = new System.Drawing.Size(377, 209);
            this.logoFlash.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 428);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(371, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Software Profesional de Análisis Grafológico";
            this.label1.Visible = false;
            // 
            // defaultBarAndDockingController1
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.SkinName = "Black";
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "GrafoCastle";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.BalloonTipClicked += new System.EventHandler(this.notifyIcon1_BalloonTipClicked);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tomarMuestraToolStripMenuItem,
            this.abrirMuestraToolStripMenuItem,
            this.listarMuestrasToolStripMenuItem,
            this.nuevaPersonaToolStripMenuItem,
            this.listarPersonasToolStripMenuItem,
            this.ayudaToolStripMenuItem,
            this.acercaDeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(159, 158);
            // 
            // tomarMuestraToolStripMenuItem
            // 
            this.tomarMuestraToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.Vista__228_;
            this.tomarMuestraToolStripMenuItem.Name = "tomarMuestraToolStripMenuItem";
            this.tomarMuestraToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.tomarMuestraToolStripMenuItem.Text = "Tomar Muestra";
            this.tomarMuestraToolStripMenuItem.Click += new System.EventHandler(this.tomarMuestraToolStripMenuItem_Click);
            // 
            // abrirMuestraToolStripMenuItem
            // 
            this.abrirMuestraToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.abrirMuestra_ico;
            this.abrirMuestraToolStripMenuItem.Name = "abrirMuestraToolStripMenuItem";
            this.abrirMuestraToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.abrirMuestraToolStripMenuItem.Text = "Abrir Muestra";
            this.abrirMuestraToolStripMenuItem.Click += new System.EventHandler(this.abrirMuestraToolStripMenuItem_Click);
            // 
            // listarMuestrasToolStripMenuItem
            // 
            this.listarMuestrasToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.listarMuestras_ico;
            this.listarMuestrasToolStripMenuItem.Name = "listarMuestrasToolStripMenuItem";
            this.listarMuestrasToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.listarMuestrasToolStripMenuItem.Click += new System.EventHandler(this.listarMuestrasToolStripMenuItem_Click);
            // 
            // nuevaPersonaToolStripMenuItem
            // 
            this.nuevaPersonaToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.nuevaPersona_ico;
            this.nuevaPersonaToolStripMenuItem.Name = "nuevaPersonaToolStripMenuItem";
            this.nuevaPersonaToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.nuevaPersonaToolStripMenuItem.Text = "Nueva Persona";
            this.nuevaPersonaToolStripMenuItem.Click += new System.EventHandler(this.nuevaPersonaToolStripMenuItem_Click);
            // 
            // listarPersonasToolStripMenuItem
            // 
            this.listarPersonasToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.Vista__41_;
            this.listarPersonasToolStripMenuItem.Name = "listarPersonasToolStripMenuItem";
            this.listarPersonasToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.listarPersonasToolStripMenuItem.Text = "ListarPersonas";
            this.listarPersonasToolStripMenuItem.Click += new System.EventHandler(this.listarPersonasToolStripMenuItem_Click);
            // 
            // ayudaToolStripMenuItem
            // 
            this.ayudaToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.Vista__33_;
            this.ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            this.ayudaToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem
            // 
            this.acercaDeToolStripMenuItem.Image = global::GrafoCastle.Properties.Resources.Vista__45_;
            this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.acercaDeToolStripMenuItem.Text = "Acerca De";
            this.acercaDeToolStripMenuItem.Click += new System.EventHandler(this.acercaDeToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 642);
            this.Controls.Add(this.clientPanel);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "MainForm";
            this.Ribbon = this.ribbon;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "Grafocastle | Software Profesional de Análisis Grafológico";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationMenu1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientPanel)).EndInit();
            this.clientPanel.ResumeLayout(false);
            this.clientPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoFlash)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private void lenguajes()
        {
            this.tomarMuestraBto.Caption = Lenguaje.getFrase("tomarMuestra");
            this.abrirMuestraBto.Caption = Lenguaje.getFrase("abrirMuestra");
            this.nuevaPersonaBto.Caption = Lenguaje.getFrase("nuevaPersona");
            this.verPersonasBto.Caption = Lenguaje.getFrase("listarPersonas");
            this.ayudaBto.Caption = Lenguaje.getFrase("ayuda");
            this.listarMuestrasBto.Caption = Lenguaje.getFrase("listarMuestra");
            this.acercaDeBto.Caption = Lenguaje.getFrase("acercaDe");
            this.ribbonPageGroup1.Text = Lenguaje.getFrase("muestras");
            this.Personas.Text = Lenguaje.getFrase("personas");
            this.ribbonPageGroup2.Text = Lenguaje.getFrase("programa");
            this.label1.Text = Lenguaje.getFrase("descripcionGrafocastle");
            this.tomarMuestraToolStripMenuItem.Text = Lenguaje.getFrase("tomarMuestra");
            this.abrirMuestraToolStripMenuItem.Text = Lenguaje.getFrase("abrirMuestra");
            this.listarMuestrasToolStripMenuItem.Text = Lenguaje.getFrase("listarMuestras");
            this.nuevaPersonaToolStripMenuItem.Text = Lenguaje.getFrase("nuevaPersona");
            this.listarPersonasToolStripMenuItem.Text = Lenguaje.getFrase("listarPersonas");
            this.ayudaToolStripMenuItem.Text = Lenguaje.getFrase("ayuda");
            this.acercaDeToolStripMenuItem.Text = Lenguaje.getFrase("acercaDe");
            this.Text = Lenguaje.getFrase("mainTitulo");

        
        
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraEditors.PanelControl clientPanel;
        private DevExpress.XtraBars.DefaultBarAndDockingController defaultBarAndDockingController1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup Personas;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroup1;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroup2;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroup3;
        private DevExpress.XtraBars.BarButtonItem tomarMuestraBto;
        private DevExpress.XtraBars.BarButtonItem abrirMuestraBto;
        private DevExpress.XtraBars.BarButtonItem nuevaPersonaBto;
        private DevExpress.XtraBars.BarButtonItem verPersonasBto;
        private DevExpress.XtraBars.BarButtonItem ayudaBto;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem listarMuestrasBto;
        private DevExpress.XtraBars.BarButtonItem acercaDeBto;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tomarMuestraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abrirMuestraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarMuestrasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nuevaPersonaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarPersonasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ayudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
        private DevExpress.XtraBars.BarButtonItem wizardBto;
        private DevExpress.XtraBars.Ribbon.ApplicationMenu applicationMenu1;
        private AxShockwaveFlashObjects.AxShockwaveFlash logoFlash;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}