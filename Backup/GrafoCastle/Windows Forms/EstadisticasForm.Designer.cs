using language;
namespace GrafoCastle.Windows_Forms
{
    partial class EstadisticasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EstadisticasForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.tramosAereosBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosFisicosBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosAereosValueBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosFisicosValuesBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosFisicosVsAereosBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosAvance = new DevExpress.XtraEditors.SimpleButton();
            this.tramosVelocidad = new DevExpress.XtraEditors.SimpleButton();
            this.presionTramosBto = new DevExpress.XtraEditors.SimpleButton();
            this.tramosVelocidadValor = new DevExpress.XtraEditors.SimpleButton();
            this.tramosAvanceValor = new DevExpress.XtraEditors.SimpleButton();
            this.fisicoAereoGroup = new DevExpress.XtraEditors.GroupControl();
            this.velocidadGroup = new DevExpress.XtraEditors.GroupControl();
            this.presionGroup = new DevExpress.XtraEditors.GroupControl();
            this.avanceGroup = new DevExpress.XtraEditors.GroupControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fisicoAereoGroup)).BeginInit();
            this.fisicoAereoGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.velocidadGroup)).BeginInit();
            this.velocidadGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.presionGroup)).BeginInit();
            this.presionGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.avanceGroup)).BeginInit();
            this.avanceGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(826, 52);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 663);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(826, 23);
            // 
            // tramosAereosBto
            // 
            this.tramosAereosBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosAereosBto.Location = new System.Drawing.Point(317, 36);
            this.tramosAereosBto.LookAndFeel.SkinName = "iMaginary";
            this.tramosAereosBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosAereosBto.Name = "tramosAereosBto";
            this.tramosAereosBto.Size = new System.Drawing.Size(54, 32);
            this.tramosAereosBto.TabIndex = 5;
            this.tramosAereosBto.Text = "Graficar";
            this.tramosAereosBto.Click += new System.EventHandler(this.tramosAereosBto_Click);
            // 
            // tramosFisicosBto
            // 
            this.tramosFisicosBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosFisicosBto.Location = new System.Drawing.Point(85, 36);
            this.tramosFisicosBto.LookAndFeel.SkinName = "iMaginary";
            this.tramosFisicosBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosFisicosBto.Name = "tramosFisicosBto";
            this.tramosFisicosBto.Size = new System.Drawing.Size(53, 37);
            this.tramosFisicosBto.TabIndex = 8;
            this.tramosFisicosBto.Text = "Graficar";
            this.tramosFisicosBto.Click += new System.EventHandler(this.tramosFisicosBto_Click);
            // 
            // tramosAereosValueBto
            // 
            this.tramosAereosValueBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosAereosValueBto.Location = new System.Drawing.Point(318, 120);
            this.tramosAereosValueBto.LookAndFeel.SkinName = "iMaginary";
            this.tramosAereosValueBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosAereosValueBto.Name = "tramosAereosValueBto";
            this.tramosAereosValueBto.Size = new System.Drawing.Size(53, 36);
            this.tramosAereosValueBto.TabIndex = 9;
            this.tramosAereosValueBto.Text = "Graficar";
            this.tramosAereosValueBto.Click += new System.EventHandler(this.tramosAereosValueBto_Click);
            // 
            // tramosFisicosValuesBto
            // 
            this.tramosFisicosValuesBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosFisicosValuesBto.Location = new System.Drawing.Point(85, 120);
            this.tramosFisicosValuesBto.LookAndFeel.SkinName = "iMaginary";
            this.tramosFisicosValuesBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosFisicosValuesBto.Name = "tramosFisicosValuesBto";
            this.tramosFisicosValuesBto.Size = new System.Drawing.Size(53, 35);
            this.tramosFisicosValuesBto.TabIndex = 10;
            this.tramosFisicosValuesBto.Text = "Graficar";
            this.tramosFisicosValuesBto.Click += new System.EventHandler(this.tramosFisicosValuesBto_Click);
            // 
            // tramosFisicosVsAereosBto
            // 
            this.tramosFisicosVsAereosBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosFisicosVsAereosBto.Location = new System.Drawing.Point(459, 92);
            this.tramosFisicosVsAereosBto.LookAndFeel.SkinName = "iMaginary";
            this.tramosFisicosVsAereosBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosFisicosVsAereosBto.Name = "tramosFisicosVsAereosBto";
            this.tramosFisicosVsAereosBto.Size = new System.Drawing.Size(53, 32);
            this.tramosFisicosVsAereosBto.TabIndex = 13;
            this.tramosFisicosVsAereosBto.Text = "Graficar";
            this.tramosFisicosVsAereosBto.Click += new System.EventHandler(this.tramosFisicosVsAereosBto_Click);
            // 
            // tramosAvance
            // 
            this.tramosAvance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosAvance.Location = new System.Drawing.Point(45, 38);
            this.tramosAvance.LookAndFeel.SkinName = "iMaginary";
            this.tramosAvance.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosAvance.Name = "tramosAvance";
            this.tramosAvance.Size = new System.Drawing.Size(53, 32);
            this.tramosAvance.TabIndex = 23;
            this.tramosAvance.Text = "Graficar";
            this.tramosAvance.Click += new System.EventHandler(this.tramosVelocidad_Click);
            // 
            // tramosVelocidad
            // 
            this.tramosVelocidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosVelocidad.Location = new System.Drawing.Point(328, 56);
            this.tramosVelocidad.LookAndFeel.SkinName = "iMaginary";
            this.tramosVelocidad.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosVelocidad.Name = "tramosVelocidad";
            this.tramosVelocidad.Size = new System.Drawing.Size(53, 32);
            this.tramosVelocidad.TabIndex = 26;
            this.tramosVelocidad.Text = "Graficar";
            this.tramosVelocidad.Click += new System.EventHandler(this.tramosVelocidad_Click_1);
            // 
            // presionTramosBto
            // 
            this.presionTramosBto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.presionTramosBto.Location = new System.Drawing.Point(136, 41);
            this.presionTramosBto.LookAndFeel.SkinName = "iMaginary";
            this.presionTramosBto.LookAndFeel.UseDefaultLookAndFeel = false;
            this.presionTramosBto.Name = "presionTramosBto";
            this.presionTramosBto.Size = new System.Drawing.Size(53, 32);
            this.presionTramosBto.TabIndex = 29;
            this.presionTramosBto.Text = "Graficar";
            this.presionTramosBto.Click += new System.EventHandler(this.presionTramosBto_Click);
            // 
            // tramosVelocidadValor
            // 
            this.tramosVelocidadValor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosVelocidadValor.Location = new System.Drawing.Point(18, 38);
            this.tramosVelocidadValor.LookAndFeel.SkinName = "iMaginary";
            this.tramosVelocidadValor.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosVelocidadValor.Name = "tramosVelocidadValor";
            this.tramosVelocidadValor.Size = new System.Drawing.Size(53, 32);
            this.tramosVelocidadValor.TabIndex = 32;
            this.tramosVelocidadValor.Text = "Graficar";
            this.tramosVelocidadValor.Click += new System.EventHandler(this.tramosVelocidadValor_Click);
            // 
            // tramosAvanceValor
            // 
            this.tramosAvanceValor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tramosAvanceValor.Location = new System.Drawing.Point(370, 38);
            this.tramosAvanceValor.LookAndFeel.SkinName = "iMaginary";
            this.tramosAvanceValor.LookAndFeel.UseDefaultLookAndFeel = false;
            this.tramosAvanceValor.Name = "tramosAvanceValor";
            this.tramosAvanceValor.Size = new System.Drawing.Size(53, 32);
            this.tramosAvanceValor.TabIndex = 33;
            this.tramosAvanceValor.Text = "Graficar";
            this.tramosAvanceValor.Click += new System.EventHandler(this.tramosAvanceValor_Click);
            // 
            // fisicoAereoGroup
            // 
            this.fisicoAereoGroup.Controls.Add(this.tramosFisicosVsAereosBto);
            this.fisicoAereoGroup.Controls.Add(this.tramosAereosBto);
            this.fisicoAereoGroup.Controls.Add(this.tramosFisicosBto);
            this.fisicoAereoGroup.Controls.Add(this.tramosAereosValueBto);
            this.fisicoAereoGroup.Controls.Add(this.tramosFisicosValuesBto);
            this.fisicoAereoGroup.Location = new System.Drawing.Point(24, 58);
            this.fisicoAereoGroup.LookAndFeel.SkinName = "Lilian";
            this.fisicoAereoGroup.LookAndFeel.UseDefaultLookAndFeel = false;
            this.fisicoAereoGroup.Name = "fisicoAereoGroup";
            this.fisicoAereoGroup.Size = new System.Drawing.Size(774, 181);
            this.fisicoAereoGroup.TabIndex = 36;
            this.fisicoAereoGroup.Text = "Escritura Fisica / Aérea";
            // 
            // velocidadGroup
            // 
            this.velocidadGroup.Controls.Add(this.tramosVelocidad);
            this.velocidadGroup.Controls.Add(this.tramosVelocidadValor);
            this.velocidadGroup.Location = new System.Drawing.Point(24, 267);
            this.velocidadGroup.LookAndFeel.SkinName = "iMaginary";
            this.velocidadGroup.LookAndFeel.UseDefaultLookAndFeel = false;
            this.velocidadGroup.Name = "velocidadGroup";
            this.velocidadGroup.Size = new System.Drawing.Size(774, 133);
            this.velocidadGroup.TabIndex = 37;
            this.velocidadGroup.Text = "Velocidad";
            // 
            // presionGroup
            // 
            this.presionGroup.Controls.Add(this.presionTramosBto);
            this.presionGroup.Location = new System.Drawing.Point(33, 427);
            this.presionGroup.LookAndFeel.SkinName = "Lilian";
            this.presionGroup.LookAndFeel.UseDefaultLookAndFeel = false;
            this.presionGroup.Name = "presionGroup";
            this.presionGroup.Size = new System.Drawing.Size(773, 101);
            this.presionGroup.TabIndex = 39;
            this.presionGroup.Text = "presión";
            // 
            // avanceGroup
            // 
            this.avanceGroup.Controls.Add(this.tramosAvance);
            this.avanceGroup.Controls.Add(this.tramosAvanceValor);
            this.avanceGroup.Location = new System.Drawing.Point(33, 561);
            this.avanceGroup.LookAndFeel.SkinName = "iMaginary";
            this.avanceGroup.LookAndFeel.UseDefaultLookAndFeel = false;
            this.avanceGroup.Name = "avanceGroup";
            this.avanceGroup.Size = new System.Drawing.Size(773, 89);
            this.avanceGroup.TabIndex = 42;
            this.avanceGroup.Text = "Escritura Longitud";
            // 
            // EstadisticasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(826, 686);
            this.Controls.Add(this.avanceGroup);
            this.Controls.Add(this.presionGroup);
            this.Controls.Add(this.velocidadGroup);
            this.Controls.Add(this.fisicoAereoGroup);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EstadisticasForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "GrafoCastle | Estadísticas";
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fisicoAereoGroup)).EndInit();
            this.fisicoAereoGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.velocidadGroup)).EndInit();
            this.velocidadGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.presionGroup)).EndInit();
            this.presionGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.avanceGroup)).EndInit();
            this.avanceGroup.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private void lenguaje()
        {
            this.tramosAereosBto.Text = Lenguaje.getFrase("graficar");
            this.tramosFisicosBto.Text = Lenguaje.getFrase("graficar");
            this.tramosAereosValueBto.Text = Lenguaje.getFrase("graficar");
            this.tramosFisicosValuesBto.Text = Lenguaje.getFrase("graficar");
            this.tramosFisicosVsAereosBto.Text = Lenguaje.getFrase("graficar");
            this.tramosAvance.Text = Lenguaje.getFrase("graficar");
            this.tramosVelocidad.Text = Lenguaje.getFrase("graficar");
            this.presionTramosBto.Text = Lenguaje.getFrase("graficar");
            this.tramosVelocidadValor.Text = Lenguaje.getFrase("graficar");
            this.tramosAvanceValor.Text = Lenguaje.getFrase("graficar");
            this.fisicoAereoGroup.Text = Lenguaje.getFrase("escrituraFisicaAerea");
            this.velocidadGroup.Text = Lenguaje.getFrase("velocidad");
            this.presionGroup.Text = Lenguaje.getFrase("presion");
            this.avanceGroup.Text = Lenguaje.getFrase("escrituraLongitud");
            this.Text = Lenguaje.getFrase("estadisticasTitulo");
        
        
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraEditors.SimpleButton tramosAereosBto;
        private DevExpress.XtraEditors.SimpleButton tramosFisicosBto;
        private DevExpress.XtraEditors.SimpleButton tramosAereosValueBto;
        private DevExpress.XtraEditors.SimpleButton tramosFisicosValuesBto;
        private DevExpress.XtraEditors.SimpleButton tramosFisicosVsAereosBto;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraEditors.SimpleButton tramosAvance;
        private DevExpress.XtraEditors.SimpleButton tramosVelocidad;
        private DevExpress.XtraEditors.SimpleButton presionTramosBto;
        private DevExpress.XtraEditors.SimpleButton tramosVelocidadValor;
        private DevExpress.XtraEditors.SimpleButton tramosAvanceValor;
        private DevExpress.XtraEditors.GroupControl fisicoAereoGroup;
        private DevExpress.XtraEditors.GroupControl velocidadGroup;
        private DevExpress.XtraEditors.GroupControl presionGroup;
        private DevExpress.XtraEditors.GroupControl avanceGroup;
    }
}