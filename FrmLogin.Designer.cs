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

            ClientSize = new Size(480, 380);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";

            Text = "NexoVentas - Inicio de sesión";
            lblTitulo.Name = "lblTitulo";

            lblTitulo.Text = "NexoVentas";

            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);

            lblTitulo.Location = new Point(30, 20);

            lblTitulo.Size = new Size(420, 50);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario:";

            lblUsuario.Location = new Point(30, 120);
            lblUsuario.AutoSize = true;
            txtUsuario.Name = "txtUsuario";

            txtUsuario.Location = new Point(30, 145);

            txtUsuario.Size = new Size(420, 30);
            txtUsuario.TabIndex = 0;
            lblClave.Name = "lblClave";
            lblClave.Text = "Clave:";

            lblClave.Location = new Point(30, 205);
            lblClave.AutoSize = true;
            txtClave.Name = "txtClave";

            txtClave.Location = new Point(30, 230);

            txtClave.Size = new Size(420, 30);
            txtClave.UseSystemPasswordChar = true;
            txtClave.TabIndex = 1;
            btnIngresar.Name = "btnIngresar";

            btnIngresar.Text = "INGRESAR";

            btnIngresar.Location = new Point(240, 310);

            btnIngresar.Size = new Size(210, 42);

            btnIngresar.BackColor = Color.FromArgb(30, 135, 75);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.TabIndex = 2;
            btnIngresar.Click += btnIngresar_Click;
            btnCancelar.Name = "btnCancelar";

            btnCancelar.Text = "Cancelar";

            btnCancelar.Location = new Point(30, 310);

            btnCancelar.Size = new Size(190, 42);
            btnCancelar.BackColor = Color.FromArgb(70, 85, 105);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.TabIndex = 3;
            AcceptButton = btnIngresar;
            CancelButton = btnCancelar;
            lblAcceso.Name = "lblAcceso";
            lblAcceso.Text = "INICIO DE SESIÓN | Acceso administrativo";
            lblAcceso.Location = new Point(30, 75);
            lblAcceso.Size = new Size(420, 25);
            lblAcceso.ForeColor = Color.FromArgb(70, 85, 105);
            Controls.Add(lblAcceso);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnIngresar);
            Controls.Add(btnCancelar);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            lblTitulo.AutoSize = false;
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblUsuario.Size = new Size(420, 25);
            lblClave.Size = new Size(420, 25);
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
