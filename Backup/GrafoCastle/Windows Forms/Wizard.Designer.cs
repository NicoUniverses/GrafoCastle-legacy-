namespace GrafoCastle.Windows_Forms
{
    partial class Wizard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Wizard));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.wizardControl1 = new DevExpress.XtraWizard.WizardControl();
            this.welcomeWizardPage1 = new DevExpress.XtraWizard.WelcomeWizardPage();
            this.wizardPage1 = new DevExpress.XtraWizard.WizardPage();
            this.organizacionLabel = new DevExpress.XtraEditors.LabelControl();
            this.organizacionTbx = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.nombreLabel = new DevExpress.XtraEditors.LabelControl();
            this.nombreTbx = new DevExpress.XtraEditors.TextEdit();
            this.completionWizardPage1 = new DevExpress.XtraWizard.CompletionWizardPage();
            this.memoEdit1 = new DevExpress.XtraEditors.MemoEdit();
            this.wizardPage2 = new DevExpress.XtraWizard.WizardPage();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.anchoLabel = new DevExpress.XtraEditors.LabelControl();
            this.altoLabel = new DevExpress.XtraEditors.LabelControl();
            this.monitorAnchoTbx = new DevExpress.XtraEditors.TextEdit();
            this.monitorAltoTbx = new DevExpress.XtraEditors.TextEdit();
            this.wizardPage3 = new DevExpress.XtraWizard.WizardPage();
            this.lenguajeMenu = new System.Windows.Forms.ComboBox();
            this.defaultBarAndDockingController1 = new DevExpress.XtraBars.DefaultBarAndDockingController(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wizardControl1)).BeginInit();
            this.wizardControl1.SuspendLayout();
            this.wizardPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.organizacionTbx.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nombreTbx.Properties)).BeginInit();
            this.completionWizardPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit1.Properties)).BeginInit();
            this.wizardPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.monitorAnchoTbx.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.monitorAltoTbx.Properties)).BeginInit();
            this.wizardPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(704, 52);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 435);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(704, 23);
            // 
            // wizardControl1
            // 
            this.wizardControl1.Controls.Add(this.welcomeWizardPage1);
            this.wizardControl1.Controls.Add(this.wizardPage1);
            this.wizardControl1.Controls.Add(this.completionWizardPage1);
            this.wizardControl1.Controls.Add(this.wizardPage2);
            this.wizardControl1.Controls.Add(this.wizardPage3);
            this.wizardControl1.Name = "wizardControl1";
            this.wizardControl1.Pages.AddRange(new DevExpress.XtraWizard.BaseWizardPage[] {
            this.welcomeWizardPage1,
            this.wizardPage3,
            this.wizardPage1,
            this.wizardPage2,
            this.completionWizardPage1});
            this.wizardControl1.PrevClick += new DevExpress.XtraWizard.WizardCommandButtonClickEventHandler(this.wizardControl1_PrevClick);
            this.wizardControl1.FinishClick += new System.ComponentModel.CancelEventHandler(this.wizardControl1_FinishClick);
            this.wizardControl1.NextClick += new DevExpress.XtraWizard.WizardCommandButtonClickEventHandler(this.wizardControl1_NextClick);
            this.wizardControl1.CancelClick += new System.ComponentModel.CancelEventHandler(this.wizardControl1_CancelClick);
            // 
            // welcomeWizardPage1
            // 
            this.welcomeWizardPage1.IntroductionText = "Wizart to calibrato your GrafoCastle";
            this.welcomeWizardPage1.Name = "welcomeWizardPage1";
            this.welcomeWizardPage1.Size = new System.Drawing.Size(487, 250);
            this.welcomeWizardPage1.Text = "Wizard";
            // 
            // wizardPage1
            // 
            this.wizardPage1.Controls.Add(this.organizacionLabel);
            this.wizardPage1.Controls.Add(this.organizacionTbx);
            this.wizardPage1.Controls.Add(this.labelControl2);
            this.wizardPage1.Controls.Add(this.nombreLabel);
            this.wizardPage1.Controls.Add(this.nombreTbx);
            this.wizardPage1.DescriptionText = "Input your dates";
            this.wizardPage1.Name = "wizardPage1";
            this.wizardPage1.Size = new System.Drawing.Size(672, 238);
            this.wizardPage1.Text = "Wizard";
            // 
            // organizacionLabel
            // 
            this.organizacionLabel.Location = new System.Drawing.Point(34, 130);
            this.organizacionLabel.Name = "organizacionLabel";
            this.organizacionLabel.Size = new System.Drawing.Size(69, 13);
            this.organizacionLabel.TabIndex = 4;
            this.organizacionLabel.Text = "Organización: ";
            // 
            // organizacionTbx
            // 
            this.organizacionTbx.Location = new System.Drawing.Point(116, 127);
            this.organizacionTbx.MenuManager = this.ribbon;
            this.organizacionTbx.Name = "organizacionTbx";
            this.organizacionTbx.Size = new System.Drawing.Size(166, 20);
            this.organizacionTbx.TabIndex = 3;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(59, 24);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(358, 13);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Ingrese su nombre completo para llevar a cabo la registración del software";
            // 
            // nombreLabel
            // 
            this.nombreLabel.Location = new System.Drawing.Point(59, 90);
            this.nombreLabel.Name = "nombreLabel";
            this.nombreLabel.Size = new System.Drawing.Size(44, 13);
            this.nombreLabel.TabIndex = 1;
            this.nombreLabel.Text = "Nombre: ";
            // 
            // nombreTbx
            // 
            this.nombreTbx.Location = new System.Drawing.Point(116, 87);
            this.nombreTbx.MenuManager = this.ribbon;
            this.nombreTbx.Name = "nombreTbx";
            this.nombreTbx.Size = new System.Drawing.Size(166, 20);
            this.nombreTbx.TabIndex = 0;
            // 
            // completionWizardPage1
            // 
            this.completionWizardPage1.Controls.Add(this.memoEdit1);
            this.completionWizardPage1.FinishText = "";
            this.completionWizardPage1.Name = "completionWizardPage1";
            this.completionWizardPage1.Size = new System.Drawing.Size(487, 250);
            // 
            // memoEdit1
            // 
            this.memoEdit1.EditValue = "Ahora necesitara";
            this.memoEdit1.Location = new System.Drawing.Point(0, 3);
            this.memoEdit1.MenuManager = this.ribbon;
            this.memoEdit1.Name = "memoEdit1";
            this.memoEdit1.Size = new System.Drawing.Size(481, 131);
            this.memoEdit1.TabIndex = 0;
            // 
            // wizardPage2
            // 
            this.wizardPage2.Controls.Add(this.pictureBox1);
            this.wizardPage2.Controls.Add(this.anchoLabel);
            this.wizardPage2.Controls.Add(this.altoLabel);
            this.wizardPage2.Controls.Add(this.monitorAnchoTbx);
            this.wizardPage2.Controls.Add(this.monitorAltoTbx);
            this.wizardPage2.DescriptionText = "Calibre su tableta";
            this.wizardPage2.Name = "wizardPage2";
            this.wizardPage2.Size = new System.Drawing.Size(672, 238);
            this.wizardPage2.Text = "Wizard";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GrafoCastle.Properties.Resources.monitor2;
            this.pictureBox1.Location = new System.Drawing.Point(365, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(244, 189);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // anchoLabel
            // 
            this.anchoLabel.Location = new System.Drawing.Point(78, 92);
            this.anchoLabel.Name = "anchoLabel";
            this.anchoLabel.Size = new System.Drawing.Size(54, 13);
            this.anchoLabel.TabIndex = 3;
            this.anchoLabel.Text = "Ancho (X): ";
            // 
            // altoLabel
            // 
            this.altoLabel.Location = new System.Drawing.Point(89, 48);
            this.altoLabel.Name = "altoLabel";
            this.altoLabel.Size = new System.Drawing.Size(43, 13);
            this.altoLabel.TabIndex = 2;
            this.altoLabel.Text = "Alto (Y): ";
            // 
            // monitorAnchoTbx
            // 
            this.monitorAnchoTbx.Location = new System.Drawing.Point(144, 89);
            this.monitorAnchoTbx.MenuManager = this.ribbon;
            this.monitorAnchoTbx.Name = "monitorAnchoTbx";
            this.monitorAnchoTbx.Size = new System.Drawing.Size(100, 20);
            this.monitorAnchoTbx.TabIndex = 1;
            // 
            // monitorAltoTbx
            // 
            this.monitorAltoTbx.Location = new System.Drawing.Point(144, 45);
            this.monitorAltoTbx.MenuManager = this.ribbon;
            this.monitorAltoTbx.Name = "monitorAltoTbx";
            this.monitorAltoTbx.Properties.Mask.EditMask = "n";
            this.monitorAltoTbx.Size = new System.Drawing.Size(100, 20);
            this.monitorAltoTbx.TabIndex = 0;
            // 
            // wizardPage3
            // 
            this.wizardPage3.Controls.Add(this.lenguajeMenu);
            this.wizardPage3.DescriptionText = "Select your language";
            this.wizardPage3.Name = "wizardPage3";
            this.wizardPage3.Size = new System.Drawing.Size(672, 238);
            this.wizardPage3.Text = "Wizard";
            // 
            // lenguajeMenu
            // 
            this.lenguajeMenu.Items.AddRange(new object[] {
            "English",
            "Espanol",
            "Français",
            "Italiano",
            "Portugues",
            "Deutsch"});
            this.lenguajeMenu.Location = new System.Drawing.Point(264, 109);
            this.lenguajeMenu.Name = "lenguajeMenu";
            this.lenguajeMenu.Size = new System.Drawing.Size(144, 21);
            this.lenguajeMenu.TabIndex = 3;
            // 
            // defaultBarAndDockingController1
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.SkinName = "Black";
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // Wizard
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 458);
            this.Controls.Add(this.wizardControl1);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Wizard";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "Wizard";
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wizardControl1)).EndInit();
            this.wizardControl1.ResumeLayout(false);
            this.wizardPage1.ResumeLayout(false);
            this.wizardPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.organizacionTbx.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nombreTbx.Properties)).EndInit();
            this.completionWizardPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit1.Properties)).EndInit();
            this.wizardPage2.ResumeLayout(false);
            this.wizardPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.monitorAnchoTbx.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.monitorAltoTbx.Properties)).EndInit();
            this.wizardPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraWizard.WizardControl wizardControl1;
        private DevExpress.XtraWizard.WelcomeWizardPage welcomeWizardPage1;
        private DevExpress.XtraWizard.WizardPage wizardPage1;
        private DevExpress.XtraWizard.CompletionWizardPage completionWizardPage1;
        private DevExpress.XtraEditors.TextEdit nombreTbx;
        private DevExpress.XtraEditors.TextEdit organizacionTbx;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl nombreLabel;
        private DevExpress.XtraWizard.WizardPage wizardPage2;
        private DevExpress.XtraEditors.TextEdit monitorAnchoTbx;
        private DevExpress.XtraEditors.TextEdit monitorAltoTbx;
        private DevExpress.XtraEditors.LabelControl anchoLabel;
        private DevExpress.XtraEditors.LabelControl altoLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.MemoEdit memoEdit1;
        private DevExpress.XtraBars.DefaultBarAndDockingController defaultBarAndDockingController1;
        private DevExpress.XtraWizard.WizardPage wizardPage3;
        private System.Windows.Forms.ComboBox lenguajeMenu;
        private DevExpress.XtraEditors.LabelControl organizacionLabel;
    }
}