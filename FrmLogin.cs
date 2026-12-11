using ProyectoP5.Datos;
using MySql.Data.MySqlClient;

namespace ProyectoP5.Presentacion
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingrese el usuario y la contraseña.", "Acceso");
                return;
            }

            try
            {
                using var conexion = ConexionBD.CrearConexion();

                using var comando = new MySqlCommand("SELECT contrasena FROM usuarios " + "WHERE nombre = @nombre AND activo = 1 " + "AND rol IN ('1-ADMINISTRADOR', '2-VENDEDOR', '3-BODEGUERO')", conexion);

                comando.Parameters.AddWithValue("@nombre", txtUsuario.Text.Trim());

                using var reader = comando.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Usuario o clave incorrectos.", "Acceso");
                    return;
                }

                string? almacenada = reader.IsDBNull(0) ? null : reader.GetString(0);

                if (reader.Read())
                {
                    MessageBox.Show("Hay más de un empleado con ese nombre.", "Acceso");
                    return;
                }

                if (!string.IsNullOrEmpty(almacenada) && Gestion_usuarios.VerificarContrasena(txtClave.Text, almacenada))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Usuario o clave incorrectos.", "Acceso");
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo validar el usuario: " + ex.Message, "Error");
            }
        }

        private void lblAcceso_Click(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}