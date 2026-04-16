using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using GrafoCastle;

namespace intentotransportador
{
    public partial class Transportador : UserControl
    {

        //eventos
        
        public delegate void claseDelegadora(float valor);
        public claseDelegadora Visibledesdeafuera;
        public float largoRegla = 200 , deltaX0, deltaY0, deltaX1, deltaY1, alfa;
        public float inicioReglaX, inicioReglaY;
        public float anguloAlfa = 0;
        const float rad = 0.01745333333F;
       
    
        public Boolean isDragging = false;

        public ViewMuestraForm instanceViewMuestraForm;
      
        Graphics gr;
        Pen pen;

        private int panelTransportadorClickOffSetX, panelTransportadorClickOffSetY;

        public Transportador()
        {
            
            InitializeComponent();
            this.inicioReglaX = this.panelTransportador.Location.X;
            this.inicioReglaY = this.panelTransportador.Location.Y;

            this.calcularDeltaX0(this.anguloAlfa, this.largoRegla);
            this.calcularDeltaY0(this.anguloAlfa, this.largoRegla);
            
            this.pen = new Pen(Color.Black, 1);
            this.gr = this.CreateGraphics();
            this.dibujarRegla();

        }


        public bool aumentarAngulo()
        {
            this.InvalidateEx();
           
            this.anguloAlfa = this.anguloAlfa + 5;
            this.calcularDeltaX0(this.anguloAlfa, this.largoRegla);
            this.calcularDeltaY0(this.anguloAlfa, this.largoRegla);
            this.dibujarRegla();


            this.instanceViewMuestraForm.setAnguloAlfa(this.anguloAlfa);
            this.instanceViewMuestraForm.calcularDimension();

           
            //cambioAngulo(null,null);

            
            return true;
        
        }
        public bool  disminuirAngulo()
        {
            this.InvalidateEx();

            this.anguloAlfa = this.anguloAlfa - 5;
            this.calcularDeltaX0(this.anguloAlfa,this.largoRegla);
            this.calcularDeltaY0(this.anguloAlfa,this.largoRegla);
            this.dibujarRegla();

            //EN ESTA PARTE MUERE
         //   Visibledesdeafuera(this.anguloAlfa); //ya deberia estar hace breakpoints y proba Dale!!!!! quedate para verlo primero voy a sacar unos mocos que hice

            this.instanceViewMuestraForm.setAnguloAlfa(this.anguloAlfa);
            this.instanceViewMuestraForm.calcularDimension();

            return true;       
        
        }

        private void dibujarRegla()
        {
            this.labelGrados.Text = (string)(this.anguloAlfa + "º").ToString();
            gr.DrawLine(this.pen,this.inicioReglaX , this.inicioReglaY, this.deltaX0, this.deltaY0);  
        }
     
        private float calcularDeltaX0(float anguloAlfa, float largoRegla)
        {
            return this.deltaX0 =(float) (Math.Sin((anguloAlfa + 90) * rad) * largoRegla + this.inicioReglaX);
        
        }

        private float calcularDeltaY0(float anguloAlfa, float largoRegla)
        {
            return this.deltaY0 = (float)(Math.Cos((anguloAlfa + 90)* rad) * largoRegla + this.inicioReglaY);

        }

        private void Transportador_Paint(object sender, PaintEventArgs e)
        {
          
            this.dibujarRegla();

        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020;
                return cp;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // dont code anything here. Just leave blank
        }
        protected void InvalidateEx()
        {
            if (Parent == null)
                return;
            Rectangle rc = new Rectangle(this.Location, this.Size);
            Parent.Invalidate(rc, true);
        }

        private void Transportador_Load(object sender, EventArgs e)
        {

        }

        private void labelAumentar_Click(object sender, EventArgs e)
        {
            this.aumentarAngulo();
        }

        private void labelDisminuir_Click(object sender, EventArgs e)
        {
            this.disminuirAngulo();
        }

        private void panelTransportador_MouseDown(object sender, MouseEventArgs e)
        {            
            this.isDragging = true;
            this.panelTransportadorClickOffSetX = e.X;
            this.panelTransportadorClickOffSetY = e.Y;
           
        }

        private void panelTransportador_MouseUp(object sender, MouseEventArgs e)
        {
            this.isDragging = false;
        }

        private void panelTransportador_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDragging)
            {
                this.InvalidateEx();
                this.panelTransportador.Left = e.X + this.panelTransportador.Left - this.panelTransportadorClickOffSetX;
                this.panelTransportador.Top = e.Y + this.panelTransportador.Top - this.panelTransportadorClickOffSetY;

                this.inicioReglaX = this.panelTransportador.Location.X;
                this.inicioReglaY = this.panelTransportador.Location.Y;

                this.calcularDeltaX0(this.anguloAlfa, this.largoRegla);
                this.calcularDeltaY0(this.anguloAlfa, this.largoRegla);
                
            }

             
        }


    }
}
