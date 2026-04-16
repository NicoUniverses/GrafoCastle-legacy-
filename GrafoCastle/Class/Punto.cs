using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace GrafoCastle
{
    [Serializable]
    class Punto
    {
        public Int32 x = 0;
        public Int32 y = 0;
        public Int64 pres;
        public double time;
        public static Punto puntoAnt = new Punto();
        
      

        public void dibujarPunto(Punto punto,Form objeto)
        {


            Random r = new Random();
            int num = r.Next(10);
            if (num == 9)
            {

                Graphics gr = objeto.CreateGraphics();
                Pen pen = new Pen(Color.Black, 1);
                gr.DrawLine(pen, 0, 0, punto.x / 20, punto.y / 20);

                puntoAnt.x = punto.x / 20;
                puntoAnt.y = punto.y / 20;

            
            }


        
        }
      
    }
}
