using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace GrafoCastle.Class
{
    class Start
    {
        Ini ini = new Ini(Configuracion.configFilePath);

        public Start()
        {
            //veficiamoas las carpetas donde se guardan las muestras
            this.veficarCarpetas();
            // Asociamos las extensiones .gst
            Extension.asociar();
            //setiamos el lenguaje
            this.setConfigurationLenguaje();
            // setiamos la resolucion del monitor
            this.setConfigurationScreenResolution();
            //setiamos la configuracion del monitor
            this.setConfigurationMonitor();
              
            
                    
        }
        private void setConfigurationMonitor()
        {
            string algo = ini.IniReadValue("Configuracion","monitorX");
            Configuracion.monitorX= Convert.ToInt16(ini.IniReadValue("Configuracion","monitorX"));
            Configuracion.monitorY = Convert.ToInt16(ini.IniReadValue("Configuracion", "monitorY"));
        
        }

        private void setConfigurationLenguaje()
        {
           
            Configuracion.lenguaje = ini.IniReadValue("Configuracion","lenguaje");
        
        }

        private void setConfigurationScreenResolution()
        {
            Configuracion.monitorResolucionY = SystemInformation.PrimaryMonitorSize.Height;
            Configuracion.monitorResolucionX = SystemInformation.PrimaryMonitorSize.Width;
        }
       

   
        /// <summary>
        /// Veficamos que existan las carpetas en MisDocumentes/GrafoCastle/Muestras Capturadas y Personas
        /// En el caso de que no existan las creamos
        /// </summary>
        private void veficarCarpetas()
        {
            DirectoryInfo muestrasCapturadas = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + @"/GrafoCastle/Muestras Capturadas");
            if (!muestrasCapturadas.Exists)
            {
                muestrasCapturadas.Create();
            }
            DirectoryInfo muestrasPersonas = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + @"/GrafoCastle/Muestras Personas");
            if (!muestrasPersonas.Exists)
            {
                muestrasPersonas.Create();
            
            }
        }


    }
}
