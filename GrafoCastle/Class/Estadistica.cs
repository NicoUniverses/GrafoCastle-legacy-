using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using PenLapiz;

namespace GrafoCastle.Class
{
    class Estadistica
    {
        public ArrayList puntos;
        public float presionPromedio;
        public float velocidadPromedio;
        public float tiempoTotal;
        public Int32 tramosCount;
        public float tiempoAereo;
        public float velocidadX; // lleva la cuenta de cuanto avance en x hay, para poder calcular la velocidad
        public Int32 countPuntosPresion = 0; // cuenta la cantidad de puntos con presion que hay
        public ArrayList tramos;
        public ArrayList tramosAvance = new ArrayList();
        
        // estadisticas globales
        public double velocidadMuestraTotal = 0;
        public double avanceMuestraTotal = 0;

        public ArrayList tramosFisicosAereos = new ArrayList();


        public  Estadistica(ArrayList puntos)
        {
            Validar validar = new Validar(false);

            this.puntos = puntos;
            this.tiempoTotal = (float)(((Punto)(this.puntos[this.puntos.Count - 1])).time);
          
            Tramo tramo = new Tramo();
            this.tramos = tramo.Dividir(this.puntos);
            this.tramosCount = tramos.Count;
            this.calcular();            
        }

        public void presionTramos()
        {
                    
        
        }


        
        /// <summary>
        /// Calcula la velocidad y el avance 
        /// </summary>
        public void avanceVelocidadTramo()
        {
            Punto puntoAnt = ((Punto)((ArrayList)(this.tramos[0]))[0]);
                      

            float avanceXTemp = 0 ;
            float avanceYTemp = 0;
            float avanceTemp = 0;
             


            foreach (ArrayList tramo in this.tramos)
            {
                foreach (Punto punto in tramo)
                {
                    if (punto.pres != 0)
                    {
                        if (punto.x >= puntoAnt.x)
                        {
                            avanceXTemp =  avanceXTemp+ punto.x - puntoAnt.x;
                        }
                        else 
                        {
                            avanceXTemp = avanceXTemp + puntoAnt.x - punto.x ;
                        }
                        if (punto.y >= puntoAnt.y)
                        {
                            avanceYTemp = avanceYTemp + punto.y - puntoAnt.y;
                        }
                        else
                        {
                            avanceYTemp = avanceYTemp + puntoAnt.y - punto.y;

                        }
                        // caculculamos la hipotenusa
                        avanceTemp = (float)(avanceTemp + Math.Sqrt(Math.Pow(avanceXTemp,2) + Math.Pow(avanceYTemp,2)));
                        this.avanceMuestraTotal = this.avanceMuestraTotal + avanceTemp;

                    }


                }
                //asignamos
                Tramo tramoTemp = new Tramo();
                tramoTemp.avance = avanceTemp;
                tramoTemp.duracion = Math.Round((((Punto)(tramo[tramo.Count - 1])).time) - (double)((Punto)(tramo[0])).time, 2);
                // calculamos la velocidad del tramo
                tramoTemp.velocidad = tramoTemp.avance / tramoTemp.duracion;
                // vamos guardando para poder obtener la velocidad total global
                this.velocidadMuestraTotal = this.velocidadMuestraTotal + tramoTemp.velocidad;

                this.tramosAvance.Add(tramoTemp);

                // reiniciamos variables
                 avanceXTemp = 0;
                 avanceYTemp = 0;
                 avanceTemp = 0;
                
            }

            
        
        }


        public void TramosFisicoAereo()
        {
            double tiempoAereo = 0;
            double tiempoFisico = 0;
            Punto puntoAnt = ((Punto)((ArrayList)(this.tramos[0]))[0]);

            double presionMaxima = 0;
            double presionSuma = 0;

            foreach (ArrayList tramo in this.tramos)
            {
                foreach (Punto punto in tramo)
                {
                    if (punto.pres == 0)
                    {                   
                        tiempoAereo = tiempoAereo + punto.time - puntoAnt.time;

                    }
                    else 
                    {
                        tiempoFisico = tiempoFisico + punto.time - puntoAnt.time;
                    
                    }

                    if(presionMaxima < punto.pres)
                    {
                        presionMaxima = punto.pres;
                    }
                    presionSuma =  presionSuma + punto.pres;
                    puntoAnt = punto;
                
                }
                Tramo tramoTem = new Tramo();
                tramoTem.tiempoAereo = tiempoAereo;
                tramoTem.tiempoFisico = tiempoFisico;
                tramoTem.presionPromedio = presionSuma / tramo.Count;
                tramoTem.presionMaxima = presionMaxima;

                this.tramosFisicosAereos.Add(tramoTem);

                // reiniciamos todas la variables
                tiempoAereo = 0;
                tiempoFisico = 0;
                presionMaxima = 0;
                presionSuma = 0;
                  
            }
          
        }


        private void calcular()
        {
            float tiempoAereoTemp = 0;
            float presTemp = 0; 
            Punto puntoAnt = new Punto();
            puntoAnt.time = 0;
            puntoAnt.x = ((Punto)(this.puntos[0])).x;
            puntoAnt.y = ((Punto)(this.puntos[0])).y;
                 

            foreach(Punto punto in this.puntos)
            {
               
                //si la presion es nula
                if (punto.pres == 0)
                {
                    tiempoAereoTemp = (float)((punto.time - puntoAnt.time) + tiempoAereoTemp);

                }
                // si hay presion
                else 
                {
                    this.countPuntosPresion++;

                    if (puntoAnt.x > punto.x)
                    {
                        this.velocidadX = this.velocidadX + (puntoAnt.x - punto.x);

                    }
                    else 
                    {
                        this.velocidadX = this.velocidadX + (punto.x - puntoAnt.x);
                    }                 
                    
                    presTemp = punto.pres + presTemp;
                    
                }

                puntoAnt = punto;        
            }
            this.tiempoAereo = tiempoAereoTemp;
            this.presionPromedio = presTemp / puntos.Count;

            this.velocidadPromedio = (float)(this.velocidadX / this.tiempoTotal);
        }


        public Int32 getPresionPromedio()
        {
            return Convert.ToInt32(presionPromedio);
        }
        public Int32 getVelocidadPromedio()
        {
            return Convert.ToInt32(this.velocidadPromedio);
        
        }

        public float getTiempoTotal()
        {
            return this.tiempoTotal;        
        }

        public Int32 getTramos()
        {
            return this.tramosCount;
        
        }
        public float getTiempoAereo()
        {
            return this.tiempoAereo;
        }
            

    }
}
