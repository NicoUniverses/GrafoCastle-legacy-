using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Xml.Serialization;
using System.Data.OleDb;


namespace GrafoCastle
{
   // [XmlRootAttribute("Informacion", Namespace = "", IsNullable = false)]
    class Informacion
    {
        public void getMuestraInfo(Int32 muestraId)
        {
            OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.SQLSERVER.CE.OLEDB.3.5;Data Source=|DataDirectory|\DatabaseGrafoCastle.sdf");
            OleDbCommand command = new OleDbCommand("Select * from Persona");
            command.Connection = connection;
            connection.Open();
            command.ExecuteNonQuery();
            OleDbDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                reader[2].ToString();


            }

        
        }
    
    }
}
