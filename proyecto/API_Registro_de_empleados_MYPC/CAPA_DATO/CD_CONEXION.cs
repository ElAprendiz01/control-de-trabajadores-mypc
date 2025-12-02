using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace CAPA_DATO
{
    public class CD_CONEXION

    { private readonly string _connectionString;// cadena de conexión privada para almacenar la cadena de conexion
        private SqlConnection _connection;  // objeto que representa la conexion a la base de datos
        public CD_CONEXION(IConfiguration configuration) // constructor que recibe la configuracion de la aplicacion, especialmente el appsettings.json donde se encuentra la cadena de conexion
        {
            _connectionString = configuration.GetConnectionString("cnxSQL"); // obtiene la cadena de conexion desde la configuracion
            _connection = new SqlConnection(_connectionString); // inicializa el objeto de conexion o crea una instancia  con la cadena de conexion
        }
        public SqlConnection abrirconexion() // método para abrir la conexión a la base de datos
        {
            if (_connection.State == ConnectionState.Closed) // verifica si la conexión está cerrada

                _connection.Open(); // abre la conexión si está cerrada
            return _connection; // me retornoa la conexión abierta
        }
        
        public SqlConnection Cerrarconexion() // método para cerrar la conexión a la base de datos
        {
            if (_connection.State == ConnectionState.Open) // verifica si la conexión está abierta

                _connection.Close();// cierra la conexión si está abierta

            return _connection; // me retornoa la conexión cerrada
        }
        

    }
}
