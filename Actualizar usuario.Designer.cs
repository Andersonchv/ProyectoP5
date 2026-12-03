namespace ProyectoP5.Presentacion
{
    partial class Actualizar_usuario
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            txtID = new TextBox();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            dgvbuscar = new DataGridView();
            button4 = new Button();
            comboBox1 = new ComboBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvbuscar).BeginInit();
            lblContrasena = new Label();
            lblConfirmarContrasena = new Label();
            txtContrasena = new TextBox();
            txtConfirmarContrasena = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 

            label1.Location = new Point(30, 20);
            label1.Name = "label1";

            label1.Size = new Size(780, 48);
            label1.TabIndex = 0;

            label1.Text = "ACTUALIZACIÓN DE USUARIO";

            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;

            label2.Location = new Point(710, 105);
            label2.Name = "label2";

            label2.Size = new Size(260, 24);
            label2.TabIndex = 1;
            label2.Text = "Id";
            // 
            // label3
            // 
            label3.AutoSize = true;

            label3.Location = new Point(710, 180);
            label3.Name = "label3";

            label3.Size = new Size(260, 24);
            label3.TabIndex = 2;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;

            label4.Location = new Point(710, 255);
            label4.Name = "label4";

            label4.Size = new Size(260, 24);
            label4.TabIndex = 3;
            label4.Text = "Teléfono";
            // 
            // label5
            // 
            label5.AutoSize = true;

            label5.Location = new Point(710, 330);
            label5.Name = "label5";

            label5.Size = new Size(260, 24);
            label5.TabIndex = 4;
            label5.Text = "Correo electrónico";
            // 
            // textBox1
            // 

            textBox1.Location = new Point(30, 100);
            textBox1.Name = "textBox1";

            textBox1.Size = new Size(480, 30);
            textBox1.TabIndex = 6;
            // 
            // txtID
            // 

            txtID.Location = new Point(710, 130);
            txtID.Name = "txtID";

            txtID.Size = new Size(260, 28);
            txtID.TabIndex = 7;
            // 
            // txtNombre
            // 

            txtNombre.Location = new Point(710, 205);
            txtNombre.Name = "txtNombre";

            txtNombre.Size = new Size(260, 28);
            txtNombre.TabIndex = 8;
            // 
            // txtTelefono
            // 

            txtTelefono.Location = new Point(710, 280);
            txtTelefono.Name = "txtTelefono";

            txtTelefono.Size = new Size(260, 28);
            txtTelefono.TabIndex = 9;
            // 
            // txtCorreo
            // 

            txtCorreo.Location = new Point(710, 355);
            txtCorreo.Name = "txtCorreo";

            txtCorreo.Size = new Size(260, 28);
            txtCorreo.TabIndex = 10;
            // 
            // button1
            // 

            button1.Location = new Point(530, 95);
            button1.Name = "button1";

            button1.Size = new Size(150, 38);
            button1.TabIndex = 11;
            button1.Text = "Buscar ";

            button1.Click += button1_Click;
            // 
            // button2
            // 

            button2.Location = new Point(790, 610);
            button2.Name = "button2";

            button2.Size = new Size(180, 38);
            button2.TabIndex = 12;
            button2.Text = "Actualizar";

            button2.Click += button2_Click;
            // 
            // button3
            // 

            button3.Location = new Point(30, 610);
            button3.Name = "button3";

            button3.Size = new Size(185, 38);
            button3.TabIndex = 13;

            button3.Text = "Atrás al menú";

            button3.Click += button3_Click;
            // 
            // dgvbuscar
            // 
            dgvbuscar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvbuscar.Location = new Point(30, 150);
            dgvbuscar.Name = "dgvbuscar";

            dgvbuscar.Size = new Size(650, 440);
            dgvbuscar.TabIndex = 14;
            dgvbuscar.CellClick += dgvbuscar_CellClick;
            // 
            // button4
            // 

            button4.Location = new Point(580, 610);
            button4.Name = "button4";

            button4.Size = new Size(180, 38);
            button4.TabIndex = 15;
            button4.Text = "Limpiar ";

            button4.Click += button4_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1-ADMINISTRADOR", "2-VENDEDOR", "3-BODEGUERO", "4-CLIENTE" });

            comboBox1.Location = new Point(710, 430);
            comboBox1.Name = "comboBox1";

            comboBox1.Size = new Size(260, 28);
            comboBox1.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;

            label6.Location = new Point(710, 405);
            label6.Name = "label6";

            label6.Size = new Size(260, 24);
            label6.TabIndex = 17;
            label6.Text = "Rol";
            // 
            // Actualizar_usuario
            // 
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1000, 665);
            Controls.Add(label6);
            lblContrasena.AutoSize = true;
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Text = "Nueva contraseña";
            lblContrasena.Location = new Point(710, 470);
            lblContrasena.Enabled = false;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Location = new Point(710, 496);
            txtContrasena.Size = new Size(260, 30);
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.MaxLength = 128;
            txtContrasena.Enabled = false;
            txtContrasena.TabIndex = 20;
            Controls.Add(lblContrasena);
            Controls.Add(txtContrasena);
            lblConfirmarContrasena.AutoSize = true;
            lblConfirmarContrasena.Name = "lblConfirmarContrasena";
            lblConfirmarContrasena.Text = "Confirmar contraseña";
            lblConfirmarContrasena.Location = new Point(710, 535);
            lblConfirmarContrasena.Enabled = false;
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.Location = new Point(710, 561);
            txtConfirmarContrasena.Size = new Size(260, 30);
            txtConfirmarContrasena.UseSystemPasswordChar = true;
            txtConfirmarContrasena.MaxLength = 128;
            txtConfirmarContrasena.Enabled = false;
            txtConfirmarContrasena.TabIndex = 21;
            Controls.Add(lblConfirmarContrasena);
            Controls.Add(txtConfirmarContrasena);
            Controls.Add(comboBox1);
            Controls.Add(button4);
            Controls.Add(dgvbuscar);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtNombre);
            Controls.Add(txtID);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Actualizar_usuario";

            StartPosition = FormStartPosition.CenterScreen;

            Text = "NexoVentas - Actualizar usuario";
            FormClosed += Actualizar_usuario_FormClosed;
            Load += Actualizar_usuario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvbuscar).EndInit();

            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            label1.ForeColor = Color.FromArgb(35, 55, 85);
            button1.BackColor = Color.FromArgb(30, 110, 205);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;
            button1.Font = new Font("Segoe UI", 10F);
            button1.TextAlign = ContentAlignment.MiddleCenter;
            button2.BackColor = Color.FromArgb(30, 110, 205);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.UseVisualStyleBackColor = false;
            button2.Font = new Font("Segoe UI", 10F);
            button2.TextAlign = ContentAlignment.MiddleCenter;
            button3.BackColor = Color.FromArgb(52, 73, 94);
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.UseVisualStyleBackColor = false;
            button3.Font = new Font("Segoe UI", 10F);
            button3.TextAlign = ContentAlignment.MiddleCenter;

            dgvbuscar.BackgroundColor = Color.White;
            button4.BackColor = Color.FromArgb(110, 120, 130);
            button4.ForeColor = Color.White;
            button4.FlatStyle = FlatStyle.Flat;
            button4.UseVisualStyleBackColor = false;
            button4.Font = new Font("Segoe UI", 10F);
            button4.TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.Cursor = Cursors.Hand;
            label1.AutoSize = false;
            dgvbuscar.BorderStyle = BorderStyle.FixedSingle;
            dgvbuscar.GridColor = Color.FromArgb(190, 200, 210);
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox txtID;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button button1;
        private Button button2;
        private Button button3;
        private DataGridView dgvbuscar;
        private Button button4;
        private ComboBox comboBox1;
        private Label lblContrasena;
        private Label lblConfirmarContrasena;
        private TextBox txtContrasena;
        private TextBox txtConfirmarContrasena;
        private Label label6;
    }
}