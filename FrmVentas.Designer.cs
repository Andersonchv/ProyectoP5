namespace ProyectoP5
{
    partial class FrmVentas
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
            lblFecha = new Label();
            lblCliente = new Label();
            cboClientes = new ComboBox();
            btnActualizar = new Button();
            lblProducto = new Label();
            cboProductos = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            lblPrecio = new Label();
            lblStock = new Label();
            lblDetalle = new Label();
            dgvDetalles = new DataGridView();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblTotal = new Label();
            btnMenuPrincipal = new Button();
            lblEstado = new Label();
            btnRegistrar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(650, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REGISTRO DE VENTAS";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblFecha
            // 
            lblFecha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFecha.Location = new Point(745, 35);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(220, 30);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            lblFecha.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 95);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(54, 19);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente:";
            // 
            // cboClientes
            // 
            cboClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClientes.Location = new Point(30, 125);
            cboClientes.Name = "cboClientes";
            cboClientes.Size = new Size(500, 25);
            cboClientes.TabIndex = 0;
            cboClientes.SelectedIndexChanged += cboClientes_SelectedIndexChanged;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.BackColor = Color.FromArgb(70, 85, 105);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(750, 120);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(215, 42);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar productos";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(30, 195);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(68, 19);
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto:";
            // 
            // cboProductos
            // 
            cboProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProductos.Location = new Point(30, 225);
            cboProductos.Name = "cboProductos";
            cboProductos.Size = new Size(550, 25);
            cboProductos.TabIndex = 2;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(610, 195);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(67, 19);
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(610, 225);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(110, 25);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAgregar.BackColor = Color.FromArgb(30, 110, 205);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(745, 220);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(220, 42);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar producto";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // lblPrecio
            // 
            lblPrecio.ForeColor = Color.FromArgb(50, 70, 90);
            lblPrecio.Location = new Point(30, 275);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(260, 30);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio: ₡0.00";
            // 
            // lblStock
            // 
            lblStock.ForeColor = Color.FromArgb(50, 70, 90);
            lblStock.Location = new Point(310, 275);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(300, 30);
            lblStock.TabIndex = 6;
            lblStock.Text = "Stock disponible: 0";
            // 
            // lblDetalle
            // 
            lblDetalle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetalle.Location = new Point(30, 325);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(450, 30);
            lblDetalle.TabIndex = 7;
            lblDetalle.Text = "PRODUCTOS DE LA VENTA";
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AllowUserToResizeRows = false;
            dgvDetalles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.Location = new Point(30, 365);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(935, 205);
            dgvDetalles.TabIndex = 5;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(175, 65, 65);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(30, 590);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(200, 40);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Quitar seleccionado";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(110, 120, 130);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(245, 590);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(160, 40);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar venta";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(25, 90, 55);
            lblTotal.Location = new Point(600, 590);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(365, 45);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "TOTAL: ₡0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnMenuPrincipal
            // 
            btnMenuPrincipal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMenuPrincipal.BackColor = Color.FromArgb(52, 73, 94);
            btnMenuPrincipal.Cursor = Cursors.Hand;
            btnMenuPrincipal.FlatAppearance.BorderSize = 0;
            btnMenuPrincipal.FlatStyle = FlatStyle.Flat;
            btnMenuPrincipal.ForeColor = Color.White;
            btnMenuPrincipal.Location = new Point(30, 650);
            btnMenuPrincipal.Name = "btnMenuPrincipal";
            btnMenuPrincipal.Size = new Size(200, 35);
            btnMenuPrincipal.TabIndex = 8;
            btnMenuPrincipal.Text = "Volver al menú";
            btnMenuPrincipal.UseVisualStyleBackColor = false;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(190, 700);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(500, 30);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Listo para registrar ventas.";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRegistrar.BackColor = Color.FromArgb(30, 135, 75);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(700, 650);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(265, 45);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "REGISTRAR VENTA";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // FrmVentas
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1000, 735);
            Controls.Add(lblTitulo);
            Controls.Add(lblFecha);
            Controls.Add(lblCliente);
            Controls.Add(cboClientes);
            Controls.Add(btnActualizar);
            Controls.Add(lblProducto);
            Controls.Add(cboProductos);
            Controls.Add(lblCantidad);
            Controls.Add(nudCantidad);
            Controls.Add(btnAgregar);
            Controls.Add(lblPrecio);
            Controls.Add(lblStock);
            Controls.Add(lblDetalle);
            Controls.Add(dgvDetalles);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblTotal);
            Controls.Add(lblEstado);
            Controls.Add(btnRegistrar);
            Controls.Add(btnMenuPrincipal);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 770);
            Name = "FrmVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - Módulo de Ventas";
            Load += FrmVentas_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo = null!;
        private Label lblFecha = null!;
        private Label lblCliente = null!;
        private ComboBox cboClientes = null!;
        private Button btnActualizar = null!;
        private Label lblProducto = null!;
        private ComboBox cboProductos = null!;
        private Label lblCantidad = null!;
        private NumericUpDown nudCantidad = null!;
        private Button btnAgregar = null!;
        private Label lblPrecio = null!;
        private Label lblStock = null!;
        private Label lblDetalle = null!;
        private DataGridView dgvDetalles = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private Label lblTotal = null!;
        private Button btnMenuPrincipal = null!;
        private Label lblEstado = null!;
        private Button btnRegistrar = null!;
    }
}
