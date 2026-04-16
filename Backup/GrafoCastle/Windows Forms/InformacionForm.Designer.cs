using language;
namespace GrafoCastle.Windows_Forms
{
    partial class InformacionForm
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
            System.Windows.Forms.Label fechaLabel;
            System.Windows.Forms.Label fileLabel;
            System.Windows.Forms.Label apellidoLabel;
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label conclusionesLabel;
            System.Windows.Forms.Label observacionesLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InformacionForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.databaseGrafoCastleDataSet = new GrafoCastle.DatabaseGrafoCastleDataSet();
            this.muestraBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.muestraTableAdapter = new GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.MuestraTableAdapter();
            this.tableAdapterManager = new GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager();
            this.personaTableAdapter1 = new GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.PersonaTableAdapter();
            this.fechaLabel1 = new System.Windows.Forms.Label();
            this.fileLabel1 = new System.Windows.Forms.Label();
            this.apellidoLabel1 = new System.Windows.Forms.Label();
            this.nombreLabel1 = new System.Windows.Forms.Label();
            this.conclusionesTextBox = new System.Windows.Forms.TextBox();
            this.observacionesTextBox = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.guardarInfoBto = new System.Windows.Forms.ToolStripButton();
            this.guardarInfoLabel = new System.Windows.Forms.ToolStripLabel();
            this.asociarPersonaBto = new System.Windows.Forms.ToolStripButton();
            this.asociarPersonaLabel = new System.Windows.Forms.ToolStripLabel();
            this.abrirCarpetaBto = new System.Windows.Forms.ToolStripButton();
            this.abrirCarpetLabel = new System.Windows.Forms.ToolStripLabel();
            fechaLabel = new System.Windows.Forms.Label();
            fileLabel = new System.Windows.Forms.Label();
            apellidoLabel = new System.Windows.Forms.Label();
            nombreLabel = new System.Windows.Forms.Label();
            conclusionesLabel = new System.Windows.Forms.Label();
            observacionesLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fechaLabel
            // 
            fechaLabel.AutoSize = true;
            fechaLabel.Location = new System.Drawing.Point(212, 241);
            fechaLabel.Name = "fechaLabel";
            fechaLabel.Size = new System.Drawing.Size(36, 13);
            fechaLabel.TabIndex = 41;
            fechaLabel.Text = "Fecha";
            // 
            // fileLabel
            // 
            fileLabel.AutoSize = true;
            fileLabel.Location = new System.Drawing.Point(212, 209);
            fileLabel.Name = "fileLabel";
            fileLabel.Size = new System.Drawing.Size(42, 13);
            fileLabel.TabIndex = 39;
            fileLabel.Text = "archivo";
            // 
            // apellidoLabel
            // 
            apellidoLabel.AutoSize = true;
            apellidoLabel.Location = new System.Drawing.Point(93, 177);
            apellidoLabel.Name = "apellidoLabel";
            apellidoLabel.Size = new System.Drawing.Size(44, 13);
            apellidoLabel.TabIndex = 37;
            apellidoLabel.Text = "Apellido";
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new System.Drawing.Point(94, 144);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(44, 13);
            nombreLabel.TabIndex = 36;
            nombreLabel.Text = "Nombre";
            // 
            // conclusionesLabel
            // 
            conclusionesLabel.AutoSize = true;
            conclusionesLabel.Location = new System.Drawing.Point(64, 370);
            conclusionesLabel.Name = "conclusionesLabel";
            conclusionesLabel.Size = new System.Drawing.Size(69, 13);
            conclusionesLabel.TabIndex = 33;
            conclusionesLabel.Text = "Conclusiones";
            // 
            // observacionesLabel
            // 
            observacionesLabel.AutoSize = true;
            observacionesLabel.Location = new System.Drawing.Point(64, 239);
            observacionesLabel.Name = "observacionesLabel";
            observacionesLabel.Size = new System.Drawing.Size(78, 13);
            observacionesLabel.TabIndex = 32;
            observacionesLabel.Text = "Observaciones";
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(564, 52);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 516);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(564, 23);
            // 
            // databaseGrafoCastleDataSet
            // 
            this.databaseGrafoCastleDataSet.DataSetName = "DatabaseGrafoCastleDataSet";
            this.databaseGrafoCastleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // muestraBindingSource
            // 
            this.muestraBindingSource.DataMember = "Muestra";
            this.muestraBindingSource.DataSource = this.databaseGrafoCastleDataSet;
            // 
            // muestraTableAdapter
            // 
            this.muestraTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MuestraTableAdapter = this.muestraTableAdapter;
            this.tableAdapterManager.PersonaTableAdapter = this.personaTableAdapter1;
            this.tableAdapterManager.UpdateOrder = GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // personaTableAdapter1
            // 
            this.personaTableAdapter1.ClearBeforeFill = true;
            // 
            // fechaLabel1
            // 
            this.fechaLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.muestraBindingSource, "fecha", true));
            this.fechaLabel1.Location = new System.Drawing.Point(255, 241);
            this.fechaLabel1.Name = "fechaLabel1";
            this.fechaLabel1.Size = new System.Drawing.Size(243, 23);
            this.fechaLabel1.TabIndex = 43;
            this.fechaLabel1.Text = "label2";
            // 
            // fileLabel1
            // 
            this.fileLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.muestraBindingSource, "file", true));
            this.fileLabel1.Location = new System.Drawing.Point(241, 209);
            this.fileLabel1.Name = "fileLabel1";
            this.fileLabel1.Size = new System.Drawing.Size(286, 45);
            this.fileLabel1.TabIndex = 42;
            this.fileLabel1.Text = "label2";
            // 
            // apellidoLabel1
            // 
            this.apellidoLabel1.Location = new System.Drawing.Point(145, 177);
            this.apellidoLabel1.Name = "apellidoLabel1";
            this.apellidoLabel1.Size = new System.Drawing.Size(100, 23);
            this.apellidoLabel1.TabIndex = 40;
            this.apellidoLabel1.Text = "---";
            // 
            // nombreLabel1
            // 
            this.nombreLabel1.Location = new System.Drawing.Point(145, 144);
            this.nombreLabel1.Name = "nombreLabel1";
            this.nombreLabel1.Size = new System.Drawing.Size(100, 23);
            this.nombreLabel1.TabIndex = 38;
            this.nombreLabel1.Text = "---";
            // 
            // conclusionesTextBox
            // 
            this.conclusionesTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.conclusionesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.muestraBindingSource, "conclusiones", true));
            this.conclusionesTextBox.Location = new System.Drawing.Point(62, 386);
            this.conclusionesTextBox.Multiline = true;
            this.conclusionesTextBox.Name = "conclusionesTextBox";
            this.conclusionesTextBox.Size = new System.Drawing.Size(434, 85);
            this.conclusionesTextBox.TabIndex = 35;
            // 
            // observacionesTextBox
            // 
            this.observacionesTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.observacionesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.muestraBindingSource, "observaciones", true));
            this.observacionesTextBox.Location = new System.Drawing.Point(67, 267);
            this.observacionesTextBox.Multiline = true;
            this.observacionesTextBox.Name = "observacionesTextBox";
            this.observacionesTextBox.Size = new System.Drawing.Size(429, 87);
            this.observacionesTextBox.TabIndex = 34;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GrafoCastle.Properties.Resources.wacom_bamboo;
            this.pictureBox1.Location = new System.Drawing.Point(388, 120);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(108, 81);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(66, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 18);
            this.label1.TabIndex = 30;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.guardarInfoBto,
            this.guardarInfoLabel,
            this.asociarPersonaBto,
            this.asociarPersonaLabel,
            this.abrirCarpetaBto,
            this.abrirCarpetLabel});
            this.toolStrip1.Location = new System.Drawing.Point(0, 52);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(564, 25);
            this.toolStrip1.TabIndex = 46;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // guardarInfoBto
            // 
            this.guardarInfoBto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.guardarInfoBto.Image = global::GrafoCastle.Properties.Resources.images;
            this.guardarInfoBto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.guardarInfoBto.Name = "guardarInfoBto";
            this.guardarInfoBto.Size = new System.Drawing.Size(23, 22);
            this.guardarInfoBto.Text = "toolStripButton3";
            this.guardarInfoBto.Click += new System.EventHandler(this.guardarInfoBto_Click);
            // 
            // guardarInfoLabel
            // 
            this.guardarInfoLabel.Name = "guardarInfoLabel";
            this.guardarInfoLabel.Size = new System.Drawing.Size(0, 22);
            this.guardarInfoLabel.Click += new System.EventHandler(this.guardarInfoLabel_Click);
            // 
            // asociarPersonaBto
            // 
            this.asociarPersonaBto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.asociarPersonaBto.Image = global::GrafoCastle.Properties.Resources.person_icon;
            this.asociarPersonaBto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.asociarPersonaBto.Name = "asociarPersonaBto";
            this.asociarPersonaBto.Size = new System.Drawing.Size(23, 22);
            this.asociarPersonaBto.Text = "toolStripButton2";
            this.asociarPersonaBto.Click += new System.EventHandler(this.asociarPersonaBto_Click);
            // 
            // asociarPersonaLabel
            // 
            this.asociarPersonaLabel.Name = "asociarPersonaLabel";
            this.asociarPersonaLabel.Size = new System.Drawing.Size(0, 22);
            this.asociarPersonaLabel.Click += new System.EventHandler(this.asociarPersonaLabel_Click);
            // 
            // abrirCarpetaBto
            // 
            this.abrirCarpetaBto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.abrirCarpetaBto.Image = global::GrafoCastle.Properties.Resources.folder;
            this.abrirCarpetaBto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.abrirCarpetaBto.Name = "abrirCarpetaBto";
            this.abrirCarpetaBto.Size = new System.Drawing.Size(23, 22);
            this.abrirCarpetaBto.Text = "toolStripButton1";
            this.abrirCarpetaBto.Click += new System.EventHandler(this.abrirCarpetaBto_Click);
            // 
            // abrirCarpetLabel
            // 
            this.abrirCarpetLabel.Name = "abrirCarpetLabel";
            this.abrirCarpetLabel.Size = new System.Drawing.Size(0, 22);
            this.abrirCarpetLabel.Click += new System.EventHandler(this.abrirCarpetLabel_Click);
            // 
            // InformacionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 539);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(fechaLabel);
            this.Controls.Add(this.fechaLabel1);
            this.Controls.Add(fileLabel);
            this.Controls.Add(this.fileLabel1);
            this.Controls.Add(apellidoLabel);
            this.Controls.Add(this.apellidoLabel1);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.nombreLabel1);
            this.Controls.Add(conclusionesLabel);
            this.Controls.Add(this.conclusionesTextBox);
            this.Controls.Add(observacionesLabel);
            this.Controls.Add(this.observacionesTextBox);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InformacionForm";
            this.Ribbon = this.ribbon;
            this.StatusBar = this.ribbonStatusBar;
            this.Load += new System.EventHandler(this.InformacionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void lenguajes()
        {
            this.fechaLabel1.Text = Lenguaje.getFrase("fecha");
            /*
            this.fileLabel.Text = Lenguaje.getFrase("file");
            
            this.apellidoLabel.Text = Lenguaje.getFrase("apellido");
            this.nombreLabel.Text = Lenguaje.getFrase("nombre");
            this.conclusionesLabel.Text = Lenguaje.getFrase("conclusiones");
            this.observacionesLabel.Text = Lenguaje.getFrase("observaciones");
          */
            
            this.label1.Text = Lenguaje.getFrase("datosPersonales");
            this.guardarInfoLabel.Text = Lenguaje.getFrase("guardarInfo");
            this.asociarPersonaLabel.Text = Lenguaje.getFrase("asociarPersona");
            this.abrirCarpetLabel.Text = Lenguaje.getFrase("abrirCarpeta");
            this.Text = Lenguaje.getFrase("informacionTitulo");

        
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DatabaseGrafoCastleDataSet databaseGrafoCastleDataSet;
        private System.Windows.Forms.BindingSource muestraBindingSource;
        private GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.MuestraTableAdapter muestraTableAdapter;
        private GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Label fechaLabel1;
        private System.Windows.Forms.Label fileLabel1;
        private System.Windows.Forms.Label apellidoLabel1;
        private System.Windows.Forms.Label nombreLabel1;
        private System.Windows.Forms.TextBox conclusionesTextBox;
        private System.Windows.Forms.TextBox observacionesTextBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton guardarInfoBto;
        private System.Windows.Forms.ToolStripLabel guardarInfoLabel;
        private System.Windows.Forms.ToolStripButton asociarPersonaBto;
        private System.Windows.Forms.ToolStripLabel asociarPersonaLabel;
        private System.Windows.Forms.ToolStripButton abrirCarpetaBto;
        private System.Windows.Forms.ToolStripLabel abrirCarpetLabel;
        private GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.PersonaTableAdapter personaTableAdapter1;
    }
}