using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.Common;
using System.Data.OleDb;
using GrafoCastle.DatabaseGrafoCastleDataSetTableAdapters;


namespace GrafoCastle
{
    public class Muestra
    {

        public static Int32 getUltimoMuestraId()
        {
            MuestraTableAdapter muestraTableAdapter = new MuestraTableAdapter();
            DataTable dataTable = new DataTable();
            dataTable = muestraTableAdapter.GetDataByAllId();
            return  (Int32)dataTable.Rows[0][0];
                    
        }

        public static Int32 saveMuestra()
        {
            MuestraTableAdapter muestraTableAdapter = new MuestraTableAdapter();
            DataTable dataTable = new DataTable();
            muestraTableAdapter.InsertQueryFirstMuestra(System.DateTime.Now);
            return Muestra.getUltimoMuestraId();
        }
        /// <summary>
        /// Actualizamos el nombre del archivo de la muestra una vez salvado
        /// </summary>
        public static void updateFile(String filePath,Int32 id)
        {
            MuestraTableAdapter muestraTableAdapter = new MuestraTableAdapter();
            muestraTableAdapter.UpdateQueryFirstMuestraFile(filePath, id); 

        }


       
    }
}
