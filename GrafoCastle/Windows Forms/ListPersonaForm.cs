using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class ListPersonaForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {

        public Int32 muestraId;
        public String filePath;

        public ListPersonaForm()
        {
            InitializeComponent();
            lenguajes();
        }

        public ListPersonaForm(Int32 muestraId, String filePath)
        {
            InitializeComponent();
            lenguajes();
            this.muestraId = muestraId;
            this.filePath = filePath;

            // Agregamos la columna para asociar la muestra a la persona
            System.Windows.Forms.DataGridViewButtonColumn asociar = new System.Windows.Forms.DataGridViewButtonColumn();
            asociar.Text = "Asociar Muestra";
            asociar.ToolTipText = "Asociar Muestra";
            asociar.UseColumnTextForButtonValue = true;
            this.dataGridView1.Columns.Add(asociar);


        }
       

        private void ListPersonaFormNew_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Persona' table. You can move, or remove it, as needed.
            this.personaTableAdapter.Fill(this.databaseGrafoCastleDataSet.Persona);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Si viene de la columna 5, osea la columna de ver
            if (e.ColumnIndex == 3)
            {

                string id = this.dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
                Form personaForm = new PersonaForm(Convert.ToInt32(id));
                personaForm.Show();
            }

            //Para asociar a la muestra a la persona
            if (e.ColumnIndex == 7)
            {
                string personaId = this.dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
                MuestraTableAdapter muestraTableAdapter = new MuestraTableAdapter();
                muestraTableAdapter.UpdateAsociateMuestraPersona(Convert.ToInt32(personaId), this.muestraId);

                SuccessMuestraAsociateForm successMuestraAsociateForm = new SuccessMuestraAsociateForm();
                successMuestraAsociateForm.filePath = this.filePath;
                successMuestraAsociateForm.Show();
                this.Close();
            }

            // Para ver sus muestras
            if (e.ColumnIndex == 6)
            {
                Int32 personaId = Convert.ToInt32(this.dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString());

                ListMuestraForm listMuestraForm = new ListMuestraForm(personaId);
                listMuestraForm.Show();
                this.Close();


            }
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}