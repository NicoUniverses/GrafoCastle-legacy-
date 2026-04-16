using language;
namespace GrafoCastle.Windows_Forms
{
    partial class PrompEliminarPersonaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrompEliminarPersonaForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.mensajeLabel = new DevExpress.XtraEditors.LabelControl();
            this.siEliminarBto = new DevExpress.XtraEditors.SimpleButton();
            this.noEliminarBto = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = null;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(430, 30);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 159);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(430, 23);
            // 
            // mensajeLabel
            // 
            this.mensajeLabel.Location = new System.Drawing.Point(132, 62);
            this.mensajeLabel.Name = "mensajeLabel";
            this.mensajeLabel.Size = new System.Drawing.Size(0, 13);
            this.mensajeLabel.TabIndex = 5;
            // 
            // siEliminarBto
            // 
            this.siEliminarBto.Location = new System.Drawing.Point(235, 102);
            this.siEliminarBto.Name = "siEliminarBto";
            this.siEliminarBto.Size = new System.Drawing.Size(75, 23);
            this.siEliminarBto.TabIndex = 6;
            this.siEliminarBto.Text = "si";
            this.siEliminarBto.Click += new System.EventHandler(this.siEliminarBto_Click);
            // 
            // noEliminarBto
            // 
            this.noEliminarBto.Location = new System.Drawing.Point(132, 102);
            this.noEliminarBto.Name = "noEliminarBto";
            this.noEliminarBto.Size = new System.Drawing.Size(75, 23);
            this.noEliminarBto.TabIndex = 7;
            this.noEliminarBto.Text = "no";
            this.noEliminarBto.Click += new System.EventHandler(this.noEliminarBto_Click);
            // 
            // PrompEliminarPersonaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 182);
            this.Controls.Add(this.noEliminarBto);
            this.Controls.Add(this.siEliminarBto);
            this.Controls.Add(this.mensajeLabel);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PrompEliminarPersonaForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void lenguajes()
        {
            this.mensajeLabel.Text = Lenguaje.getFrase("estaSeguroEliminarPersona");
            this.siEliminarBto.Text = Lenguaje.getFrase("si");
            this.noEliminarBto.Text = Lenguaje.getFrase("no");
            this.Text = Lenguaje.getFrase("prompEliminarPersonaTitulo");

        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraEditors.LabelControl mensajeLabel;
        private DevExpress.XtraEditors.SimpleButton siEliminarBto;
        private DevExpress.XtraEditors.SimpleButton noEliminarBto;
    }
}