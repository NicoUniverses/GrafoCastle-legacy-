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
    public partial class Wizard : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        Ini ini = new Ini(Configuracion.configFilePath);
        Boolean firstRun;

        private int page = 0;

        public Wizard()
        {
            InitializeComponent();

            this.firstRun = (Boolean)Convert.ToBoolean(ini.IniReadValue("Configuracion", "firstRun"));
            // desactivamos la opcion para insertar texto si es que ya fue ejecutado el wizard
            if (!this.firstRun)
            {
                this.organizacionTbx.Enabled = false;
                this.nombreTbx.Enabled = false;
                  
            }
            this.lenguajeMenu.SelectedItem = ini.IniReadValue("Configuracion", "lenguaje");
            this.monitorAltoTbx.Text = ini.IniReadValue("Configuracion", "monitorX");
            this.monitorAnchoTbx.Text = ini.IniReadValue("Configuracion", "monitorY");
            this.nombreTbx.Text = ini.IniReadValue("Registro", "nombre");
            this.organizacionTbx.Text = ini.IniReadValue("Registro", "organizacion");
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void wizardControl1_NextClick(object sender, DevExpress.XtraWizard.WizardCommandButtonClickEventArgs e)
        {
          
            switch (this.page)
            {
                case 1:
                    this.saveLenguaje();
                    break;
                case 2:
                    this.saveNombreOrganizacion();
                    break;
                case 3:
                    this.saveMonitor();
                    break;
                case 4:
                    break;            
            
            }
            this.page = this.page + 1;
           

        }

        private void saveMonitor()
        {
            this.ini.IniWriteValue("Configuracion", "monitorX", this.monitorAnchoTbx.Text);
            this.ini.IniWriteValue("Configuracion", "monitorY", this.monitorAltoTbx.Text);
        }

        private void saveNombreOrganizacion()
        {
            this.ini.IniWriteValue("Registro", "nombre", this.nombreTbx.Text);
            this.ini.IniWriteValue("Registro", "organizacion", this.organizacionTbx.Text);
        
        }

        private void saveLenguaje()
        {
            this.ini.IniWriteValue("Configuracion", "lenguaje", this.lenguajeMenu.SelectedItem.ToString());
        
        
        }

        private void wizardControl1_CancelClick(object sender, CancelEventArgs e)
        {
            this.Close();
        }

        private void wizardControl1_PrevClick(object sender, DevExpress.XtraWizard.WizardCommandButtonClickEventArgs e)
        {
            this.page = this.page - 1;

        }
      

        private void wizardControl1_FinishClick(object sender, CancelEventArgs e)
        {
            this.ini.IniWriteValue("Configuracion", "firstRun", "false");
            this.Close();
            if (!this.firstRun)
            {
                MessageBox.Show("Restart GrafoCastle for change settings");
            }
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}