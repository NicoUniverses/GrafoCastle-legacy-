using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Windows.Forms;

namespace GrafoCastle


{
    class ArchivoMuestra
    {

        public static ArrayList datos;
              
        // guarda el archivo serializado en binario
        public static void save(ArrayList data,string archivo)
        {
        
            // To serialize the hashtable and its key/value pairs,  
            // you must first open a stream for writing. 
            // In this case, use a file stream.
            FileStream fs = new FileStream(archivo, FileMode.Create);

            // Construct a BinaryFormatter and use it to serialize the data to the stream.
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                formatter.Serialize(fs, data);
            }
            catch (SerializationException e)
            {
                Console.WriteLine("Se ha Fallado al Guardar el Archivo: " + e.Message);
                throw;
            }
            finally
            {
                fs.Close();
            }
            
        }

        // devuelve los datos de una muestra
        public static ArrayList open(string archivo,Boolean relative)
        {
            try
            {
                if (relative)
                {
                    archivo = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + archivo;
                  
                  
                }
             
                FileStream fs = new FileStream(archivo, FileMode.Open);

            // Open the file containing the data that you want to deserialize.
           // 
           

                BinaryFormatter formatter = new BinaryFormatter();

                // Deserialize the hashtable from the file and 
                // assign the reference to the local variable.
                return datos = (ArrayList)formatter.Deserialize(fs);

                fs.Close();
            }
            catch (Exception e)
            {
                
                MessageBox.Show("Ha ocurrido un Error al abrir el Archivo: " + e.Message);
                return datos;
            }
                   
                     
        }
    }
}
