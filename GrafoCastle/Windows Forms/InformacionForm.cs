using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using System.Diagnostics;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class InformacionForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {

        Int32 muestraId;
        Int32 personaId;
        DataRow dataRow;

        public InformacionForm(Int32 muestraId)
        {
            InitializeComponent();
            lenguajes();
            this.muestraId = muestraId;
        }

        private void muestraBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.muestraBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);

        }

        private void InformacionForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Muestra' table. You can move, or remove it, as needed.
            this.muestraTableAdapter.Fill(this.databaseGrafoCastleDataSet.Muestra);

            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Muestra' table. You can move, or remove it, as needed.
            this.muestraTableAdapter.FillByInformacionMuestra(this.databaseGrafoCastleDataSet.Muestra, this.muestraId);
            this.dataRow = this.databaseGrafoCastleDataSet.Muestra.Rows[0];
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Persona' table. You can move, or remove it, as needed.

            try
            {
                personaId = Convert.ToInt32(this.databaseGrafoCastleDataSet.Muestra.Rows[0]["persona_id"]);
                this.personaTableAdapter1.FillById(this.databaseGrafoCastleDataSet.Persona, personaId);

            }
            catch (Exception d)
            {

            }

        }
        private void save()
        {
            this.Validate();
            this.muestraBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);
        }
       

        private void guardarInfoLabel_Click(object sender, EventArgs e)
        {

            this.save();
            
        }

        private void abrirCarpetLabel_Click(object sender, EventArgs e)
        {
            this.abrirCarpeta();
        }

        private void asociarPersonaLabel_Click(object sender, EventArgs e)
        {
            this.asociarPersona();
        }

        private void asociarPersona()
        {
            ListPersonaForm listPersonaForm = new ListPersonaForm(this.muestraId, this.fileLabel1.Text);
            listPersonaForm.Show();
            this.Close();
        
        }

        private void asociarPersonaBto_Click(object sender, EventArgs e)
        {
            this.asociarPersona();
        }
        private void abrirCarpeta()
        {
            String path = this.dataRow["file"].ToString();
          
            path = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + path;
            Process.Start("explorer.exe", @"/select, "  + path);

        }

        private void abrirCarpetaBto_Click(object sender, EventArgs e)
        {
            this.abrirCarpeta();
        }

        private void guardarInfoBto_Click(object sender, EventArgs e)
        {
            this.save();
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }

    }
}