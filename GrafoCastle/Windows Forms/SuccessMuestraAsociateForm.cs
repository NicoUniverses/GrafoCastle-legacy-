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
    public partial class SuccessMuestraAsociateForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public String filePath;

        public SuccessMuestraAsociateForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void verMuestraBto_Click(object sender, EventArgs e)
        {
            ViewMuestraForm viewMuestraForm = new ViewMuestraForm();
            viewMuestraForm.puntos = ArchivoMuestra.open(this.filePath,false);
            viewMuestraForm.Show();
            this.Close();

        }
    }
}