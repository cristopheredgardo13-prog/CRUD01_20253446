using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CRUD01_20253446
{
    internal class conexion
    {
        //Parametros para la cadena conexion
        public string servidor, usuario, clave, db;
        public string cadena;
        // funcion que tendra la cadena de conexion
    
        public void conec() {

            servidor = "CHRISTOPHER\\SQLEXPRESS";
            db = "BD_20253446";
            usuario = "sa";
            clave = "YOCONTRASEÑA";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }


    }
}


