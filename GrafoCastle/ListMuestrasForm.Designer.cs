namespace Database
{
    partial class ListMuestrasForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Ver = new System.Windows.Forms.DataGridViewButtonColumn();
            this.databaseGrafoCastleDataSet2 = new GrafoCastle.DatabaseGrafoCastleDataSet2();
            this.databaseGrafoCastleDataSet2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.muestraBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.muestraTableAdapter1 = new GrafoCastle.DatabaseGrafoCastleDataSet2TableAdapters.MuestraTableAdapter();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ver,
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dataGridView1.DataSource = this.muestraBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(862, 363);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Ver
            // 
            this.Ver.DataPropertyName = "Ver Muestra";
            this.Ver.HeaderText = "Ver Muestra";
            this.Ver.Name = "Ver";
            this.Ver.ReadOnly = true;
            this.Ver.Text = "Ver Muestra";
            this.Ver.ToolTipText = "Ver Muestra";
            this.Ver.UseColumnTextForButtonValue = true;
            // 
            // databaseGrafoCastleDataSet2
            // 
            this.databaseGrafoCastleDataSet2.DataSetName = "DatabaseGrafoCastleDataSet2";
            this.databaseGrafoCastleDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // databaseGrafoCastleDataSet2BindingSource
            // 
            this.databaseGrafoCastleDataSet2BindingSource.DataSource = this.databaseGrafoCastleDataSet2;
            this.databaseGrafoCastleDataSet2BindingSource.Position = 0;
            // 
            // muestraBindingSource
            // 
            this.muestraBindingSource.DataMember = "Muestra";
            this.muestraBindingSource.DataSource = this.databaseGrafoCastleDataSet2BindingSource;
            // 
            // muestraTableAdapter1
            // 
            this.muestraTableAdapter1.ClearBeforeFill = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "id";
            this.dataGridViewTextBoxColumn1.HeaderText = "id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "persona_id";
            this.dataGridViewTextBoxColumn2.HeaderText = "persona_id";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "fecha";
            this.dataGridViewTextBoxColumn3.HeaderText = "fecha";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "observaciones";
            this.dataGridViewTextBoxColumn4.HeaderText = "observaciones";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "conclusiones";
            this.dataGridViewTextBoxColumn5.HeaderText = "conclusiones";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "file";
            this.dataGridViewTextBoxColumn6.HeaderText = "file";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // ListMuestrasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 363);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ListMuestrasForm";
            this.Text = "Muestras";
            this.Load += new System.EventHandler(this.ListMuestrasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseGrafoCastleDataSet2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.muestraBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DatabaseGrafoCastleDataSet databaseGrafoCastleDataSet;
        private Database.DatabaseGrafoCastleDataSetTableAdapters.MuestraTableAdapter muestraTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personaidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn observacionesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn conclusionesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fileDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn Ver;
        private System.Windows.Forms.BindingSource databaseGrafoCastleDataSet2BindingSource;
        private GrafoCastle.DatabaseGrafoCastleDataSet2 databaseGrafoCastleDataSet2;
        private System.Windows.Forms.BindingSource muestraBindingSource;
        private GrafoCastle.DatabaseGrafoCastleDataSet2TableAdapters.MuestraTableAdapter muestraTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;






    }
}