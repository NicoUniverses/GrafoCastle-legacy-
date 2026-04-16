namespace intentotransportador
{
    partial class Transportador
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTransportador = new DevExpress.XtraEditors.PanelControl();
            this.labelDisminuir = new System.Windows.Forms.Label();
            this.labelAumentar = new System.Windows.Forms.Label();
            this.labelGrados = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelTransportador)).BeginInit();
            this.panelTransportador.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTransportador
            // 
            this.panelTransportador.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat;
            this.panelTransportador.Controls.Add(this.labelDisminuir);
            this.panelTransportador.Controls.Add(this.labelAumentar);
            this.panelTransportador.Controls.Add(this.labelGrados);
            this.panelTransportador.Location = new System.Drawing.Point(268, 204);
            this.panelTransportador.LookAndFeel.SkinName = "Blue";
            this.panelTransportador.LookAndFeel.UseDefaultLookAndFeel = false;
            this.panelTransportador.Name = "panelTransportador";
            this.panelTransportador.Size = new System.Drawing.Size(159, 23);
            this.panelTransportador.TabIndex = 0;
            this.panelTransportador.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelTransportador_MouseMove);
            this.panelTransportador.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTransportador_MouseDown);
            this.panelTransportador.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelTransportador_MouseUp);
            // 
            // labelDisminuir
            // 
            this.labelDisminuir.AutoSize = true;
            this.labelDisminuir.Location = new System.Drawing.Point(24, 5);
            this.labelDisminuir.Name = "labelDisminuir";
            this.labelDisminuir.Size = new System.Drawing.Size(10, 13);
            this.labelDisminuir.TabIndex = 5;
            this.labelDisminuir.Text = "-";
            this.labelDisminuir.Click += new System.EventHandler(this.labelDisminuir_Click);
            // 
            // labelAumentar
            // 
            this.labelAumentar.AutoSize = true;
            this.labelAumentar.Location = new System.Drawing.Point(125, 5);
            this.labelAumentar.Name = "labelAumentar";
            this.labelAumentar.Size = new System.Drawing.Size(13, 13);
            this.labelAumentar.TabIndex = 4;
            this.labelAumentar.Text = "+";
            this.labelAumentar.Click += new System.EventHandler(this.labelAumentar_Click);
            // 
            // labelGrados
            // 
            this.labelGrados.Appearance.BackColor = System.Drawing.Color.White;
            this.labelGrados.Appearance.Options.UseBackColor = true;
            this.labelGrados.Location = new System.Drawing.Point(64, 5);
            this.labelGrados.Name = "labelGrados";
            this.labelGrados.Size = new System.Drawing.Size(54, 13);
            this.labelGrados.TabIndex = 1;
            this.labelGrados.Text = "Grados 90º";
            // 
            // Transportador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Controls.Add(this.panelTransportador);
            this.Name = "Transportador";
            this.Size = new System.Drawing.Size(690, 472);
            this.Load += new System.EventHandler(this.Transportador_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Transportador_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.panelTransportador)).EndInit();
            this.panelTransportador.ResumeLayout(false);
            this.panelTransportador.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelTransportador;
        private DevExpress.XtraEditors.LabelControl labelGrados;
        private System.Windows.Forms.Label labelAumentar;
        private System.Windows.Forms.Label labelDisminuir;


    }
}
