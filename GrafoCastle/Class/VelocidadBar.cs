using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace GrafoCastle
{
    class VelocidadBar
    {

        public static double GetVelocidad(DevExpress.XtraEditors.TrackBarControl velocidadBar)
        {
            switch (velocidadBar.Value)
            {
                case 0:
                    return 0.3;
                case 1:
                    return 0.65;
                case 2:
                    return 0.8;
                case 3:
                    return 1;
                case 4:
                    return 1.3;
                case 5:
                    return 1.9;
                case 6:
                    return 2;
                               
            
            }
            return 1;
        
        }
    }
}
