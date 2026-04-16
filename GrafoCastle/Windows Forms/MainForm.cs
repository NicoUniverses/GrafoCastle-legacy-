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
    public partial class MainForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {

        private Boolean openByFile = false;
        private string pathFile;

        // se abre desdel .exe
        public MainForm()
        {
            InitializeComponent();
            lenguajes();
        }
        // se abre desde el archivo
        public MainForm(string path)
        {
            InitializeComponent();
            lenguajes();

            this.pathFile = path;
            this.openByFile = true;

        }

        private void acercaDeBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            AcercaDeForm.Instance.Focus();
            AcercaDeForm.Instance.Show();

          
        }

        private void acercaDe()
        { 
            AcercaDeForm acercaDeForm = new AcercaDeForm();
            //acercaDeForm.MdiParent = this;
            acercaDeForm.Show();
        
        }

        private void nuevaPersonaBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.nuevaPersona();
            
        }
        private void nuevaPersona()
        {
            PersonaForm personaForm = new PersonaForm();
            personaForm.Show();
        }

        private void verPersonasBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.listarPersonas();
        }

        private void listarPersonas()
        {
            ListPersonaForm listPersonaForm = new ListPersonaForm();
            listPersonaForm.Show();
        }

        private void listarMuestrasBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.listarMuestras();
        }

        private void listarMuestras()
        {
            
            ListMuestraForm listMuestraForm = new ListMuestraForm();
            listMuestraForm.Show();
        
        }

        private void abrirMuestraBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.abrirMuestra();
        }

        private void abrirMuestra()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "GrafoCastle Muestras (*.gst)|*.gst|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
                ViewMuestraForm viewMuestraForm = new ViewMuestraForm();
                viewMuestraForm.puntos = ArchivoMuestra.open(FileName,false);
                // viewMuestraForm.MdiParent = this;
                viewMuestraForm.Show();
            }

        }

        private void tomarMuestraBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.nuevaMuestra();
            
        }

        private void nuevaMuestra()
        {
            Form childForm = new MuestraForm(this.notifyIcon1);
            childForm.Show();

        }

        private void tomarMuestraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.nuevaMuestra();
        }

        private void abrirMuestraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.abrirMuestra();
        }

        private void listarMuestrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listarMuestras();
        }

        private void nuevaPersonaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.nuevaPersona();
        }

        private void listarPersonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listarPersonas();
        }

        private void ayudaBto_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.acercaDe();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {


         

            this.logoFlash.Movie = Application.StartupPath + @"\logo.swf";
           
            // si abrimos desde el archivo
            if (this.openByFile)
            {
                ViewMuestraForm viewMuestraForm = new ViewMuestraForm();
                viewMuestraForm.puntos = ArchivoMuestra.open(this.pathFile, false);

                viewMuestraForm.Focus();
                viewMuestraForm.Show();
               
            
            }

        }

        private void wizardBto_ItemClick(object sender, ItemClickEventArgs e)
        {
            Wizard wizard = new Wizard();
            wizard.Show();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.notifyIcon1.Dispose();
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {

        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
      
    }
}