namespace ProyectoP5.Presentacion
{
    partial class Registrodeusuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label5 = new Label();
            txtPerfil = new Label();
            comboBox1 = new ComboBox();
            conexionBDBindingSource = new BindingSource(components);
            button3 = new Button();
            lblContrasena = new Label();
            lblConfirmarContrasena = new Label();
            txtContrasena = new TextBox();
            txtConfirmarContrasena = new TextBox();
            ((System.ComponentModel.ISupportInitialize)conexionBDBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 105);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 0;
            label2.Text = "Nombre ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(460, 105);
            label3.Name = "label3";
            label3.Size = new Size(60, 19);
            label3.TabIndex = 1;
            label3.Text = "Teléfono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 200);
            label4.Name = "label4";
            label4.Size = new Size(125, 19);
            label4.TabIndex = 2;
            label4.Text = "Correo electrónico ";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(30, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(390, 25);
            textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(460, 135);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(390, 25);
            textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(30, 230);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(390, 25);
            textBox4.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(52, 73, 94);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(30, 390);
            button1.Name = "button1";
            button1.Size = new Size(185, 40);
            button1.TabIndex = 6;
            button1.Text = "Volver al menú";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(30, 135, 75);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(665, 390);
            button2.Name = "button2";
            button2.Size = new Size(185, 40);
            button2.TabIndex = 7;
            button2.Text = "Registrar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(35, 55, 85);
            label5.Location = new Point(30, 20);
            label5.Name = "label5";
            label5.Size = new Size(780, 48);
            label5.TabIndex = 8;
            label5.Text = "REGISTRO DE USUARIOS";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            label5.Click += label5_Click;
            // 
            // txtPerfil
            // 
            txtPerfil.AutoSize = true;
            txtPerfil.Location = new Point(460, 200);
            txtPerfil.Name = "txtPerfil";
            txtPerfil.Size = new Size(38, 19);
            txtPerfil.TabIndex = 9;
            txtPerfil.Text = "Perfil";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1-ADMINISTRADOR", "2-VENDEDOR", "3-BODEGUERO", "4-CLIENTE" });
            comboBox1.Location = new Point(460, 230);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(390, 25);
            comboBox1.TabIndex = 10;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // conexionBDBindingSource
            // 
            conexionBDBindingSource.DataSource = typeof(Datos.ConexionBD);
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(110, 120, 130);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(460, 390);
            button3.Name = "button3";
            button3.Size = new Size(185, 40);
            button3.TabIndex = 11;
            button3.Text = "Limpiar";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Enabled = false;
            lblContrasena.Location = new Point(30, 280);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(79, 19);
            lblContrasena.TabIndex = 12;
            lblContrasena.Text = "Contraseña";
            // 
            // lblConfirmarContrasena
            // 
            lblConfirmarContrasena.AutoSize = true;
            lblConfirmarContrasena.Enabled = false;
            lblConfirmarContrasena.Location = new Point(460, 280);
            lblConfirmarContrasena.Name = "lblConfirmarContrasena";
            lblConfirmarContrasena.Size = new Size(141, 19);
            lblConfirmarContrasena.TabIndex = 21;
            lblConfirmarContrasena.Text = "Confirmar contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.Enabled = false;
            txtContrasena.Location = new Point(30, 306);
            txtContrasena.MaxLength = 128;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(390, 25);
            txtContrasena.TabIndex = 20;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.Enabled = false;
            txtConfirmarContrasena.Location = new Point(460, 306);
            txtConfirmarContrasena.MaxLength = 128;
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.Size = new Size(390, 25);
            txtConfirmarContrasena.TabIndex = 21;
            txtConfirmarContrasena.UseSystemPasswordChar = true;
            // 
            // Registrodeusuarios
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(880, 460);
            Controls.Add(button3);
            Controls.Add(lblContrasena);
            Controls.Add(txtContrasena);
            Controls.Add(lblConfirmarContrasena);
            Controls.Add(txtConfirmarContrasena);
            Controls.Add(comboBox1);
            Controls.Add(txtPerfil);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Font = new Font("Segoe UI", 10F);
            Name = "Registrodeusuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - REGISTRO DE USUARIOS";
            FormClosed += Registrodeusuarios_FormClosed;
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)conexionBDBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button button1;
        private Button button2;
        private Label label5;
        private Label txtPerfil;
        private ComboBox comboBox1;
        private Label lblContrasena;
        private Label lblConfirmarContrasena;
        private TextBox txtContrasena;
        private TextBox txtConfirmarContrasena;
        private BindingSource conexionBDBindingSource;
        private Button button3;
    }
}