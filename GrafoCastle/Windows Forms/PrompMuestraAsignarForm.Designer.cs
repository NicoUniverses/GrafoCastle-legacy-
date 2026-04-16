using language;
namespace GrafoCastle.Windows_Forms
{
    partial class PrompMuestraAsignarForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrompMuestraAsignarForm));
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.noAsignarBto = new DevExpress.XtraEditors.SimpleButton();
            this.siAsignarBto = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 166);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(345, 23);
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = null;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(345, 30);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GrafoCastle.Properties.Resources.images;
            this.pictureBox1.Location = new System.Drawing.Point(26, 36);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(41, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(88, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "La Muestra se ha guardo con exito";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 5;
            // 
            // noAsignarBto
            // 
            this.noAsignarBto.Location = new System.Drawing.Point(69, 120);
            this.noAsignarBto.Name = "noAsignarBto";
            this.noAsignarBto.Size = new System.Drawing.Size(75, 23);
            this.noAsignarBto.TabIndex = 10;
            this.noAsignarBto.Text = "no";
            this.noAsignarBto.Click += new System.EventHandler(this.noAsignarBto_Click);
            // 
            // siAsignarBto
            // 
            this.siAsignarBto.Location = new System.Drawing.Point(205, 120);
            this.siAsignarBto.Name = "siAsignarBto";
            this.siAsignarBto.Size = new System.Drawing.Size(75, 23);
            this.siAsignarBto.TabIndex = 11;
            this.siAsignarBto.Text = "si";
            this.siAsignarBto.Click += new System.EventHandler(this.siAsignarBto_Click);
            // 
            // PrompMuestraAsignarForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(345, 189);
            this.Controls.Add(this.siAsignarBto);
            this.Controls.Add(this.noAsignarBto);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PrompMuestraAsignarForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "GrafoCastle | Guardar Muestra";
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void lenguajes()
        {
            this.label2.Text = Lenguaje.getFrase("laMuestraSeHaGuardado");
            this.label1.Text = Lenguaje.getFrase("asignarMuestraPersona");
            this.noAsignarBto.Text = Lenguaje.getFrase("no");
            this.siAsignarBto.Text = Lenguaje.getFrase("si");
            this.Text = Lenguaje.getFrase("prompGuardarMuestraTitulo");

       }

        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton noAsignarBto;
        private DevExpress.XtraEditors.SimpleButton siAsignarBto;
    }
}