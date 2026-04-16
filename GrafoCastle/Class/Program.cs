using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using GrafoCastle.Windows_Forms;
using PenLapiz;
using GrafoCastle.Class;

namespace GrafoCastle {

    

    static class Program {


        public static Ini ini = new Ini(Configuracion.configFilePath);

        /// <summary>
        /// Grafocastle
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Boolean firstRun = (Boolean)Convert.ToBoolean(ini.IniReadValue("Configuracion", "firstRun"));
            if (firstRun)
            {
                //Ponemos en marcha el Wizard
                Application.Run(new Wizard());
            }
            


            Start start = new Start();
           




            Validar validar = new Validar(true);
            if (validar.valido)
            {
                if (args.Length == 1)
                {
                   Application.Run(new MainForm(args[0].ToString()));
                
                }
                if (args.Length == 0)
                {
                    Application.Run(new MainForm());
                
                }

               
            
            }
            
        }
    }
}
