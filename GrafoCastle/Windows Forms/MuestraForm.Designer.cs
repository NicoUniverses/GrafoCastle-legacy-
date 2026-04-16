using language;
namespace GrafoCastle.Windows_Forms
{
    partial class MuestraForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MuestraForm));
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.descartarMuestraLabel = new System.Windows.Forms.ToolStripLabel();
            this.presionVerticalBarLabel = new System.Windows.Forms.Label();
            this.descartarMuestraBto = new System.Windows.Forms.ToolStripButton();
            this.presionHorizontalProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.guardarMuestraLabel = new System.Windows.Forms.ToolStripLabel();
            this.presionLabel = new System.Windows.Forms.ToolStripLabel();
            this.iniciarCapturaBto = new DevExpress.XtraEditors.SimpleButton();
            this.relojLabel = new System.Windows.Forms.Label();
            this.verticalProgressBar1 = new VerticalProgressBar.VerticalProgressBar();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.guardarMuestraBto = new System.Windows.Forms.ToolStripButton();
            this.timerReloj = new System.Windows.Forms.Timer(this.components);
            this.lienzoMuestra = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lienzoMuestra)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 571);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(819, 23);
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(819, 52);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // descartarMuestraLabel
            // 
            this.descartarMuestraLabel.Enabled = false;
            this.descartarMuestraLabel.Name = "descartarMuestraLabel";
            this.descartarMuestraLabel.Size = new System.Drawing.Size(113, 22);
            this.descartarMuestraLabel.Text = "Descartar Muestra";
            this.descartarMuestraLabel.Click += new System.EventHandler(this.descartarMuestraLabel_Click);
            // 
            // presionVerticalBarLabel
            // 
            this.presionVerticalBarLabel.AutoSize = true;
            this.presionVerticalBarLabel.BackColor = System.Drawing.Color.Transparent;
            this.presionVerticalBarLabel.Location = new System.Drawing.Point(726, 538);
            this.presionVerticalBarLabel.Name = "presionVerticalBarLabel";
            this.presionVerticalBarLabel.Size = new System.Drawing.Size(42, 13);
            this.presionVerticalBarLabel.TabIndex = 15;
            this.presionVerticalBarLabel.Text = "Presión";
            // 
            // descartarMuestraBto
            // 
            this.descartarMuestraBto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.descartarMuestraBto.Enabled = false;
            this.descartarMuestraBto.Image = global::GrafoCastle.Properties.Resources.cerrar;
            this.descartarMuestraBto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.descartarMuestraBto.Name = "descartarMuestraBto";
            this.descartarMuestraBto.Size = new System.Drawing.Size(23, 22);
            this.descartarMuestraBto.Text = "Descartar Muestra";
            this.descartarMuestraBto.Click += new System.EventHandler(this.descartarMuestraBto_Click);
            // 
            // presionHorizontalProgressBar
            // 
            this.presionHorizontalProgressBar.ForeColor = System.Drawing.SystemColors.Control;
            this.presionHorizontalProgressBar.Maximum = 1024;
            this.presionHorizontalProgressBar.Name = "presionHorizontalProgressBar";
            this.presionHorizontalProgressBar.Size = new System.Drawing.Size(150, 22);
            // 
            // guardarMuestraLabel
            // 
            this.guardarMuestraLabel.Enabled = false;
            this.guardarMuestraLabel.Name = "guardarMuestraLabel";
            this.guardarMuestraLabel.Size = new System.Drawing.Size(103, 22);
            this.guardarMuestraLabel.Text = "Guardar Muestra";
            this.guardarMuestraLabel.Click += new System.EventHandler(this.guardarMuestraLabel_Click);
            // 
            // presionLabel
            // 
            this.presionLabel.Name = "presionLabel";
            this.presionLabel.Size = new System.Drawing.Size(49, 22);
            this.presionLabel.Text = "Presión";
            // 
            // iniciarCapturaBto
            // 
            this.iniciarCapturaBto.Image = global::GrafoCastle.Properties.Resources.record1;
            this.iniciarCapturaBto.Location = new System.Drawing.Point(676, 80);
            this.iniciarCapturaBto.Name = "iniciarCapturaBto";
            this.iniciarCapturaBto.Size = new System.Drawing.Size(136, 40);
            this.iniciarCapturaBto.TabIndex = 18;
            this.iniciarCapturaBto.Text = "Iniciar Captura";
            this.iniciarCapturaBto.Click += new System.EventHandler(this.iniciarCapturaBto_Click_1);
            // 
            // relojLabel
            // 
            this.relojLabel.AutoSize = true;
            this.relojLabel.BackColor = System.Drawing.Color.Transparent;
            this.relojLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.relojLabel.Location = new System.Drawing.Point(718, 134);
            this.relojLabel.Name = "relojLabel";
            this.relojLabel.Size = new System.Drawing.Size(55, 24);
            this.relojLabel.TabIndex = 17;
            this.relojLabel.Text = "0 : 00";
            // 
            // verticalProgressBar1
            // 
            this.verticalProgressBar1.BorderStyle = VerticalProgressBar.BorderStyles.Classic;
            this.verticalProgressBar1.Color = System.Drawing.Color.MediumSpringGreen;
            this.verticalProgressBar1.Location = new System.Drawing.Point(729, 163);
            this.verticalProgressBar1.Maximum = 1024;
            this.verticalProgressBar1.Minimum = 0;
            this.verticalProgressBar1.Name = "verticalProgressBar1";
            this.verticalProgressBar1.Size = new System.Drawing.Size(35, 362);
            this.verticalProgressBar1.Step = 5;
            this.verticalProgressBar1.Style = VerticalProgressBar.Styles.Classic;
            this.verticalProgressBar1.TabIndex = 14;
            this.verticalProgressBar1.Value = 0;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.guardarMuestraBto,
            this.guardarMuestraLabel,
            this.descartarMuestraBto,
            this.descartarMuestraLabel,
            this.presionHorizontalProgressBar,
            this.presionLabel});
            this.toolStrip1.Location = new System.Drawing.Point(0, 52);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(819, 25);
            this.toolStrip1.TabIndex = 16;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // guardarMuestraBto
            // 
            this.guardarMuestraBto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.guardarMuestraBto.Enabled = false;
            this.guardarMuestraBto.Image = global::GrafoCastle.Properties.Resources.images;
            this.guardarMuestraBto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.guardarMuestraBto.Name = "guardarMuestraBto";
            this.guardarMuestraBto.Size = new System.Drawing.Size(23, 22);
            this.guardarMuestraBto.Text = "Guardar Muestra";
            this.guardarMuestraBto.Click += new System.EventHandler(this.guardarMuestraBto_Click);
            // 
            // timerReloj
            // 
            this.timerReloj.Interval = 1;
            // 
            // lienzoMuestra
            // 
            this.lienzoMuestra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lienzoMuestra.Location = new System.Drawing.Point(38, 107);
            this.lienzoMuestra.Name = "lienzoMuestra";
            this.lienzoMuestra.Size = new System.Drawing.Size(599, 393);
            this.lienzoMuestra.TabIndex = 21;
            this.lienzoMuestra.TabStop = false;
            // 
            // MuestraForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.ForeColor = System.Drawing.Color.Black;
            this.Appearance.Options.UseBackColor = true;
            this.Appearance.Options.UseForeColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 594);
            this.Controls.Add(this.lienzoMuestra);
            this.Controls.Add(this.presionVerticalBarLabel);
            this.Controls.Add(this.iniciarCapturaBto);
            this.Controls.Add(this.relojLabel);
            this.Controls.Add(this.verticalProgressBar1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MuestraForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "GrafoCastle | Tomar nueva Muestra";
            this.Load += new System.EventHandler(this.MuestraForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lienzoMuestra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void lenguajes()
        {
            this.descartarMuestraLabel.Text = Lenguaje.getFrase("descartarMuestra");
            this.presionVerticalBarLabel.Text = Lenguaje.getFrase("presion");
            this.descartarMuestraBto.Text = Lenguaje.getFrase("descartarMuestra");
            this.guardarMuestraLabel.Text = Lenguaje.getFrase("guardarMuestra");
            this.presionLabel.Text = Lenguaje.getFrase("presion");
            this.iniciarCapturaBto.Text = Lenguaje.getFrase("iniciarCaptura");
            this.guardarMuestraBto.Text = Lenguaje.getFrase("guardarMuestra");
            this.Text = Lenguaje.getFrase("nuevaMuestraTitulo");

        
        }

        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private System.Windows.Forms.ToolStripLabel descartarMuestraLabel;
        private System.Windows.Forms.Label presionVerticalBarLabel;
        private System.Windows.Forms.ToolStripButton descartarMuestraBto;
        private System.Windows.Forms.ToolStripProgressBar presionHorizontalProgressBar;
        private System.Windows.Forms.ToolStripLabel guardarMuestraLabel;
        private System.Windows.Forms.ToolStripLabel presionLabel;
        private DevExpress.XtraEditors.SimpleButton iniciarCapturaBto;
        private System.Windows.Forms.Label relojLabel;
        private VerticalProgressBar.VerticalProgressBar verticalProgressBar1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton guardarMuestraBto;
        private System.Windows.Forms.Timer timerReloj;
        public System.Windows.Forms.PictureBox lienzoMuestra;
    }
}