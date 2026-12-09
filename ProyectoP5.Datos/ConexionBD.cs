using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace ProyectoP5.Datos
{
    public class ConexionBD
    {
        /// Crear Conexión
        public static MySqlConnection CrearConexion()
        {
            MySqlConnection conectar = new MySqlConnection("Server=localhost;Port=3306;Database=sistema_ventas;User ID=root;Password=;");
            try
            {
                conectar.Open();
                Console.WriteLine("Conexión exitosa a la base de datos.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al conectar con MySQL (Código {ex.Number}): {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
            }
            return conectar;
        }
    }
}
