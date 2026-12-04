
using MySql.Data.MySqlClient;
using ProyectoP5.Entidades;
using System.Security.Cryptography;
using System;

namespace ProyectoP5.Datos
{
    public class Gestion_usuarios
    {
        public static bool RequiereContrasena(string rol)
        {
            return rol == "1-ADMINISTRADOR" || rol == "2-VENDEDOR" || rol == "3-BODEGUERO";}

        public static string ProtegerContrasena(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, 600000, HashAlgorithmName.SHA256, 32);

            return Convert.ToBase64String(sal) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerificarContrasena(string contrasena, string almacenada)
        {
            string[] partes = almacenada.Split(':');
            if (partes.Length != 2)
                return false;
            try
            {
                byte[] sal = Convert.FromBase64String(partes[0]);
                byte[] hashGuardado = Convert.FromBase64String(partes[1]);

                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, 600000, HashAlgorithmName.SHA256, 32);

                return CryptographicOperations.FixedTimeEquals(hashGuardado, hashIngresado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public static int Agregar(Usuario usuario, string? contrasena = null)
        {
            bool requiere = RequiereContrasena(usuario.Rol);

            if (requiere && (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8))
            {
                throw new ArgumentException("El usuario debe tener una contraseña.");
            }

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand("INSERT INTO usuarios " + "(nombre, telefono, correo, activo, rol, contrasena) " + "VALUES (@nombre, @telefono, @correo, @activo, " + "@rol, @contrasena)", conexion);
            comando.Parameters.Add("@nombre",MySqlDbType.VarChar).Value = usuario.Nombre;
            comando.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = usuario.Telefono;
            comando.Parameters.Add("@correo", MySqlDbType.VarChar).Value = usuario.Correo;
            comando.Parameters.Add("@activo", MySqlDbType.Int32).Value = 1;
            comando.Parameters.Add("@rol",MySqlDbType.VarChar).Value = usuario.Rol;
            comando.Parameters.Add("@contrasena", MySqlDbType.VarChar).Value = requiere? (object)ProtegerContrasena(contrasena!): DBNull.Value;
            return comando.ExecuteNonQuery();
        }
       public static int AgregarClientes(Cliente cliente)
        {
            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand("INSERT INTO clientes" + "(nombre, telefono, correo, activo) " + "VALUES (@nombre, @telefono, @correo, @activo)", conexion);
            comando.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = cliente.Nombre;
            comando.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = cliente.Telefono;
            comando.Parameters.Add("@correo", MySqlDbType.VarChar).Value = cliente.Correo;
            comando.Parameters.Add("@activo", MySqlDbType.Int32).Value = 1;
            return comando.ExecuteNonQuery();
        }
        public static List<Usuario> Obtenertodos()
        {
            List<Usuario> lista = new List<Usuario>();

            String sql = "SELECT id, nombre, telefono, correo, activo, rol FROM usuarios WHERE activo = 1 \r\nUNION ALL \r\nSELECT id, nombre, telefono, correo, activo,'4-CLIENTE' AS rol FROM clientes WHERE activo = 1 ";

            MySqlConnection conexion = ConexionBD.CrearConexion();
            MySqlCommand comando = new MySqlCommand(sql, conexion);

            MySqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                Usuario usuario = new Usuario();
                usuario.Id = reader.GetInt32(0);
                usuario.Nombre = reader.GetString(1);
                usuario.Telefono = reader.GetString(2);
                usuario.Correo = reader.GetString(3);
                usuario.Rol = reader.GetString(5);

                lista.Add(usuario);
            }
            return lista;
        }

        public static List<Usuario> Buscar(string texto)
        {
            List<Usuario> lista = new List<Usuario>();

            string sql = @"SELECT id, nombre, telefono, correo, activo, rol FROM usuarios WHERE activo = 1 AND (CAST(id AS CHAR) = @exacto OR nombre   LIKE @parcial OR telefono LIKE @parcial OR correo   LIKE @parcial) OR rol LIKE @parcial";

            using (MySqlConnection conexion = ConexionBD.CrearConexion())
            using (MySqlCommand comando = new MySqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@exacto", texto);
                comando.Parameters.AddWithValue("@parcial", "%" + texto + "%");

                if (conexion.State != System.Data.ConnectionState.Open)
                    conexion.Open();

                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Usuario usuario = new Usuario();
                        usuario.Id = reader.GetInt32(0);
                        usuario.Nombre = reader.GetString(1);
                        usuario.Telefono = reader.GetString(2);
                        usuario.Correo = reader.GetString(3);
                        usuario.Rol = reader.GetString(5);

                        lista.Add(usuario);
                    }
                }
            }

            return lista;
        }
        public static Usuario ObtenerUsuario(int Id)
        {
            Usuario usuario = new Usuario();
            MySqlConnection conexion = ConexionBD.CrearConexion(); 

            MySqlCommand comando = new MySqlCommand(String.Format("SELECT id, nombre, telefono, correo, activo, rol FROM usuarios WHERE id={0}", Id), conexion);
            MySqlDataReader reader = comando.ExecuteReader();
            while(reader.Read())
            {
                usuario.Id = reader.GetInt32(0);
                usuario.Nombre = reader.GetString(1);
                usuario.Telefono = reader.GetString(2);
                usuario.Correo = reader.GetString(3);
                usuario.Rol = reader.GetString(5);

            }
            conexion.Close();
            return usuario;

        }
        public static int Actualizar(Usuario usuario, string? contrasena = null)
        {
            bool requiere = RequiereContrasena(usuario.Rol);
            using MySqlConnection conexion = ConexionBD.CrearConexion();

            if (requiere && string.IsNullOrEmpty(contrasena))
            {
                using MySqlCommand consulta = new MySqlCommand("SELECT contrasena FROM usuarios WHERE id = @id", conexion);
                consulta.Parameters.AddWithValue("@id", usuario.Id);
                object? resultado = consulta.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value || string.IsNullOrWhiteSpace(resultado.ToString()))
                    throw new ArgumentException("Debe asignar una contraseña al usuario.");
            }
            if (requiere && !string.IsNullOrEmpty(contrasena) && (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8))
                throw new ArgumentException("La contraseña debe tener mínimo 8 caracteres.");

            string sql = "UPDATE usuarios SET nombre = @nombre, telefono = @telefono, correo = @correo, rol = @rol, " + "contrasena = CASE WHEN @requiere = 0 THEN NULL WHEN @clave IS NULL THEN contrasena ELSE @clave END WHERE id = @id";
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
            comando.Parameters.AddWithValue("@telefono", usuario.Telefono);
            comando.Parameters.AddWithValue("@correo", usuario.Correo);
            comando.Parameters.AddWithValue("@rol", usuario.Rol);
            comando.Parameters.AddWithValue("@id", usuario.Id);
            comando.Parameters.AddWithValue("@requiere", requiere ? 1 : 0);
            comando.Parameters.Add("@clave", MySqlDbType.VarChar).Value = requiere && !string.IsNullOrEmpty(contrasena) ? (object)ProtegerContrasena(contrasena) : DBNull.Value;
            return comando.ExecuteNonQuery();
        }

        public static int Eliminar(Usuario usuario)
        {
            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(
                "UPDATE usuarios SET activo = 0 WHERE id = @id", conexion);

            comando.Parameters.Add("@id", MySqlDbType.Int32).Value = usuario.Id;

            return comando.ExecuteNonQuery();

        }
    }
 }