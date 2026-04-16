using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
 

namespace PenLapiz
{
    public class Validar
    {
        public Boolean valido = false;

        public Validar(Boolean inicio)
        {
            
            TrialMaker t = new TrialMaker("TMTest1", Application.StartupPath + "\\grafico.reg",
               Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\TMSetp.dbf",
               "Phone: +98 21 88281536\nMobile: +98 912 2881860",
               5, 10, "745");

            byte[] MyOwnKey = { 97, 250, 1, 5, 84, 21, 7, 63,
            4, 54, 87, 56, 123, 10, 3, 62,
            7, 9, 20, 36, 37, 21, 101, 57};
           
            t.TripleDESKey = MyOwnKey;

             
            TrialMaker.RunTypes RT = t.ShowDialog(inicio);

            if (RT != TrialMaker.RunTypes.Full)
            {
                this.valido = false;
                Environment.Exit(0);

            }
            else 
            {
                this.valido = true;
            
            }
           
           
            
        
        }

    }
}
