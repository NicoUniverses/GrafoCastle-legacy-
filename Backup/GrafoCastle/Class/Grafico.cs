using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using GrafoCastle.Class;
using GrafoCastle.Windows_Forms;


namespace GrafoCastle
{
    class Grafico
    {
        private Pen penMuestra;

        // Constantes para dibujar en el lienzo
        public float muestraLienzoKX, muestraLienzoKY;

        public  ViewMuestraForm instanceViewMuestraForm;
        public  MuestraForm instanceMuestraForm;
               

        /// <summary>
        ///  Dibujamos la presion en un tramo. Este dibujo abarcará todo el ancho del lienzo de presion
        /// </summary>
        /// <param name="puntos"></param>
        public Bitmap dibujarPresionTramo(ArrayList puntos, Bitmap bitmap)
        {
            Graphics gr = Graphics.FromImage(bitmap);

            //dibujamos un rectángulo blanco
          //  Pen lapizRectangulo = new Pen(Color.White, 1000);
           // gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, bitmap.Width, bitmap.Height));



            Double constante = (Double)bitmap.Width / (Double)puntos.Count;
            Double xAnt = 0;
            Double yAnt = 0;

            Pen lapiz = new Pen(Color.Red, 1);
            float proporcion = 20F;

            foreach (Punto punto in puntos)
            {
                gr.DrawLine(lapiz, (float)(xAnt), (float)(154 - (yAnt / proporcion)), (float)(xAnt + constante), (float)(154 - (punto.pres / proporcion)));

                yAnt = punto.pres;
                xAnt = xAnt + constante;
           }

            return bitmap;
        }

        public Bitmap DibujarBitmapBlanco(Bitmap bitmap)
        {
            Graphics gr = Graphics.FromImage(bitmap);
            // Dibujamos el fondo blanco
            Pen lapizRectangulo = new Pen(Color.White, 1000);
            gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, bitmap.Width, bitmap.Height));

            return bitmap;


        }


        // Dibujar muestra
        public Bitmap DibujarMuestra(ArrayList puntos, Bitmap bitmap, Boolean guia)
        {

            Int32 xAnt = 0;
            Int32 yAnt = 0;

            Graphics gr = Graphics.FromImage(bitmap);
            
            // Dibujamos el fondo blanco
            // Pen lapizRectangulo = new Pen(Color.White, 1000);
            // gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, bitmap.Width, bitmap.Height));

           
            gr.SmoothingMode = SmoothingMode.HighQuality;

            this.calcularProporcionLienzoMuestra();

            bool c = false;



            xAnt = ((Punto)puntos[0]).x;
            yAnt = ((Punto)puntos[0]).y;

            //Punto puntoAnt = (Punto)puntos[0];
            // xAnt = puntoAnt.x;
            //   yAnt = puntoAnt.y;


            // Creamos el lapiz para la guia
            if (guia)
            {
                float[] dashValues = { 1, 4 };
                this.penMuestra = new Pen(Color.Black, 1);
                this.penMuestra.DashPattern = dashValues;
            }
            else
            {

            }



            foreach (Punto punto in puntos)
            {

                if (punto.pres > 0)
                {
                    Couleur couleur = new Couleur();


                    c = true;
                    if (c)
                    {
                        if (!guia)
                        {
                           // this.penMuestra = new Pen(couleur.SelectColor((Int32)punto.pres), 1);
                            this.penMuestra = new Pen(Color.Black, 1);
                        }


                        gr.DrawLine(this.penMuestra, (xAnt - Configuracion.tabletaX01) / this.muestraLienzoKX, (yAnt - Configuracion.tabletaX02) / this.muestraLienzoKY,
                                                     (punto.x - Configuracion.tabletaX01) / this.muestraLienzoKX, (punto.y - Configuracion.tabletaX02) / this.muestraLienzoKY);
                        
                        
                        xAnt = punto.x;
                        yAnt = punto.y;
                    }
                }
                else
                {
                    c = false;
                    xAnt = punto.x;
                    yAnt = punto.y;
                }
            }

            return bitmap;

        }
        // calcula la proporcion en X e Y para poder dibujar correctamente la muestra tomada
        public void  calcularProporcionLienzoMuestra()
        {
            Tableta tableta = new Tableta();
            this.muestraLienzoKX = tableta.largoPuntos  / (this.instanceViewMuestraForm.lienzoMuestra.Width -1);
            this.muestraLienzoKY = tableta.altoPuntos / (this.instanceViewMuestraForm.lienzoMuestra.Height -1);
        
        }

        public void calcularProporcionLienzoMuestraCaptura()
        {
            Tableta tableta = new Tableta();
            this.muestraLienzoKX = tableta.largoPuntos / (this.instanceMuestraForm.lienzoMuestra.Width - 1);
            this.muestraLienzoKY = tableta.altoPuntos / (this.instanceMuestraForm.lienzoMuestra.Height - 1);
               
        
        }


        //Dibuja un tramo. Recibe los tramos, el objeto donde se va a dibujar y el numero de tramo
        public void DibujarTramo(ArrayList tramo, Bitmap bitmap)
        {



        }

        public Bitmap DibujarPresion(ArrayList puntos, Bitmap bitmap, double velocidadPresion)
        {
            
            Graphics gr = Graphics.FromImage(bitmap);

            //dibujamos un rectángulo blanco
            Pen lapizRectangulo = new Pen(Color.White, 1000);
            gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, bitmap.Width, bitmap.Height));


            Pen lapiz = new Pen(Color.Red, 1);
            float maxWidth = bitmap.Width; // este es el maximo de puntos

            int veces; // este acorta el grafico para que quepa en la ventana
            float temp = puntos.Count / maxWidth;
            //veces = (int)Math.Round(temp,0);
            veces = (int)Math.Round(temp);


            float presAnt = 0;
            float proporcion = 8F;


            //  decimal constanteDibujo = (decimal)form.Width / puntos.Count;
            double constanteDibujo = (double)bitmap.Width / (double)puntos.Count;
            // double coordenadaX = constanteDibujo;
            //int constanteDibujo = 1;

            double coordenadaXAnt = 0;

            // esta variable la usamos para quitar el desplazamiento de la presion en el caso de dibujar tramos
            double coordenadaXInicioAbsoluto = (double)(((double)velocidadPresion * (double)((Punto)puntos[0]).time) * bitmap.Width);

            foreach (Punto punto in puntos)
            {
                double coordenadaX = (double)(((double)velocidadPresion * (double)punto.time) * bitmap.Width) - coordenadaXInicioAbsoluto;

                gr.DrawLine(lapiz, (float)coordenadaXAnt, (int)140 - (presAnt / proporcion), (float)coordenadaX, (int)140 - (punto.pres / proporcion));
                presAnt = (float)(punto.pres);

                // coordenadaX = coordenadaX + constanteDibujo;
                //i++;
                coordenadaXAnt = coordenadaX;


            }

            return bitmap;

        }
    }
}
