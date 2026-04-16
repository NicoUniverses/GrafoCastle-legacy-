using System;
using System.Collections.Generic;
using System.Text;
using GrafoCastle.Properties;
using System.Windows.Forms;



namespace GrafoCastle.Class
{
    class Extension
    {
        public static void asociar()
        {
             // Initializes a FileAssociator for the file e
           AF_FileAssociator assoc = new AF_FileAssociator(".gst");

           
           /*
            // Creates the association with 'MyApp'
            assoc.Create("GrafoCastleaa1", 
                "GrafoCastleaa1",
                new ProgramIcon(@"C:\Documents and Settings\nixs\Mis documentos\Visual Studio 2008\Projects\Grafocastle\GrafoCastle\bin\Debug\grafocastle_ico3.ico"),
                new ExecApplication(@"C:\Documents and Settings\nixs\Mis documentos\Visual Studio 2008\Projects\Grafocastle\GrafoCastle\bin\Debug\GrafoCastle.exe"),
                new OpenWithList(new string[] { "GrafoCastle.exe" }));
            */
            
            assoc.Create("GrafoCastle",
             "GrafoCastle",
             new ProgramIcon(Application.StartupPath + @"\grafocastle.ico"),
             new ExecApplication(Application.StartupPath + @"\GrafoCastle.exe"),
             new OpenWithList(new string[] { "GrafoCastle.exe" }));
            

            
            /*

            // Checks whether the association exists or not.
            bool exists = assoc.Exists;

            // Gets each piece of association information individually, as a string.
            string id = assoc.ID;
            string description = assoc.Description;
            string icon = assoc.DefaultIcon.IconPath;
            string app = assoc.Executable.Path;
            string[] openWith = assoc.OpenWith.List;

           */
        
        }
      
    }
}
