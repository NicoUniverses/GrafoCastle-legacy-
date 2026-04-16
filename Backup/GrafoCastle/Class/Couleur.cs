using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace GrafoCastle
{
    

    class Couleur
    {

        private Color c1 = Color.Cyan; // clarisimo
        private Color c2 = Color.DeepSkyBlue; // claro
        private Color c3 = Color.DarkBlue; // medio
        private Color c4 = Color.Black; // fuerte

        
        // Segun la presion retorna el color correspondiente       
        public Color SelectColor(Int32 pres)
        {
            

            if (pres > 750)
            {
                return (Color)c4;
            }
            else if (pres > 500)
            {
                return (Color)c3;
            }
            else if (pres > 300)
            {
                return (Color)c2;
            }
            else
            {
                return (Color)c1;
            }
        
        }
    }
}
