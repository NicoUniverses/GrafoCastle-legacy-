using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using SerialBox;


 
namespace PenLapiz
{
    public partial class frmDialog : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private string _Pass;
        private int intentos = 0;


        Ini ini = new Ini(Application.StartupPath + "/config.ini");

        public frmDialog(string BaseString,
            string Password, int DaysToEnd, int Runed, string info)
        {
            InitializeComponent();
            _Pass = Password;
            this.nombre.Text = ini.IniReadValue("Registro", "nombre");
            this.organizacion.Text = ini.IniReadValue("Registro", "organizacion");
           
            sebBaseString.Text = BaseString;
           
            sebPassword.Select();
        }

        

        private void okBto_Click(object sender, EventArgs e)
        {
            if (_Pass == sebPassword.Text)
            {
                MessageBox.Show("Thank you for registering GrafoCastle. Restart, ", "Password Correct",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                //   Environment.Exit(0);
            }
            else
            {
                intentos = intentos + 1;
                MessageBox.Show("Password is incorrect", "Password Incorrect",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);

                if (intentos > 5)
                {
                    Environment.Exit(0);


                }
            }

        }

        private void hyperLinkEdit1_OpenLink(object sender, DevExpress.XtraEditors.Controls.OpenLinkEventArgs e)
        {

        }
    }
}