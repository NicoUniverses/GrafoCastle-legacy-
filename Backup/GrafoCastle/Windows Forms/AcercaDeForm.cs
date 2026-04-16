using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class AcercaDeForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {



        private static AcercaDeForm instance = null;

        public static AcercaDeForm Instance
        {
            get {
                if (instance == null)
                {
                    instance = new AcercaDeForm();
                
                }
                return instance;
            }
          
        }
        

        public AcercaDeForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void AcercaDeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            instance = null;
        }

        private void cerrarBto_Click_1(object sender, EventArgs e)
        {
            instance = null;
            this.Close();

        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}