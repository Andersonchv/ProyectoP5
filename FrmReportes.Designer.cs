namespace ProyectoP5.Presentacion
{
    partial class FrmReportes
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            pnlFiltros = new Panel();
            lblInicio = new Label();
            dtpInicio = new DateTimePicker();
            lblFin = new Label();
            dtpFin = new DateTimePicker();
            btnGenerar = new Button();
            btnAtras = new Button();
            pnlResumen = new Panel();
            lblCantidadVentas = new Label();
            lblTotalVentas = new Label();
            lblUnidadesVendidas = new Label();
            dgvVentas = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colClienteId = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            pnlFiltros.SuspendLayout();
            pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            lblTitulo.Location = new Point(30, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(650, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REPORTES DE VENTAS";
            // 
            // pnlFiltros
            // 
            pnlFiltros.BackColor = Color.FromArgb(245, 247, 250);
            pnlFiltros.Controls.Add(lblTitulo);
            pnlFiltros.Controls.Add(lblInicio);
            pnlFiltros.Controls.Add(dtpInicio);
            pnlFiltros.Controls.Add(lblFin);
            pnlFiltros.Controls.Add(dtpFin);
            pnlFiltros.Controls.Add(btnGenerar);
            pnlFiltros.Controls.Add(btnAtras);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Padding = new Padding(15);
            pnlFiltros.Size = new Size(1050, 145);
            pnlFiltros.TabIndex = 6;
            pnlFiltros.Paint += pnlFiltros_Paint;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(30, 72);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(82, 19);
            lblInicio.TabIndex = 1;
            lblInicio.Text = "Fecha inicio:";
            // 
            // dtpInicio
            // 
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Location = new Point(30, 96);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(150, 25);
            dtpInicio.TabIndex = 0;
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(205, 72);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(66, 19);
            lblFin.TabIndex = 2;
            lblFin.Text = "Fecha fin:";
            // 
            // dtpFin
            // 
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Location = new Point(205, 96);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(150, 25);
            dtpFin.TabIndex = 1;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(30, 110, 205);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(385, 92);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(160, 35);
            btnGenerar.TabIndex = 2;
            btnGenerar.Text = "Generar reporte";
            btnGenerar.UseVisualStyleBackColor = false;
            // 
            // btnAtras
            // 
            btnAtras.BackColor = Color.FromArgb(52, 73, 94);
            btnAtras.Cursor = Cursors.Hand;
            btnAtras.FlatAppearance.BorderSize = 0;
            btnAtras.FlatStyle = FlatStyle.Flat;
            btnAtras.ForeColor = Color.White;
            btnAtras.Location = new Point(565, 92);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(165, 35);
            btnAtras.TabIndex = 3;
            btnAtras.Text = "Volver al menú";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(245, 247, 250);
            pnlResumen.Controls.Add(lblCantidadVentas);
            pnlResumen.Controls.Add(lblTotalVentas);
            pnlResumen.Controls.Add(lblUnidadesVendidas);
            pnlResumen.Dock = DockStyle.Top;
            pnlResumen.Location = new Point(0, 145);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Padding = new Padding(15);
            pnlResumen.Size = new Size(1050, 110);
            pnlResumen.TabIndex = 5;
            // 
            // lblCantidadVentas
            // 
            lblCantidadVentas.AutoSize = true;
            lblCantidadVentas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCantidadVentas.Location = new Point(20, 25);
            lblCantidadVentas.Name = "lblCantidadVentas";
            lblCantidadVentas.Size = new Size(173, 21);
            lblCantidadVentas.TabIndex = 0;
            lblCantidadVentas.Text = "Cantidad de ventas: 0";
            // 
            // lblTotalVentas
            // 
            lblTotalVentas.AutoSize = true;
            lblTotalVentas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalVentas.Location = new Point(350, 25);
            lblTotalVentas.Name = "lblTotalVentas";
            lblTotalVentas.Size = new Size(163, 21);
            lblTotalVentas.TabIndex = 1;
            lblTotalVentas.Text = "Total vendido: ₡0.00";
            // 
            // lblUnidadesVendidas
            // 
            lblUnidadesVendidas.AutoSize = true;
            lblUnidadesVendidas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUnidadesVendidas.Location = new Point(700, 25);
            lblUnidadesVendidas.Name = "lblUnidadesVendidas";
            lblUnidadesVendidas.Size = new Size(172, 21);
            lblUnidadesVendidas.TabIndex = 2;
            lblUnidadesVendidas.Text = "Unidades vendidas: 0";
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.Columns.AddRange(new DataGridViewColumn[] { colId, colFecha, colClienteId, colCliente, colTotal });
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.Location = new Point(0, 255);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(1050, 445);
            dgvVentas.TabIndex = 4;
            // 
            // colId
            // 
            colId.HeaderText = "N.º Venta";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colClienteId
            // 
            colClienteId.HeaderText = "ID Cliente";
            colClienteId.Name = "colClienteId";
            colClienteId.ReadOnly = true;
            // 
            // colCliente
            // 
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            // 
            // colTotal
            // 
            dataGridViewCellStyle1.Format = "₡ #,##0.00";
            colTotal.DefaultCellStyle = dataGridViewCellStyle1;
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // FrmReportes
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1050, 700);
            Controls.Add(dgvVentas);
            Controls.Add(pnlResumen);
            Controls.Add(pnlFiltros);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - Reportes de Ventas";
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
        }

        private Label lblTitulo = null!;
        private Panel pnlFiltros = null!;
        private Label lblInicio = null!;
        private DateTimePicker dtpInicio = null!;
        private Label lblFin = null!;
        private DateTimePicker dtpFin = null!;
        private Button btnGenerar = null!;
        private Button btnAtras = null!;
        private Panel pnlResumen = null!;
        private Label lblCantidadVentas = null!;
        private Label lblTotalVentas = null!;
        private Label lblUnidadesVendidas = null!;
        private DataGridView dgvVentas = null!;
        private DataGridViewTextBoxColumn colId = null!;
        private DataGridViewTextBoxColumn colFecha = null!;
        private DataGridViewTextBoxColumn colClienteId = null!;
        private DataGridViewTextBoxColumn colCliente = null!;
        private DataGridViewTextBoxColumn colTotal = null!;
    }
}
