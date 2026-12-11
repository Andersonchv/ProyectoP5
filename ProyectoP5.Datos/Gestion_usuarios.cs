using System.Security.Cryptography;
using MySql.Data.MySqlClient;
using ProyectoP5.Entidades;

namespace ProyectoP5.Datos
{
    public class Gestion_usuarios
    {
        public static bool RequiereContrasena(string rol)
        {
            return rol is "1-ADMINISTRADOR" or "2-VENDEDOR" or "3-BODEGUERO";
        }

        public static string ProtegerContrasena(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena, sal, 600000, HashAlgorithmName.SHA256, 32);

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
                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                    contrasena, sal, 600000, HashAlgorithmName.SHA256, 32);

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
                throw new ArgumentException("El usuario debe tener una contraseña.");

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(
                "INSERT INTO usuarios (nombre, telefono, correo, activo, rol, contrasena) " +
                "VALUES (@nombre, @telefono, @correo, @activo, @rol, @contrasena)", conexion);
            comando.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = usuario.Nombre;
            comando.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = usuario.Telefono;
            comando.Parameters.Add("@correo", MySqlDbType.VarChar).Value = usuario.Correo;
            comando.Parameters.Add("@activo", MySqlDbType.Int32).Value = 1;
            comando.Parameters.Add("@rol", MySqlDbType.VarChar).Value = usuario.Rol;
            comando.Parameters.Add("@contrasena", MySqlDbType.VarChar).Value = requiere
                ? ProtegerContrasena(contrasena!)
                : DBNull.Value;
            return comando.ExecuteNonQuery();
        }

        public static int AgregarClientes(Cliente cliente)
        {
            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(
                "INSERT INTO clientes (nombre, telefono, correo, activo) " +
                "VALUES (@nombre, @telefono, @correo, @activo)", conexion);
            comando.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = cliente.Nombre;
            comando.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = cliente.Telefono;
            comando.Parameters.Add("@correo", MySqlDbType.VarChar).Value = cliente.Correo;
            comando.Parameters.Add("@activo", MySqlDbType.Int32).Value = 1;
            return comando.ExecuteNonQuery();
        }

        public static List<Usuario> Obtenertodos()
        {
            var lista = new List<Usuario>();
            const string sql = @"
                SELECT id, nombre, telefono, correo, rol
                FROM usuarios
                WHERE activo = 1
                UNION ALL
                SELECT id, nombre, telefono, correo, '4-CLIENTE' AS rol
                FROM clientes
                WHERE activo = 1";

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            using MySqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Telefono = reader.GetString(2),
                    Correo = reader.GetString(3),
                    Rol = reader.GetString(4)
                });
            }

            return lista;
        }

        public static List<Usuario> Buscar(string texto)
        {
            var lista = new List<Usuario>();
            const string sql = @"
                SELECT id, nombre, telefono, correo, rol
                FROM usuarios
                WHERE activo = 1
                  AND (CAST(id AS CHAR) = @exacto OR nombre LIKE @parcial
                       OR telefono LIKE @parcial OR correo LIKE @parcial
                       OR rol LIKE @parcial)
                UNION ALL
                SELECT id, nombre, telefono, correo, '4-CLIENTE' AS rol
                FROM clientes
                WHERE activo = 1
                  AND (CAST(id AS CHAR) = @exacto OR nombre LIKE @parcial
                       OR telefono LIKE @parcial OR correo LIKE @parcial
                       OR '4-CLIENTE' LIKE @parcial)";

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@exacto", texto);
            comando.Parameters.AddWithValue("@parcial", "%" + texto + "%");
            using MySqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Telefono = reader.GetString(2),
                    Correo = reader.GetString(3),
                    Rol = reader.GetString(4)
                });
            }

            return lista;
        }

        public static Cliente ObtenerCliente(int id)
        {
            var cliente = new Cliente();
            const string sql = @"
                SELECT id, nombre, telefono, correo
                FROM clientes
                WHERE id = @id AND activo = 1";

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@id", id);
            using MySqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                cliente.Id = reader.GetInt32(0);
                cliente.Nombre = reader.GetString(1);
                cliente.Telefono = reader.GetString(2);
                cliente.Correo = reader.GetString(3);
            }

            return cliente;
        }

        public static Usuario ObtenerUsuario(int id, string? rol = null)
        {
            if (rol == "4-CLIENTE")
            {
                Cliente cliente = ObtenerCliente(id);
                return new Usuario
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    Telefono = cliente.Telefono,
                    Correo = cliente.Correo,
                    Rol = "4-CLIENTE"
                };
            }

            var usuario = new Usuario();
            const string sql = @"
                SELECT id, nombre, telefono, correo, rol
                FROM usuarios
                WHERE id = @id AND activo = 1";

            using MySqlConnection conexion = ConexionBD.CrearConexion();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@id", id);
            using MySqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                usuario.Id = reader.GetInt32(0);
                usuario.Nombre = reader.GetString(1);
                usuario.Telefono = reader.GetString(2);
                usuario.Correo = reader.GetString(3);
                usuario.Rol = reader.GetString(4);
            }

            return usuario;
        }

        public static int Actualizar(Usuario usuario, string? contrasena = null)
        {
            using MySqlConnection conexion = ConexionBD.CrearConexion();
            if (usuario.Rol == "4-CLIENTE")
            {
                const string sqlCliente = @"
                    UPDATE clientes
                    SET nombre = @nombre, telefono = @telefono, correo = @correo
                    WHERE id = @id AND activo = 1";
                using MySqlCommand comandoCliente = new MySqlCommand(sqlCliente, conexion);
                comandoCliente.Parameters.AddWithValue("@nombre", usuario.Nombre);
                comandoCliente.Parameters.AddWithValue("@telefono", usuario.Telefono);
                comandoCliente.Parameters.AddWithValue("@correo", usuario.Correo);
                comandoCliente.Parameters.AddWithValue("@id", usuario.Id);
                return comandoCliente.ExecuteNonQuery();
            }

            bool requiere = RequiereContrasena(usuario.Rol);
            if (requiere && string.IsNullOrEmpty(contrasena))
            {
                using MySqlCommand consulta = new MySqlCommand(
                    "SELECT contrasena FROM usuarios WHERE id = @id AND activo = 1", conexion);
                consulta.Parameters.AddWithValue("@id", usuario.Id);
                object? resultado = consulta.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value ||
                    string.IsNullOrWhiteSpace(resultado.ToString()))
                    throw new ArgumentException("Debe asignar una contraseña al usuario.");
            }

            if (requiere && !string.IsNullOrEmpty(contrasena) &&
                (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8))
                throw new ArgumentException("La contraseña debe tener mínimo 8 caracteres.");

            const string sql = @"
                UPDATE usuarios
                SET nombre = @nombre, telefono = @telefono, correo = @correo, rol = @rol,
                    contrasena = CASE WHEN @requiere = 0 THEN NULL
                                      WHEN @clave IS NULL THEN contrasena ELSE @clave END
                WHERE id = @id AND activo = 1";
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
            comando.Parameters.AddWithValue("@telefono", usuario.Telefono);
            comando.Parameters.AddWithValue("@correo", usuario.Correo);
            comando.Parameters.AddWithValue("@rol", usuario.Rol);
            comando.Parameters.AddWithValue("@id", usuario.Id);
            comando.Parameters.AddWithValue("@requiere", requiere ? 1 : 0);
            comando.Parameters.Add("@clave", MySqlDbType.VarChar).Value =
                requiere && !string.IsNullOrEmpty(contrasena)
                    ? ProtegerContrasena(contrasena)
                    : DBNull.Value;
            return comando.ExecuteNonQuery();
        }

        public static int Eliminar(Usuario usuario)
        {
            using MySqlConnection conexion = ConexionBD.CrearConexion();

            // Los clientes con ventas registradas no se pueden eliminar
            if (usuario.Rol == "4-CLIENTE")
            {
                using MySqlCommand verificar = new MySqlCommand(
                    "SELECT COUNT(*) FROM ventas WHERE cliente_id = @id", conexion);
                verificar.Parameters.Add("@id", MySqlDbType.Int32).Value = usuario.Id;

                if (Convert.ToInt32(verificar.ExecuteScalar()) > 0)
                {
                    throw new InvalidOperationException(
                        "No se puede eliminar el cliente porque tiene ventas registradas.");
                }
            }

            string tabla = usuario.Rol == "4-CLIENTE" ? "clientes" : "usuarios";
            using MySqlCommand comando = new MySqlCommand(
                $"UPDATE {tabla} SET activo = 0 WHERE id = @id AND activo = 1", conexion);
            comando.Parameters.Add("@id", MySqlDbType.Int32).Value = usuario.Id;
            return comando.ExecuteNonQuery();
        }
    }
}