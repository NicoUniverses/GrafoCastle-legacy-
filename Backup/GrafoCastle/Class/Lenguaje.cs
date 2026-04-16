using System;
using System.Collections.Generic;
using System.Text;
using GrafoCastle.Class;
using System.Windows.Forms;

namespace language
{
    class Lenguaje
    {

        
         
        public static string getFrase(String frase)
        {

            Ini ini = new Ini(Application.StartupPath + "/Idiomas/" + Configuracion.lenguaje + ".ini");
            return ini.IniReadValue("Global", frase);
        }

    }
}
