using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using PenLapiz;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class ListMuestraForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ListMuestraForm()
        {
            InitializeComponent();
            lenguajes();
        }

         public ListMuestraForm(Int32 personaId)
        {
            Validar validar = new Validar(false);
            InitializeComponent();
            lenguajes();
            this.muestraTableAdapter.FillByPersonaId(this.databaseGrafoCastleDataSet.Muestra,personaId);
        
        }

        private void muestraBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.muestraBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);

        }

        private void ListMuestraFormNew_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Muestra' table. You can move, or remove it, as needed.
            this.muestraTableAdapter.Fill(this.databaseGrafoCastleDataSet.Muestra);

        }

        private void muestraDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                String fileName = this.muestraDataGridView.Rows[e.RowIndex].Cells[4].FormattedValue.ToString();
                Int32 muestraId = Convert.ToInt32(this.muestraDataGridView.Rows[e.RowIndex].Cells[0].FormattedValue.ToString());
                ViewMuestraForm viewMuestraForm = new ViewMuestraForm(muestraId);
                viewMuestraForm.puntos = ArchivoMuestra.open(fileName,true);
                viewMuestraForm.Show();

            }
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}