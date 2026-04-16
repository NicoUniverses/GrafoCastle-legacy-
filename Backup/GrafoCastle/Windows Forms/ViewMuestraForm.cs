using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using GrafoCastle.Class;
using GrafoCastle.Windows_Forms;
using VerticalProgressBar;
 




namespace GrafoCastle
{
    public partial class ViewMuestraForm :  DevExpress.XtraBars.Ribbon.RibbonForm
    {

        private Punto puntoActual;
        public int indexPuntoActual = 1; // numero del punto actual
        public int indexPuntoAnterior = 0;
        private Boolean isPlay = false;
        private Punto puntoAnterior;
        private DateTime tiempoRelojInicio;
        private TimeSpan tiempoReloj;
        private double velocidad; // la velocidad de la barra de scrooll


        private Bitmap bitmapPresion;
        private Bitmap bitmapMuestra;
        // Me indica cuantos segundos transcurrieron del reloj para despues arrancar desde ese tiempo
        private double segundosTranscurridos;
        private DateTime tiempoRelojActual;
        public ArrayList puntos;
        private double velocidadPresion; // es la velocidad del grafico  exprasad en px/ms
        private int puntosPresion;

        private double cronometroTime;
        private Boolean f = false; // Bandera para saber si ya se 
        private ArrayList tramos;
        private ArrayList tramoActual;
        private Double duracion;

        private ArrayList puntosBackout; // lo usamos para salvar los puntos al sobrescribir punto en los tramos
        private double barraEstado = 0;
        private Boolean stopBandera = true;// guarda si esta en stop o no


        // Utilizarios
         
        private Boolean cursorZoomEstado = false;
        private Bitmap bitmapLienzoBackout; // guarda el bitmap para el momento de hacer el zoom
        private Boolean agrandarOrAchicar = true; // guarda en el zoom si se debe agrandar o achicar


        //movimiento Reglas
        private int ReglaHorizontal1ClickOffSetX, ReglaHorizontal1ClickOffSetY;
        private int ReglaHorizontal2ClickOffSetX, ReglaHorizontal2ClickOffSetY;
        private int ReglaVertical1ClickOffSetX, ReglaVertical1ClickOffSetY;
        private int ReglaVertical2ClickOffSetX, ReglaVertical2ClickOffSetY;
        
        private Boolean isDragging = false;

        

        //datos metricas
        public float distanciaReglasHorizontales,distanciaReglasVerticales,dimension;
        const float rad = 0.01745333333F;
        public float anguloAlfa;


        private Boolean estadoTranportador; // guardamos el estado de visibilidad del tranportador para el momento de hacer el zoom

        // lienzo muestra. Proporcion de dibujo para dibujar los puntos en tiempo real
        private Grafico grafico = new Grafico();

        private Boolean corrup = false; // para saber si el archivo de muestra esta corrupto
     



        public Int32 muestraId;

        public ViewMuestraForm()
        {
             
            InitializeComponent();
            lenguajes();            

            
            this.barPresion.Location = this.lienzoPresion.Location;
            this.barPresion.Height = this.lienzoPresion.Height;
            
            //this.transportador.Visibledesdeafuera = new intentotransportador.Transportador.claseDelegadora(ejecutarEsteMetodo);
           // this.transportador.cambioAngulo +=new EventHandler(transportador_cambioAngulo);
            this.transportador.instanceViewMuestraForm = this;
               


        }

        
        public void transportador_cambioAngulo(object sender, EventArgs e)
        {
            MessageBox.Show("cambio angulo");
                    
        }

        public ViewMuestraForm(Int32 muestraId)
        {
            InitializeComponent();
             
            this.muestraId = muestraId;
          //  this.transportador.Visibledesdeafuera = new intentotransportador.Transportador.claseDelegadora(ejecutarEsteMetodo);

            this.transportador.instanceViewMuestraForm = this;
                   
        
        }

        public void setAnguloAlfa(float angulo)
        {
           
            this.labelAnguloTransportadorNumero.Text = (angulo + "º").ToString();
        
        
        }
              

        private void ViewMuestraForm_Load(object sender, EventArgs e)
        {
            this.inicializar();
            if (!this.corrup)
            {
                // proporcion puntos dibujo
                this.grafico.calcularProporcionLienzoMuestra();


                // Se salvan los puntos de inicio ya que se sobrescriben mucho
                this.puntosBackout = this.puntos;

                Tramo tramo = new Tramo();
                this.tramos = tramo.Dividir(this.puntos);
                this.llenarTramoBox();


                if (this.muestraId == 0)
                {
                    this.verInfoLabel.Enabled = false;
                    this.verInfoBto.Enabled = false;

                }
        
            
            }

           
        }
        private void inicializar()
        {
            try
            {
                // Recuperarmos el ultimo punto
                Punto d = (Punto)this.puntos[this.puntos.Count - 1];

            }

            catch (Exception e)
            {
                MessageBox.Show("The file is corrupt");
                this.Close();
                this.corrup = true;
                return;
               
            }            

            
            this.duracion = Math.Round((double)((Punto)this.puntos[this.puntos.Count - 1]).time - (double)((Punto)this.puntos[0]).time, 2);

            this.reloj.Text = duracion.ToString();
            
            // Dibujamos el bitmap de la presion
            this.bitmapPresion = new Bitmap(this.lienzoPresion.Size.Width, this.lienzoPresion.Size.Height);
          
          
            grafico.instanceViewMuestraForm = this;
            
            this.velocidadPresion = (double)((double)this.lienzoPresion.Width / ((double)this.duracion) / this.lienzoPresion.Width);
            this.lienzoPresion.Image = grafico.DibujarPresion(this.puntos, this.bitmapPresion, this.velocidadPresion);
 
            this.dibujarGuiaIfIsChecked();


            // Establecemose el tamaño del lienzo
            Presentacion presentacion = new Presentacion();
            presentacion.lienzoMuestraY = this.lienzoMuestra.Height;
            presentacion.calcularLienzoMuestraLargo();
            this.lienzoMuestra.Width = presentacion.lienzoMuestraX;

            // creamos el bitmap del lienzoMuestra
            this.bitmapMuestra = new Bitmap(this.lienzoMuestra.Size.Width, this.lienzoMuestra.Size.Height);
            this.lienzoMuestra.Image = grafico.DibujarMuestra(this.puntos, this.bitmapMuestra, false);
            this.lienzoMuestra.SizeMode = PictureBoxSizeMode.StretchImage;
           
            // setiamos las propiedades el valor de arranque
            this.puntoAnterior = (Punto)this.puntos[0];
            this.puntoActual = (Punto)this.puntos[1];
            this.indexPuntoActual = 1;
            this.indexPuntoAnterior = 0;

            //Setiamos las ubicaciones y las maginitudes de las reglas y el transportador
            // tomando como referencia lienzoMuestra

            this.reglaVertical2.Height = this.lienzoMuestra.Height;
            this.reglaVertical2.Top = this.lienzoMuestra.Location.Y;
            this.reglaVertical1.Height = this.lienzoMuestra.Height;
            this.reglaVertical1.Top = this.lienzoMuestra.Location.Y;
            this.ReglaHorizontal2.Width = this.lienzoMuestra.Width;
            this.ReglaHorizontal2.Left = this.lienzoMuestra.Location.X;
            this.ReglaHorizontal1.Width = this.lienzoMuestra.Width;
            this.ReglaHorizontal1.Left = this.lienzoMuestra.Location.X;
            this.transportador.Size = this.lienzoMuestra.Size;
            this.transportador.Location = this.lienzoMuestra.Location;
            MessageBox.Show(this.lienzoMuestra.Size.ToString());
            
        }


        private void llenarTramoBox()
        {
            Int32 i = 1;
            Double duracionAnterior = 0;
            foreach (ArrayList tramo in this.tramos)
            {
                //  Double duracion = Math.Round((((Punto)(tramo[tramo.Count - 1])).time )- (double)duracionAnterior, 2);

                Double duracion = Math.Round((((Punto)(tramo[tramo.Count - 1])).time) - (double)((Punto)(tramo[0])).time, 2);
                this.tramosBox.Items.Add("Unidad " + i + " | " + duracion);
                i++;
                duracionAnterior = duracion;
             
            }
           
        }

        private void play()
        {
            if (this.stopBandera)
            {
                // el bitmap de la muestra en blanco
                Graphics gr = Graphics.FromImage(this.bitmapMuestra);
                gr.Clear(Color.Transparent);
               // Pen lapizRectangulo = new Pen(Color.White, 1000);
               // gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, this.bitmapMuestra.Width, this.bitmapMuestra.Height));

                
                this.lienzoMuestra.Image = this.bitmapMuestra;
            
            }
            this.stopBandera = false;

            this.isPlay = true;
            this.relojMuestra.Enabled = true;
            this.velocidad = VelocidadBar.GetVelocidad(velocidadBar);
            //  this.Refresh();

            this.tiempoRelojInicio = DateTime.Now;
            this.tiempoRelojActual = DateTime.Now;

            this.playBto.Text = "Pausa";

            if (this.indexPuntoActual == 1)
            {
                // el bitmap de la muestra en blanco
                Graphics gr = Graphics.FromImage(this.bitmapMuestra);
               // gr.Clear(Color.c);
            }
           

        }

        private void pause()
        {
            this.playBto.Text = "Play";
            this.isPlay = false;
            this.relojMuestra.Enabled = false;
            //ArrayList tramoAnterior = (ArrayList)this.tramos[this.tramosBox.SelectedIndex];
          
           
            this.segundosTranscurridos = (double)(((Punto)this.puntos[this.indexPuntoActual - 1]).time) - ((Punto)(this.puntos[0])).time;
            this.segundosTranscurridos = this.segundosTranscurridos * (1 / this.velocidad);
         
        }

        private void avanzarBarraPresion()
        {
            // Int32 puntosX = (Int32)Math.Truncate(((double)(this.puntoActual.time / 1000) * (double)this.velocidadPresion) * 1000000);
            this.barPresion.Location = new Point((int)this.barraEstado + this.lienzoPresion.Location.X, this.barPresion.Location.Y);
                  
        }

        private void retrocederBarraPresion()
        {

            Int32 puntosXInicioAbsoluto = (int)Math.Truncate(((double)(((Punto)this.puntos[0]).time / this.lienzoPresion.Width) * (double)(this.velocidadPresion)) * this.lienzoPresion.Width * this.lienzoPresion.Width);
            Int32 puntosX = (Int32)Math.Truncate(((double)(this.puntoActual.time / this.lienzoPresion.Width) * (double)this.velocidadPresion) * this.lienzoPresion.Width * this.lienzoPresion.Width);
            this.barPresion.Location = new Point(puntosX - puntosXInicioAbsoluto + this.lienzoPresion.Location.X, this.barPresion.Location.Y);
            this.barraEstado = puntosX - puntosXInicioAbsoluto;

        }
               

        private void relojMuestra_Tick(object sender, EventArgs e)
        {
           


            // Para salir al acabarse los puntos
            if (indexPuntoActual > (this.puntos.Count - 2))
            {
                this.relojMuestra.Enabled = false;
                this.stop();
            }
            else
            {
                this.tiempoRelojActual = DateTime.Now.AddSeconds(this.segundosTranscurridos);
                this.tiempoReloj = this.tiempoRelojActual - this.tiempoRelojInicio;
                
                this.cronometroTime = Math.Round(this.tiempoReloj.TotalSeconds * this.velocidad, 2);
                reloj.Text = this.cronometroTime.ToString();

                if (this.indexPuntoActual == 1)
                {
                    this.puntoActual = (Punto)this.puntos[this.indexPuntoActual];
                    this.puntoAnterior = (Punto)this.puntos[this.indexPuntoAnterior];
                }


                 //cambiamos el valor del label y del vertical progressbar de presion
                this.presionValorLabel.Text = this.puntoActual.pres.ToString();
                this.verticalProgressBarPresion.Value = (int)this.puntoActual.pres;


                // Para salir al acabarse los puntos
                if (indexPuntoActual >= this.puntos.Count)
                {
                    this.relojMuestra.Enabled = false;
                    this.stop();

                }
                Boolean f = this.dibujarPuntos(this.tiempoReloj.TotalSeconds, this.velocidad);
                if (!f)
                {
                    // Avanzando la barrade presion
                    this.puntosPresion = (int)Math.Truncate((((double)(this.tiempoReloj.TotalSeconds / this.lienzoPresion.Width) * (double)this.velocidadPresion)) * this.lienzoPresion.Width * this.lienzoPresion.Width * (double)this.velocidad);

                    while (this.puntosPresion > this.barraEstado)
                    {
                        this.avanzarBarraPresion();
                        this.barraEstado = this.barraEstado + 1;
                    }

                }
            }


        }

        private Boolean dibujarPuntos(double segundos, double velocidad)
        {
            // Como en un tiempo pueden haber muchos puntos, mostramos todos los puntos que estan dentro de
            // ese intervalo de tiempo
            while (((double)this.puntoActual.time - (double)((Punto)this.puntos[0]).time) < (segundos * velocidad))
            {
                f = this.DibujarPunto();
                if (f)
                {
                    break;
                }
            }

            return f;

        }

        private void BorrarPunto()
        {
            try 
            {
                this.indexPuntoActual = this.indexPuntoActual - 1;
                this.indexPuntoAnterior = this.indexPuntoAnterior - 1;

                this.puntoAnterior = (Punto)this.puntos[indexPuntoAnterior];
                this.puntoActual = (Punto)this.puntos[indexPuntoActual];

                // Dibujamos solo si la presion es mayor a 0
                //   if (this.puntoActual.pres != 0)
                // {
                Graphics gr = Graphics.FromImage(this.bitmapMuestra);
                Pen lapiz = new Pen(Color.White, 3);
                gr.DrawLine(lapiz, (this.puntoAnterior.x - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoAnterior.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY,
                                   (this.puntoActual.x - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoActual.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY);
                this.lienzoMuestra.Image = this.bitmapMuestra;

                // borrar los segundos transcurridos
                // this.segundosTranscurridos = this.segundosTranscurridos - (this.segundosTranscurridos - this.puntoActual.time);
               //  this.reloj.Text = Math.Round(((double)this.cronometroTime - (double)(this.cronometroTime - this.puntoActual.time)), 2).ToString();


                //    }

             }
            catch(Exception e)
            {
                this.stop();
            }

           

        }

        private Boolean DibujarPunto()
        {
            // Dibuja los puntos con presion mayor a 0
            if (this.puntoActual.pres != 0)
            {
                //   Graphics gr = this.lienzoMuestra.CreateGraphics();
                Pen lapiz = new Pen(Color.Black, 1);

                Graphics gr = Graphics.FromImage(this.bitmapMuestra);
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.DrawLine(lapiz, (this.puntoAnterior.x  - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoAnterior.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY,
                                    (this.puntoActual.x - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoActual.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY);
               
                this.lienzoMuestra.Image = this.bitmapMuestra;
            }
            // Dibuja la Trajectoria, en caso que el usuario tenga seleccionado el checkBox de trajectoria
            else
            {
                if (this.trajectoriaCheckBox.Checked)
                {
                    Pen lapiz = new Pen(Color.Blue, 1);
                    float[] dashValues = { 1, 4 };
                    lapiz.DashPattern = dashValues;
                    Graphics gr = Graphics.FromImage(this.bitmapMuestra);
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.DrawLine(lapiz, (this.puntoAnterior.x - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoAnterior.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY,
                                       (this.puntoActual.x - Configuracion.tabletaX01) / this.grafico.muestraLienzoKX, (this.puntoActual.y - Configuracion.tabletaX02) / this.grafico.muestraLienzoKY);
                
                    this.lienzoMuestra.Image = this.bitmapMuestra;

                }


            }

            indexPuntoAnterior++;
            indexPuntoActual++;

            // Para salir al acabarse los puntos
            if (indexPuntoActual > (this.puntos.Count - 1))
            {
                this.stop();
                this.relojMuestra.Enabled = false;
                return true;

            }

            this.puntoActual = (Punto)this.puntos[this.indexPuntoActual];
            this.puntoAnterior = (Punto)this.puntos[this.indexPuntoAnterior];

            // borrar los segundos transcurridos

            // this.reloj.Text = Math.Round(((double)this.cronometroTime + (double)(this.cronometroTime - this.puntoActual.time)), 2).ToString();


            return false;

        }

        private void stop()
        {
            this.stopBandera = true;

            this.indexPuntoActual = 1;
            this.indexPuntoAnterior = 0;
            this.pause();
            this.lienzoMuestra.Invalidate();
            this.segundosTranscurridos = 0;
            this.barPresion.Location = this.lienzoPresion.Location;

            this.reloj.Text = this.duracion.ToString();

            this.dibujarGuiaIfIsChecked();

            //reset barra presion
            this.barraEstado = 0;

            
            this.lienzoMuestra.Image = grafico.DibujarMuestra(this.puntos, this.bitmapMuestra, false);

        }
     
        // Avanza la barra de presion
        private void FFBarraPresion()
        {
            Int32 puntosXInicioAbsoluto = (int)Math.Truncate(((double)(((Punto)this.puntos[0]).time / this.lienzoPresion.Width) * (double)(this.velocidadPresion)) * this.lienzoPresion.Width * this.lienzoPresion.Width);
            Int32 puntosX = (Int32)Math.Truncate(((double)(this.puntoActual.time / this.lienzoPresion.Width) * (double)this.velocidadPresion) * this.lienzoPresion.Width * this.lienzoPresion.Width);
            this.barPresion.Location = new Point(puntosX - puntosXInicioAbsoluto + this.lienzoPresion.Location.X, this.barPresion.Location.Y);
            this.barraEstado = puntosX - puntosXInicioAbsoluto;

        }

        private void velocidadBar_ValueChanged(object sender, EventArgs e)
        {
            this.velocidad = VelocidadBar.GetVelocidad(this.velocidadBar);
        }

        private void dibujarGuiaIfIsChecked()
        {
            
            // Ponemos la guia como fondo
            if (this.guiaCheckBox.Checked)
            {

                Bitmap bitmapGuia = new Bitmap(this.lienzoMuestra.Size.Width, this.lienzoMuestra.Size.Height);
                this.lienzoMuestra.BackgroundImage = grafico.DibujarMuestra(this.puntosBackout, bitmapGuia, true);
                

            }
            else
            {
                // Borramos la guia poniendo un rectangulo blanco
                Bitmap bitmapGuia = new Bitmap(this.lienzoMuestra.Size.Width, this.lienzoMuestra.Size.Height);
                this.lienzoMuestra.BackgroundImage = grafico.DibujarBitmapBlanco(bitmapGuia);

            }
            
            
        
        
        }

       

       

      
       
      

        private void guiaCheckBox_CheckedChanged_1(object sender, EventArgs e)
        {
            this.dibujarGuiaIfIsChecked();
        }

        

     

      

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.createEstadisticasForm();
           

        }
        private void createEstadisticasForm()
        {

            EstadisticasForm estadisticasForm = new EstadisticasForm();
            estadisticasForm.puntos= this.puntosBackout;
            estadisticasForm.Show();
        
        }

        private void CV_Click(object sender, EventArgs e)
        {
            this.createInfoForm();

        }
        private void createInfoForm()
        {
            Form infoForm = new InformacionForm(this.muestraId);
            infoForm.Show();
        }

        private void verInfoBto_Click(object sender, EventArgs e)
        {
            this.createInfoForm();
        }

        private void activarZoom_Click(object sender, EventArgs e)
        {
            
        }

       

        private void lienzoMuestra_MouseClick_1(object sender, MouseEventArgs e)
        {


            if (this.cursorZoomEstado)
            {
              

                // si se puede agrandar
                if (this.agrandarOrAchicar || this.checkboxMiniZoomOrMuestra.Checked)
                {
                    this.zoom(e);

                }
                // si se va a achicar
                else
                {
                    this.quitarZoom();
                }
                this.updateDistanciaReglasVerticales();
                this.updateDistanciaReglasHorizontales();


            }
            

        }

        private void quitarZoom()
        {
            this.lienzoMuestra.Image = this.bitmapLienzoBackout;
            this.agrandarOrAchicar = true;
        
        }


        private void zoom(MouseEventArgs e)
        {


            this.bitmapLienzoBackout = (Bitmap)this.lienzoMuestra.Image;
            // Calculate the width and height of the portion of the image we want
            // to show in the picZoom picturebox. This value changes when the zoom
            // factor is changed.
            int zoomWidth = picZoom.Width / 2;
            int zoomHeight = picZoom.Height / 2;

            // Calculate the horizontal and vertical midpoints for the crosshair
            // cursor and correct centering of the new image
            int halfWidth = zoomWidth / 2;
            int halfHeight = zoomHeight / 2;

            // Create a new temporary bitmap to fit inside the picZoom picturebox
            Bitmap tempBitmap = new Bitmap(zoomWidth, zoomHeight, PixelFormat.Format24bppRgb);

            // Create a temporary Graphics object to work on the bitmap
            Graphics bmGraphics = Graphics.FromImage(tempBitmap);

            // Clear the bitmap with the selected backcolor
            bmGraphics.Clear(Color.White);

            // Set the interpolation mode
          //  bmGraphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            bmGraphics.SmoothingMode = SmoothingMode.HighQuality;
         

            // Draw the portion of the main image onto the bitmap
            // The target rectangle is already known now.
            // Here the mouse position of the cursor on the main image is used to
            // cut out a portion of the main image.
            bmGraphics.DrawImage(this.lienzoMuestra.Image,
                                 new Rectangle(0, 0, zoomWidth, zoomHeight),
                                 new Rectangle(e.X - halfWidth, e.Y - halfHeight, zoomWidth, zoomHeight),
                                 GraphicsUnit.Pixel);

            // Draw the bitmap on the picZoom picturebox


            // El Zoom puede dibujarse en la pantalla mini zoom o en el lienzo de la muestra
            // todo dependiendo si el checkboxMiniZoomOrMuestra se encuentre enable o disabled


            if (checkboxMiniZoomOrMuestra.Checked)
            {
                picZoom.Image = tempBitmap;
            }
            else 
            {
                
                this.lienzoMuestra.Image = tempBitmap;
            }         
           

           
            // Dispose of the Graphics object
            bmGraphics.Dispose();
            picZoom.SizeMode = PictureBoxSizeMode.StretchImage;
            // Refresh the picZoom picturebox to reflect the changes
            picZoom.Refresh();

            this.agrandarOrAchicar = false;

          

        }

      

      

        private void Regla2_MouseDown(object sender, MouseEventArgs e)
        {
            this.isDragging = true;
            this.ReglaHorizontal2ClickOffSetX = e.X;
            this.ReglaHorizontal2ClickOffSetY = e.Y;

        }

        private void Regla1_MouseDown(object sender, MouseEventArgs e)
        {
            this.isDragging = true;
            this.ReglaHorizontal1ClickOffSetX = e.X;
            this.ReglaHorizontal1ClickOffSetY = e.Y;
        }

        private void Regla1_MouseUp(object sender, MouseEventArgs e)
        {
            this.isDragging = false;
        }

        private void Regla2_MouseUp(object sender, MouseEventArgs e)
        {
            this.isDragging = false;
        }

        private void Regla2_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDragging)
            {
          
                this.ReglaHorizontal2.Top = Convert.ToInt32(e.Y + this.ReglaHorizontal2.Top - this.ReglaHorizontal2ClickOffSetY);
                this.updateDistanciaReglasHorizontales();
                this.calcularDimension();
            }
        }

       

        private void Regla1_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDragging)
            {
                //    button1.Left = e.X + this.button1.Left - this.clickOffsetX;
                this.ReglaHorizontal1.Top = Convert.ToInt32(e.Y + this.ReglaHorizontal1.Top - this.ReglaHorizontal1ClickOffSetY);
                this.updateDistanciaReglasHorizontales();
                this.calcularDimension();
                
            }
            
        }

        public void updateDistanciaReglasHorizontales()
        {
            if (this.agrandarOrAchicar)
            {
                // * 0.5008130081 * 0.02474226804
                this.labelDistanciaReglasHorizontalesNumero.Text = Math.Round((this.calcularDistanciaReglasHorizontales() * Presentacion.KPCMY  *0.1),4).ToString() + " cm";
            }
            else 
            {
                // * 0.5008130081 * 0.02474226804 *  2
                this.labelDistanciaReglasHorizontalesNumero.Text = Math.Round((this.calcularDistanciaReglasHorizontales() * Presentacion.KPCMY * 0.5 * 0.1) ,4).ToString() + " cm";
            
            }
        }

        private float calcularDistanciaReglasHorizontales()
        {
            return this.distanciaReglasHorizontales = this.ReglaHorizontal1.Location.Y - this.ReglaHorizontal2.Location.Y - this.ReglaHorizontal2.Size.Height;
            //this.reglaVertical1.Width
        //this.lienzoMuestra.Size.Width = 300;
        }
        private float calcularDistanciaReglasVerticales()
        {
            return this.distanciaReglasVerticales = this.reglaVertical2.Location.X - this.reglaVertical1.Location.X - this.reglaVertical1.Size.Width;
       
        
        }

        private void updateDistanciaReglasVerticales()
        {

            // Esto es porque si esta el zoom puesto la distancia se duplica 
            if (this.agrandarOrAchicar)
            {
                //* Presentacion.KPCMY * 0.1
                this.labelDistanciaReglasVerticalesNumero.Text = Math.Round((this.calcularDistanciaReglasVerticales() * Presentacion.KPCMX * 0.1), 4).ToString() + " cm";

            }
            else 
            {
                this.labelDistanciaReglasVerticalesNumero.Text = Math.Round((this.calcularDistanciaReglasVerticales() * Presentacion.KPCMX * 0.1 * 0.5),4).ToString() + " cm";
            }
         
        
        }

        public void calcularDimension()
        {
            this.dimension = (float)(this.distanciaReglasHorizontales / Math.Sin(this.transportador.anguloAlfa * rad));
            this.labelDimensionNumero.Text = this.dimension.ToString();

            
        }

        private void checkReglas_CheckedChanged(object sender, EventArgs e)
        {
             
            if (!this.checkReglas.Checked)
            {
                this.ReglaHorizontal1.Visible = false;
                this.ReglaHorizontal2.Visible = false;


            }
            else
            {
                this.ReglaHorizontal1.Visible = true;
                this.ReglaHorizontal2.Visible = true;
            
            }
        }

        private void checkTransportador_CheckedChanged(object sender, EventArgs e)
        {
           
            if (!this.checkTransportador.Checked)
            {
                this.transportador.Visible = false;
            }
            else 
            {
                this.transportador.Visible = true;
            }
        }

        private void playBto_Click_1(object sender, EventArgs e)
        {

            // Si no esta en play se desencadena el reloj
            if (this.isPlay)
            {
                this.pause();

            }
            else
            {
                this.play();
            }
            this.transportador.Refresh();

        }

        private void stopBto_Click(object sender, EventArgs e)
        {

            this.stop();
            this.transportador.Refresh();


        }

        private void siguienteBto_Click(object sender, EventArgs e)
        {
            this.pause();
            this.DibujarPunto();
            this.DibujarPunto();
            this.DibujarPunto();
            this.DibujarPunto();
            this.DibujarPunto();
            this.segundosTranscurridos = (this.puntoActual.time - ((Punto)this.puntos[0]).time) * (1 / this.velocidad);
            this.reloj.Text = (Math.Round(this.segundosTranscurridos, 2)).ToString();

            //cambiamos el valor del label y del vertical progressbar de presion
            this.presionValorLabel.Text = this.puntoActual.pres.ToString();
            this.verticalProgressBarPresion.Value = (int)this.puntoActual.pres;

            // Avanzamos la barra de presion
            this.FFBarraPresion();

        }

        private void anteriorBto_Click(object sender, EventArgs e)
        {
            this.pause();
            this.BorrarPunto();
            this.BorrarPunto();
            this.BorrarPunto();
            this.BorrarPunto();
            this.BorrarPunto();
            this.segundosTranscurridos = (this.puntoActual.time - ((Punto)this.puntos[0]).time) * (1 / this.velocidad);

            this.reloj.Text = (Math.Round(this.segundosTranscurridos, 2)).ToString();
            this.retrocederBarraPresion();

            //cambiamos el valor del label y del vertical progressbar de presion
            this.presionValorLabel.Text = this.puntoActual.pres.ToString();
            this.verticalProgressBarPresion.Value = (int)this.puntoActual.pres;

            this.dibujarGuiaIfIsChecked();

        }

        private void tramoCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.tramosBox.Enabled)
            {

                this.tramosBox.Enabled = false;
                this.puntos = this.puntosBackout;
                this.inicializar();
                this.stop();


            }
            else
            {
                this.tramosBox.Enabled = true;
                this.puntosBackout = this.puntos;
                this.inicializar();
                this.stop();

            }
        }

        private void tramosBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (this.tramoCheckBox.Checked)
            {

                this.stop();

                //Limpiamos el bitmap
                Graphics gr = Graphics.FromImage(this.bitmapMuestra);
                gr.Clear(Color.White);

                // buscamo el tramo
                this.tramoActual = (ArrayList)this.tramos[this.tramosBox.SelectedIndex];
                this.puntos = this.tramoActual;
                this.inicializar();


                // this.dibujarPuntos(((Punto)this.tramoActual[this.tramoActual.Count - 1]).time,1);
                // Hay que reafirmarlo porque al dibujar los puntos se van
                this.indexPuntoActual = 1;
                this.indexPuntoAnterior = 0;



                //  this.lienzoPresion.Image = grafico.dibujarPresionTramo(this.puntos,this.bitmapPresion);
                // this.lienzoPresion.Image = grafico.DibujarPresion(this.puntos, this.bitmapPresion,this.velocidadPresion);

                this.stop();
                // Dibujamos 
                // Bitmap bitmapMuestra = new Bitmap(this.lienzoMuestra.Size.Width, this.lienzoMuestra.Size.Height);
                // this.lienzoMuestra.Image = grafico.DibujarMuestra(this.puntos, bitmapMuestra, false);


            }
        }

        private void activarZoomBto_Click_1(object sender, EventArgs e)
        {
           
            if (this.cursorZoomEstado)
            {
                this.lienzoMuestra.Cursor = Cursors.Arrow;
                this.cursorZoomEstado = false;
                this.activarZoomBto.Text = "Activar Zoom";

              
                this.transportador.Visible = this.estadoTranportador;
               
            }
            else 
            {
                this.lienzoMuestra.Cursor = Cursors.SizeAll;
                this.cursorZoomEstado = true;
                this.activarZoomBto.Text = "Desactivar Zoom";

                this.estadoTranportador = this.transportador.Visible;
                this.transportador.Visible = false;
                            
            
            }
           
        }

        private void saveGrafMuestraBto_Click_1(object sender, EventArgs e)
        {

            /*Como no podemos salvar directamente el bitmap porque este tine fondo transparente, es necesario
             * hacer un pase de manos y crear un nuevo bitmap donde se le dibuja un rectangulo blanco */
            Bitmap bitmapTemp = new Bitmap(bitmapMuestra.Width,this.bitmapMuestra.Height);

            Graphics gr = Graphics.FromImage(bitmapTemp);
          //  Pen lapizRectangulo = new Pen(Color.White, 1000);
            //gr.DrawRectangle(lapizRectangulo, new Rectangle(0, 0, 1000, 1000));
            gr.Clear(Color.White);       
            gr.DrawImage(this.bitmapMuestra,new Point(0));
            

            saveFileDialog1.DefaultExt = "*.bmp";
            saveFileDialog1.Filter = "Mapa de Bits|*.bmp";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                 bitmapTemp.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
            }
        }

        private void saveGrafPresionBtn_Click(object sender, EventArgs e)
        {
            saveFileDialog1.DefaultExt = "*.bmp";
            saveFileDialog1.Filter = "Mapa de Bits|*.bmp";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bitmapPresion.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
            }

        }

        private void estadisticasLabel_Click(object sender, EventArgs e)
        {
            this.createEstadisticasForm();

        }

        private void verGraficoPresion_Click(object sender, EventArgs e)
        {
            EstadisticaLineForm estadisticaLineForm = new EstadisticaLineForm();
            estadisticaLineForm.puntos = this.puntos;
            if (!this.tramoCheckBox.Checked)
            {
                estadisticaLineForm.salto = 40;
            
            }
            
           
            estadisticaLineForm.Show();
        }

        private void verInfoLabel_Click(object sender, EventArgs e)
        {
            this.createInfoForm();

        }

        private void verInfoBto_Click_1(object sender, EventArgs e)
        {
            this.createInfoForm();
        }

        private void reglaVertical2_MouseUp(object sender, MouseEventArgs e)
        {
            this.isDragging = false;
        }

        private void reglaVertical2_MouseDown(object sender, MouseEventArgs e)
        {
            this.isDragging = true;
            this.ReglaVertical2ClickOffSetX = e.X;
            this.ReglaVertical2ClickOffSetY = e.Y;

        }

        private void reglaVertical2_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDragging)
            {

                this.reglaVertical2.Left = Convert.ToInt32(e.X + this.reglaVertical2.Left - this.ReglaVertical2ClickOffSetX);
                this.updateDistanciaReglasVerticales();
            //    this.calcularDimension();
            }

        }

        private void reglaVertical1_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDragging)
            {

                this.reglaVertical1.Left = Convert.ToInt32(e.X + this.reglaVertical1.Left - this.ReglaVertical1ClickOffSetX);
                this.updateDistanciaReglasVerticales();
                //this.updateDistancia();
                //this.calcularDimension();
            }

        }

        private void reglaVertical1_MouseUp(object sender, MouseEventArgs e)
        {
            this.isDragging = false;

        }

        private void reglaVertical1_MouseDown(object sender, MouseEventArgs e)
        {
            this.isDragging = true;
            this.ReglaVertical1ClickOffSetX = e.X;
            this.ReglaVertical1ClickOffSetY = e.Y;


        }

        private void checkReglasVerticales_CheckedChanged(object sender, EventArgs e)
        {
            if (this.reglaVertical1.Visible || this.reglaVertical2.Visible)
            {
                this.reglaVertical2.Visible = false;
                this.reglaVertical1.Visible = false;
            }
            else 
            {
                this.reglaVertical2.Visible = true;
                this.reglaVertical1.Visible = true;
                
            
            }
        }

        private void checkboxMiniZoomOrMuestra_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void labelDistanciaReglasHorizontales_Click(object sender, EventArgs e)
        {

        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }

      
    }
}
