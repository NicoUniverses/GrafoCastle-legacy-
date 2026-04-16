using language;
namespace GrafoCastle.Windows_Forms
{
    partial class ListMuestraForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListMuestraForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.clientPanel = new DevExpress.XtraEditors.PanelControl();
            this.muestraDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ver = new System.Windows.Forms.DataGridViewButtonColumn();
            this.muestraBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.databaseGrafoCastleDataSet = new GrafoCastle.DatabaseGrafoCastleDataSet();
            this.muestraTableAdapter = new GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.MuestraTableAdapter();
            this.tableAdapterManager = new GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientPanel)).BeginInit();
            this.clientPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.muestraDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationIcon = global::GrafoCastle.Properties.Resources.pluma;
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Name = "ribbon";
            this.ribbon.Size = new System.Drawing.Size(719, 52);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Click += new System.EventHandler(this.ribbon_Click);
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 426);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(719, 23);
            // 
            // clientPanel
            // 
            this.clientPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.clientPanel.Controls.Add(this.muestraDataGridView);
            this.clientPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clientPanel.Location = new System.Drawing.Point(0, 52);
            this.clientPanel.Name = "clientPanel";
            this.clientPanel.Size = new System.Drawing.Size(719, 374);
            this.clientPanel.TabIndex = 2;
            // 
            // muestraDataGridView
            // 
            this.muestraDataGridView.AllowUserToAddRows = false;
            this.muestraDataGridView.AllowUserToOrderColumns = true;
            this.muestraDataGridView.AutoGenerateColumns = false;
            this.muestraDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.muestraDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.muestraDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.muestraDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.Ver});
            this.muestraDataGridView.DataSource = this.muestraBindingSource;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.muestraDataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.muestraDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.muestraDataGridView.Location = new System.Drawing.Point(0, 0);
            this.muestraDataGridView.Name = "muestraDataGridView";
            this.muestraDataGridView.ReadOnly = true;
            this.muestraDataGridView.Size = new System.Drawing.Size(719, 374);
            this.muestraDataGridView.TabIndex = 2;
            this.muestraDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.muestraDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "id";
            this.dataGridViewTextBoxColumn1.HeaderText = "id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "fecha";
            this.dataGridViewTextBoxColumn3.HeaderText = "Fecha";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "observaciones";
            this.dataGridViewTextBoxColumn4.HeaderText = "Observaciones";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "conclusiones";
            this.dataGridViewTextBoxColumn5.HeaderText = "Conclusiones";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "file";
            this.dataGridViewTextBoxColumn6.HeaderText = "archivo";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // Ver
            // 
            this.Ver.HeaderText = "Ver Muestra";
            this.Ver.Name = "Ver";
            this.Ver.ReadOnly = true;
            this.Ver.Text = "Ver Muestra";
            this.Ver.ToolTipText = "Ver Muestra";
            this.Ver.UseColumnTextForButtonValue = true;
            // 
            // muestraBindingSource
            // 
            this.muestraBindingSource.DataMember = "Muestra";
            this.muestraBindingSource.DataSource = this.databaseGrafoCastleDataSet;
            // 
            // databaseGrafoCastleDataSet
            // 
            this.databaseGrafoCastleDataSet.DataSetName = "DatabaseGrafoCastleDataSet";
            this.databaseGrafoCastleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // muestraTableAdapter
            // 
            this.muestraTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MuestraTableAdapter = this.muestraTableAdapter;
            this.tableAdapterManager.PersonaTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // ListMuestraForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(719, 449);
            this.Controls.Add(this.clientPanel);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ListMuestraForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "GrafoCastle | Listar Muestras";
            this.Load += new System.EventHandler(this.ListMuestraFormNew_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientPanel)).EndInit();
            this.clientPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.muestraDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private void lenguajes()
        {
            this.dataGridViewTextBoxColumn3.HeaderText = Lenguaje.getFrase("fecha");
            this.dataGridViewTextBoxColumn4.HeaderText = Lenguaje.getFrase("observaciones");
            this.dataGridViewTextBoxColumn5.HeaderText = Lenguaje.getFrase("conclusiones");
            this.dataGridViewTextBoxColumn6.HeaderText = Lenguaje.getFrase("file");
            this.Ver.HeaderText = Lenguaje.getFrase("verMuestra");
            this.Ver.Text = Lenguaje.getFrase("verMuestra");
            this.Ver.ToolTipText = Lenguaje.getFrase("verMuestra");
            this.Text = Lenguaje.getFrase("listarMuestrasTitulo");


        
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraEditors.PanelControl clientPanel;
        private DatabaseGrafoCastleDataSet databaseGrafoCastleDataSet;
        private System.Windows.Forms.BindingSource muestraBindingSource;
        private GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.MuestraTableAdapter muestraTableAdapter;
        private GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView muestraDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewButtonColumn Ver;
    }
}