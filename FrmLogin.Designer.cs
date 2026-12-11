namespace ProyectoP5.Presentacion
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblAcceso = new Label();
            lblUsuario = new Label();
            lblClave = new Label();
            txtUsuario = new TextBox();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(420, 50);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "NexoVentas";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAcceso
            // 
            lblAcceso.ForeColor = Color.FromArgb(70, 85, 105);
            lblAcceso.Location = new Point(30, 75);
            lblAcceso.Name = "lblAcceso";
            lblAcceso.Size = new Size(420, 25);
            lblAcceso.TabIndex = 0;
            lblAcceso.Text = "INICIO DE SESIÓN | Acceso administrativo";
            lblAcceso.Click += lblAcceso_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(30, 120);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(59, 19);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario:";
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(30, 205);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(45, 19);
            lblClave.TabIndex = 3;
            lblClave.Text = "Clave:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(30, 145);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(420, 25);
            txtUsuario.TabIndex = 0;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(30, 230);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(420, 25);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(30, 135, 75);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(240, 310);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(210, 42);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(70, 85, 105);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(30, 310);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(190, 42);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FrmLogin
            // 
            AcceptButton = btnIngresar;
            BackColor = Color.FromArgb(245, 247, 250);
            CancelButton = btnCancelar;
            ClientSize = new Size(480, 380);
            Controls.Add(lblAcceso);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnIngresar);
            Controls.Add(btnCancelar);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - Inicio de sesión";
            Load += FrmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitulo;
        private Label lblAcceso;
        private Label lblUsuario;
        private Label lblClave;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnCancelar;
    }
}
