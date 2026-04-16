using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace GrafoCastle.Class
{
    class Configuracion
    {
        //*****  CONFIGURAMOS LA TABLETA ****//
       
        //Datos digitales:
        // los dos puntos superiores a la izquierda
        public static int tabletaX01 = 600, tabletaX02 = 600;
        // los dos puntos inferiores a la derecha
        public static int tabletaX11 = 7791, tabletaX12 = 7791;

        //Datos Físicos en Milímetros:
        public static float tabletaLargo = 154;
        public static float tabletaAlto = 96;

        //Presion
        public static float nivelMaximoPresion = 1024;

        // ***** FIN CONFIGURACION TABLETA **** //

        //idioma
        public static string lenguaje = "ingles";

        // Resolucion monitor
        public static int monitorResolucionX = 1024;
        public static int monitorResolucionY = 768;
              

        //Medidas monitor en mm
        public static float monitorX = 330;  
        public static float monitorY = 210;

        public static string configFilePath = Application.StartupPath + "/config.ini";
       
         

    }
}
