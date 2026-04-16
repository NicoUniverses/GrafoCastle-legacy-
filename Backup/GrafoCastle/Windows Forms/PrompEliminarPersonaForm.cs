using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;

namespace GrafoCastle.Windows_Forms
{
    public partial class PrompEliminarPersonaForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public PersonaForm personaFormInstance;

        public PrompEliminarPersonaForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void noEliminarBto_Click(object sender, EventArgs e)
        {
            this.Close();
          
        }

        private void siEliminarBto_Click(object sender, EventArgs e)
        {
            this.personaFormInstance.save();
            this.personaFormInstance.Close();
            this.Close();
            MessageBox.Show("Persona eliminada con exito. Las muestras no son eliminadas");
            
        }
    }
}