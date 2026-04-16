using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using System.IO;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class PersonaForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public PersonaForm()
        {
            InitializeComponent();
            lenguajes();
            this.personaBindingSource.AddNew();
                     
           
        }

        public PersonaForm(int id)
        {
            InitializeComponent();
            lenguajes();
            this.personaTableAdapter.FillById(this.databaseGrafoCastleDataSet.Persona, id);
            this.nombreTextEdit.Enabled = false;
            this.apellidoTextEdit.Enabled = false;
            this.bindingNavigatorAddNewItem.Enabled = false;
                    
        }


        public void save()
        {
            this.Validate();
            this.personaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);
            Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "/GrafoCastle/Muestras Personas/" + this.nombreTextEdit.Text + " " + this.apellidoTextEdit.Text);

        }



        private void personaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);

        }

        private void personaBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.personaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.databaseGrafoCastleDataSet);

        }

        private void PersonaFormNew_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet.Persona' table. You can move, or remove it, as needed.
           // this.personaTableAdapter.Fill(this.databaseGrafoCastleDataSet.Persona);

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            this.save();
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            PrompEliminarPersonaForm promEliminarPersonaForm = new PrompEliminarPersonaForm();
            promEliminarPersonaForm.personaFormInstance = this;
            promEliminarPersonaForm.Show();


        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}