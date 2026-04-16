using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GrafoCastle.Class
{
    class Presentacion
    {

        public float KTableta;
        public int lienzoMuestraX;
        public int lienzoMuestraY;

        public float KMonitorResolucion;
       
        // Constantes punto por centimetro
        public static float KPCMX;
        public static float KPCMY;


        public void calcularLienzoMuestraLargo()
        {
            this.calcularKMonitorResolucion();
            this.calcularKTableta();
           
            this.lienzoMuestraX = (int)Math.Round(this.lienzoMuestraY * this.KTableta * this.KMonitorResolucion);

            this.calcularKPCMS();
        }

        public void calcularKPCMS()
        {
            KPCMX = Configuracion.tabletaLargo / this.lienzoMuestraX;
            KPCMY = Configuracion.tabletaAlto / this.lienzoMuestraY;
        
        }

        private void calcularKMonitorResolucion()
        {
            this.KMonitorResolucion = ( Configuracion.monitorY / Configuracion.monitorResolucionY) / (Configuracion.monitorX / Configuracion.monitorResolucionX);
 
        }
        private void calcularKTableta()
        {
            this.KTableta = Configuracion.tabletaLargo / Configuracion.tabletaAlto;
        
        }

        public static void openGrafocastleSite(int x, int y)
        {
            if (x < 40 && y < 40)
            {
                System.Diagnostics.Process.Start("http://grafocastle.com");
            }
           
        
        }
    }
}
