namespace ProyectoP5
{
    partial class FrmHistorialVentas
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
            lblSubtitulo = new Label();
            lblDesde = new Label();
            dtpInicio = new DateTimePicker();
            lblHasta = new Label();
            dtpFin = new DateTimePicker();
            btnBuscar = new Button();
            lblListado = new Label();
            dgvVentas = new DataGridView();
            lblCantidad = new Label();
            lblTotalVentas = new Label();
            lblVentaSeleccionada = new Label();
            dgvDetalle = new DataGridView();
            lblTotalDetalle = new Label();
            SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();

            Text = "NexoVentas - Historial de Ventas";

            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1050, 760);
            MinimumSize = new Size(950, 740);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "HISTORIAL DE VENTAS";
            lblTitulo.Font = new Font(
                                "Segoe UI", 21, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Size = new Size(680, 45);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Consulta de ventas registradas en MySQL";
            lblSubtitulo.Location = new Point(30, 66);
            lblSubtitulo.Size = new Size(650, 28);
            lblSubtitulo.ForeColor = Color.DimGray;
            lblDesde.Name = "lblDesde";
            lblDesde.Text = "Fecha desde:";
            lblDesde.Location = new Point(30, 115);
            lblDesde.AutoSize = true;
            dtpInicio.Name = "dtpInicio";
            dtpInicio.TabIndex = 0;
            dtpInicio.Location = new Point(30, 145);
            dtpInicio.Size = new Size(240, 32);
            dtpInicio.Format = DateTimePickerFormat.Short;
            lblHasta.Name = "lblHasta";
            lblHasta.Text = "Fecha hasta:";
            lblHasta.Location = new Point(300, 115);
            lblHasta.AutoSize = true;
            dtpFin.Name = "dtpFin";
            dtpFin.TabIndex = 1;
            dtpFin.Location = new Point(300, 145);
            dtpFin.Size = new Size(240, 32);
            dtpFin.Format = DateTimePickerFormat.Short;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "BUSCAR VENTAS";
            btnBuscar.Location = new Point(575, 140);
            btnBuscar.Size = new Size(200, 42);
            btnBuscar.BackColor = Color.FromArgb(30, 110, 205);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.UseVisualStyleBackColor = false;
            lblListado.Name = "lblListado";
            lblListado.Text = "VENTAS REGISTRADAS";
            lblListado.Location = new Point(30, 215);
            lblListado.Size = new Size(450, 30);
            lblListado.Font = new Font(
                                "Segoe UI", 12, FontStyle.Bold);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.TabIndex = 3;
            dgvVentas.Location = new Point(30, 255);
            dgvVentas.Size = new Size(980, 180);
            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.MultiSelect = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.Anchor = AnchorStyles.Top |
                                     AnchorStyles.Left |
                                     AnchorStyles.Right;
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Text = "Ventas encontradas: 0";
            lblCantidad.Location = new Point(30, 450);
            lblCantidad.Size = new Size(300, 30);
            lblTotalVentas.Name = "lblTotalVentas";
            lblTotalVentas.Text = "Total del período: ₡0.00";
            lblTotalVentas.Location = new Point(640, 450);
            lblTotalVentas.Size = new Size(370, 30);
            lblTotalVentas.TextAlign = ContentAlignment.MiddleRight;
            lblTotalVentas.Font = new Font(
                                "Segoe UI", 11, FontStyle.Bold);
            lblTotalVentas.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVentaSeleccionada.Name = "lblVentaSeleccionada";
            lblVentaSeleccionada.Text = "DETALLE DE VENTA";
            lblVentaSeleccionada.Location = new Point(30, 495);
            lblVentaSeleccionada.Size = new Size(700, 30);
            lblVentaSeleccionada.Font = new Font(
                                "Segoe UI", 12, FontStyle.Bold);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.TabIndex = 4;
            dgvDetalle.Location = new Point(30, 535);
            dgvDetalle.Size = new Size(980, 150);
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.Anchor = AnchorStyles.Top |
                                     AnchorStyles.Left |
                                     AnchorStyles.Right;
            lblTotalDetalle.Name = "lblTotalDetalle";
            lblTotalDetalle.Text = "TOTAL: ₡0.00";
            lblTotalDetalle.Location = new Point(640, 700);
            lblTotalDetalle.Size = new Size(370, 35);
            lblTotalDetalle.TextAlign = ContentAlignment.MiddleRight;
            lblTotalDetalle.Font = new Font(
                                "Segoe UI", 15, FontStyle.Bold);
            lblTotalDetalle.ForeColor = Color.FromArgb(25, 90, 55);
            lblTotalDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblDesde);
            Controls.Add(dtpInicio);
            Controls.Add(lblHasta);
            Controls.Add(dtpFin);
            Controls.Add(btnBuscar);
            Controls.Add(lblListado);
            Controls.Add(dgvVentas);
            Controls.Add(lblCantidad);
            Controls.Add(lblTotalVentas);
            Controls.Add(lblVentaSeleccionada);
            Controls.Add(dgvDetalle);
            Controls.Add(lblTotalDetalle);
            Name = "FrmHistorialVentas";
            Load += FrmHistorialVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Label lblDesde = null!;
        private DateTimePicker dtpInicio = null!;
        private Label lblHasta = null!;
        private DateTimePicker dtpFin = null!;
        private Button btnBuscar = null!;
        private Label lblListado = null!;
        private DataGridView dgvVentas = null!;
        private Label lblCantidad = null!;
        private Label lblTotalVentas = null!;
        private Label lblVentaSeleccionada = null!;
        private DataGridView dgvDetalle = null!;
        private Label lblTotalDetalle = null!;
    }
}
