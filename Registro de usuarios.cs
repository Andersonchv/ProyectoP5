using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoP5.Datos;
using ProyectoP5.Entidades;

namespace ProyectoP5.Presentacion
{
    public partial class Registrodeusuarios : Form
    {
        public Registrodeusuarios()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Gestiondeusuarios Gestiondeusuarios = new Gestiondeusuarios();
            Gestiondeusuarios.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool requiere = Gestion_usuarios.RequiereContrasena(comboBox1.Text);
            txtContrasena.Enabled = requiere;
            txtConfirmarContrasena.Enabled = requiere;
            lblContrasena.Enabled = requiere;
            lblConfirmarContrasena.Enabled = requiere;
            if (!requiere)
            {
                txtContrasena.Clear();
                txtConfirmarContrasena.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Completa todos los campos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool requiere = Gestion_usuarios.RequiereContrasena(comboBox1.Text);
            if (requiere && (string.IsNullOrWhiteSpace(txtContrasena.Text) || txtContrasena.Text.Length < 8))
            {
                MessageBox.Show("La contraseña debe tener mínimo 8 caracteres.");
                return;
            }
            if (requiere && txtContrasena.Text != txtConfirmarContrasena.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                if (comboBox1.Text == "4-CLIENTE")
                {
                    Cliente cliente = new Cliente();
                    cliente.Nombre = textBox2.Text.Trim();
                    cliente.Telefono = textBox3.Text.Trim();
                    cliente.Correo = textBox4.Text.Trim();
                    Gestion_usuarios.AgregarClientes(cliente);
                    MessageBox.Show("Cliente registrado correctamente.", "Registro completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Usuario usuario = new Usuario
                  (textBox2.Text.Trim(),
                  textBox3.Text.Trim(),
                  textBox4.Text.Trim(),
                  comboBox1.Text.Trim());
                    Gestion_usuarios.Agregar(usuario, requiere ? txtContrasena.Text : null);
                    MessageBox.Show("Usuario registrado correctamente.", "Registro completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    txtContrasena.Clear();
                    txtConfirmarContrasena.Clear();
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            { MessageBox.Show($"No se pudo realizar el registro:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            txtContrasena.Clear();
            txtConfirmarContrasena.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void Registrodeusuarios_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
