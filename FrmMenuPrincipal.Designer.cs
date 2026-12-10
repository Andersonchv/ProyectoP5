namespace ProyectoP5.Presentacion
{
    partial class FrmMenuPrincipal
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
            lblTitulo = new Label();
            btnProductos = new Button();
            btnVentas = new Button();
            btnUsuarios = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 

            lblTitulo.AutoSize = false;

            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";

            lblTitulo.Size = new Size(820, 48);
            lblTitulo.TabIndex = 0;

            lblTitulo.Text = "NexoVentas | MENÚ PRINCIPAL";
            // 
            // btnProductos
            // 

            btnProductos.Location = new Point(30, 130);
            btnProductos.Margin = new Padding(3, 2, 3, 2);
            btnProductos.Name = "btnProductos";

            btnProductos.Size = new Size(400, 100);
            btnProductos.TabIndex = 1;

            btnProductos.Text = "PRODUCTOS";

            btnProductos.Click += btnProductos_Click;
            // 
            // btnVentas
            // 

            btnVentas.Location = new Point(450, 130);
            btnVentas.Margin = new Padding(3, 2, 3, 2);
            btnVentas.Name = "btnVentas";

            btnVentas.Size = new Size(400, 100);
            btnVentas.TabIndex = 2;

            btnVentas.Text = "VENTAS";

            btnVentas.Click += btnVentas_Click;
            // 
            // btnUsuarios
            // 

            btnUsuarios.Location = new Point(30, 260);
            btnUsuarios.Margin = new Padding(3, 2, 3, 2);
            btnUsuarios.Name = "btnUsuarios";

            btnUsuarios.Size = new Size(400, 100);
            btnUsuarios.TabIndex = 3;

            btnUsuarios.Text = "USUARIOS";

            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // button1
            // 

            button1.Location = new Point(450, 260);
            button1.Name = "button1";

            button1.Size = new Size(400, 100);
            button1.TabIndex = 4;

            button1.Text = "REPORTES";

            button1.Click += button1_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(880, 460);
            Controls.Add(button1);
            Controls.Add(btnUsuarios);
            Controls.Add(btnVentas);
            Controls.Add(btnProductos);
            Controls.Add(lblTitulo);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmMenuPrincipal";

            StartPosition = FormStartPosition.CenterScreen;

            Text = "NexoVentas - Menú principal";

            WindowState = FormWindowState.Normal;
            Load += FrmMenuPrincipal_Load;

            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            btnProductos.BackColor = Color.FromArgb(30, 110, 205);
            btnProductos.ForeColor = Color.White;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.UseVisualStyleBackColor = false;

            btnProductos.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnProductos.TextAlign = ContentAlignment.MiddleCenter;
            btnVentas.BackColor = Color.FromArgb(30, 110, 205);
            btnVentas.ForeColor = Color.White;
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.UseVisualStyleBackColor = false;

            btnVentas.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnVentas.TextAlign = ContentAlignment.MiddleCenter;
            btnUsuarios.BackColor = Color.FromArgb(30, 110, 205);
            btnUsuarios.ForeColor = Color.White;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.UseVisualStyleBackColor = false;

            btnUsuarios.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnUsuarios.TextAlign = ContentAlignment.MiddleCenter;
            button1.BackColor = Color.FromArgb(30, 110, 205);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;

            button1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button1.TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.Cursor = Cursors.Hand;
            btnVentas.FlatAppearance.BorderSize = 0;
            btnVentas.Cursor = Cursors.Hand;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnProductos;
        private Button btnVentas;
        private Button btnUsuarios;
        private Button button1;
    }
}