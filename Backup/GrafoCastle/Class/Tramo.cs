using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;


namespace GrafoCastle
{
    class Tramo
    {
        public ArrayList tramos; // contiene una coleccion de tramos
        public ArrayList tramo; // contiene una coleccion de puntos

        public double tiempoAereo;
        public double tiempoFisico;

        // se utiliza para realizar estadisticas. EL avance es cuanto recorrido avanzo la escritura, es decir,
        // el espacio
        public double avance;
        public double velocidad;
        public double duracion;
        public double presionMaxima;
        public double presionPromedio;
               
        // Retorna los tramos 
        public ArrayList Dividir(ArrayList puntos)
        {
            tramos = new ArrayList();
            tramo = new ArrayList();

            //tramo.Add(34);

            //tramos.Add(tramo);
           // tramos.Add(tramo);
            
            Boolean c = false; //bandera 1
            Boolean d = true; //bandera 2

            
            foreach (Punto punto in puntos)
            {
                


                if (punto.pres == 0)
                {
                    tramo.Add(punto);
                    c = true;
                }
                else 
                {
                    tramo.Add(punto);
                    d = true;
                    c = false;
                
                }
                if (c && d)
                {
                    tramos.Add(tramo);
                    tramo = new ArrayList(); // pisamos todos los datos 
                    d = false;
                    c = false;
                }
            }
            tramos.Add(tramo);
           
            return tramos;
        
        }
    }
}
