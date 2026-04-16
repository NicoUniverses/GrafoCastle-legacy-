using System;
using System.Collections.Generic;
using System.Text;

namespace GrafoCastle.Class
{
    class Tableta
    {
        // estos son los putnos de las estremidadas de la tableta. Los primeros dos son arriba a la izquierda
        // los otros dos son abajo a la derecha
        public  int tabletaX01 = Configuracion.tabletaX01, tabletaX02 = Configuracion.tabletaX02;
        public  int tabletaX11 = Configuracion.tabletaX11, tabletaX12 = Configuracion.tabletaX12;

        //largo y alto
        public float altoPuntos = Configuracion.tabletaAlto, largoPuntos = Configuracion.tabletaLargo;

        // Constante en X y constante en Y
        public float tabletaKX, tabletaKY;

        // constante alto-largo
        public float altoLargoK;

        public Tableta()
        {
            this.altoPuntos = tabletaX11 - tabletaX01;
            this.largoPuntos = tabletaX12 - tabletaX02;

            this.calcularConstantes();
            
        }

        public void calcularConstantes()
        {
            this.tabletaKX = this.largoPuntos / (this.tabletaX11 - this.tabletaX01 );
            this.tabletaKY = this.altoPuntos / (this.tabletaX12 - this.tabletaX02);
            this.altoLargoK = this.largoPuntos / this.altoPuntos;
        }
    }
}
