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
    public partial class PrompMuestraAsignarForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        

        public String filePath;
        public Int32 id;

        public PrompMuestraAsignarForm()
        {
            InitializeComponent();
            lenguajes();

                  
        }

       
        private void siAsignarBto_Click(object sender, EventArgs e)
        {
            ListPersonaForm listPersonaForm = new ListPersonaForm(this.id, this.filePath);
            listPersonaForm.Show();
            this.Close();

        }

        private void noAsignarBto_Click(object sender, EventArgs e)
        {
            ViewMuestraForm viewMuestraForm = new ViewMuestraForm();
            viewMuestraForm.puntos = ArchivoMuestra.open(this.filePath,false);
            //viewMuestraForm.MdiParent = this;
            viewMuestraForm.Show();
            this.Close();

        }
    }
}