namespace ProyectoP5.Presentacion
{
    partial class FrmProductos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            IblTitulo = new Label();
            panelContenido = new Panel();
            button2 = new Button();
            btnMenuPrincipal = new Button();
            btnBuscar = new Button();
            bntLimpiar = new Button();
            btnEliminar = new Button();
            bntModificar = new Button();
            btnGuardar = new Button();
            txtBuscar = new TextBox();
            dgvProductos = new DataGridView();
            grpCaracteristicas = new GroupBox();
            nudMetros = new NumericUpDown();
            txtCompatibilidad = new TextBox();
            txtConectores = new TextBox();
            lblConectores = new Label();
            lblCompatibilidad = new Label();
            lblMetros = new Label();
            chkMicrofono = new CheckBox();
            txtTipoAlimentacion = new TextBox();
            cmbTipoConexion = new ComboBox();
            lblTipoConexion = new Label();
            lblTipoAlimentacion = new Label();
            grpDatosGenerales = new GroupBox();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            cmbCategoria = new ComboBox();
            lblCategoria = new Label();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            textMarca = new TextBox();
            lblMarca = new Label();
            nudPrecio = new NumericUpDown();
            lblPrecio = new Label();
            textNombre = new TextBox();
            lblNombre = new Label();
            txtCodigo = new TextBox();
            lblCodigo = new Label();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            grpCaracteristicas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMetros).BeginInit();
            grpDatosGenerales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            SuspendLayout();
            // 
            // IblTitulo
            // 
            IblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            IblTitulo.ForeColor = Color.FromArgb(35, 55, 85);
            IblTitulo.Location = new Point(30, 8);
            IblTitulo.Margin = new Padding(6, 0, 6, 0);
            IblTitulo.Name = "IblTitulo";
            IblTitulo.Size = new Size(950, 42);
            IblTitulo.TabIndex = 0;
            IblTitulo.Text = "GESTIÓN DE PRODUCTOS";
            IblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(245, 247, 250);
            panelContenido.Controls.Add(button2);
            panelContenido.Controls.Add(btnMenuPrincipal);
            panelContenido.Controls.Add(btnBuscar);
            panelContenido.Controls.Add(bntLimpiar);
            panelContenido.Controls.Add(btnEliminar);
            panelContenido.Controls.Add(bntModificar);
            panelContenido.Controls.Add(btnGuardar);
            panelContenido.Controls.Add(txtBuscar);
            panelContenido.Controls.Add(dgvProductos);
            panelContenido.Controls.Add(grpCaracteristicas);
            panelContenido.Controls.Add(grpDatosGenerales);
            panelContenido.Location = new Point(25, 53);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(983, 1000);
            panelContenido.TabIndex = 13;
            panelContenido.Paint += panelContenido_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(30, 110, 205);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(278, 871);
            button2.Name = "button2";
            button2.Size = new Size(8, 8);
            button2.TabIndex = 19;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = false;
            // 
            // btnMenuPrincipal
            // 
            btnMenuPrincipal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMenuPrincipal.BackColor = Color.FromArgb(52, 73, 94);
            btnMenuPrincipal.Cursor = Cursors.Hand;
            btnMenuPrincipal.FlatAppearance.BorderSize = 0;
            btnMenuPrincipal.FlatStyle = FlatStyle.Flat;
            btnMenuPrincipal.Font = new Font("Segoe UI", 10F);
            btnMenuPrincipal.ForeColor = Color.White;
            btnMenuPrincipal.Location = new Point(26, 910);
            btnMenuPrincipal.Name = "btnMenuPrincipal";
            btnMenuPrincipal.Size = new Size(159, 40);
            btnMenuPrincipal.TabIndex = 18;
            btnMenuPrincipal.Text = "Volver al menú";
            btnMenuPrincipal.UseVisualStyleBackColor = false;
            btnMenuPrincipal.Click += btnMenuPrincipal_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(30, 110, 205);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 10F);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(588, 525);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 40);
            btnBuscar.TabIndex = 17;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // bntLimpiar
            // 
            bntLimpiar.BackColor = Color.FromArgb(110, 120, 130);
            bntLimpiar.Cursor = Cursors.Hand;
            bntLimpiar.FlatAppearance.BorderSize = 0;
            bntLimpiar.FlatStyle = FlatStyle.Flat;
            bntLimpiar.Font = new Font("Segoe UI", 10F);
            bntLimpiar.ForeColor = Color.White;
            bntLimpiar.Location = new Point(397, 525);
            bntLimpiar.Name = "bntLimpiar";
            bntLimpiar.Size = new Size(120, 40);
            bntLimpiar.TabIndex = 16;
            bntLimpiar.Text = "Limpiar";
            bntLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(175, 65, 65);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(271, 525);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 40);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // bntModificar
            // 
            bntModificar.BackColor = Color.FromArgb(30, 110, 205);
            bntModificar.Cursor = Cursors.Hand;
            bntModificar.FlatAppearance.BorderSize = 0;
            bntModificar.FlatStyle = FlatStyle.Flat;
            bntModificar.Font = new Font("Segoe UI", 10F);
            bntModificar.ForeColor = Color.White;
            bntModificar.Location = new Point(145, 525);
            bntModificar.Name = "bntModificar";
            bntModificar.Size = new Size(120, 40);
            bntModificar.TabIndex = 14;
            bntModificar.Text = "Modificar";
            bntModificar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(30, 135, 75);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(21, 525);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(118, 40);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(714, 522);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(244, 25);
            txtBuscar.TabIndex = 12;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvProductos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 55, 85);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.ColumnHeadersHeight = 38;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(45, 45, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.GridColor = Color.FromArgb(190, 200, 210);
            dgvProductos.Location = new Point(21, 590);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.RowTemplate.Height = 30;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(937, 300);
            dgvProductos.TabIndex = 8;
            // 
            // grpCaracteristicas
            // 
            grpCaracteristicas.Anchor = AnchorStyles.Top;
            grpCaracteristicas.BackColor = Color.White;
            grpCaracteristicas.Controls.Add(nudMetros);
            grpCaracteristicas.Controls.Add(txtCompatibilidad);
            grpCaracteristicas.Controls.Add(txtConectores);
            grpCaracteristicas.Controls.Add(lblConectores);
            grpCaracteristicas.Controls.Add(lblCompatibilidad);
            grpCaracteristicas.Controls.Add(lblMetros);
            grpCaracteristicas.Controls.Add(chkMicrofono);
            grpCaracteristicas.Controls.Add(txtTipoAlimentacion);
            grpCaracteristicas.Controls.Add(cmbTipoConexion);
            grpCaracteristicas.Controls.Add(lblTipoConexion);
            grpCaracteristicas.Controls.Add(lblTipoAlimentacion);
            grpCaracteristicas.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            grpCaracteristicas.ForeColor = Color.Black;
            grpCaracteristicas.Location = new Point(21, 341);
            grpCaracteristicas.Name = "grpCaracteristicas";
            grpCaracteristicas.Size = new Size(937, 175);
            grpCaracteristicas.TabIndex = 3;
            grpCaracteristicas.TabStop = false;
            grpCaracteristicas.Text = "Características específicas";
            // 
            // nudMetros
            // 
            nudMetros.BackColor = Color.White;
            nudMetros.DecimalPlaces = 2;
            nudMetros.Location = new Point(639, 86);
            nudMetros.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudMetros.Name = "nudMetros";
            nudMetros.Size = new Size(222, 26);
            nudMetros.TabIndex = 10;
            // 
            // txtCompatibilidad
            // 
            txtCompatibilidad.BackColor = Color.White;
            txtCompatibilidad.Location = new Point(709, 129);
            txtCompatibilidad.Name = "txtCompatibilidad";
            txtCompatibilidad.Size = new Size(152, 26);
            txtCompatibilidad.TabIndex = 9;
            // 
            // txtConectores
            // 
            txtConectores.BackColor = Color.White;
            txtConectores.Location = new Point(130, 86);
            txtConectores.Name = "txtConectores";
            txtConectores.Size = new Size(295, 26);
            txtConectores.TabIndex = 5;
            // 
            // lblConectores
            // 
            lblConectores.AutoSize = true;
            lblConectores.Location = new Point(21, 98);
            lblConectores.Name = "lblConectores";
            lblConectores.Size = new Size(88, 19);
            lblConectores.TabIndex = 0;
            lblConectores.Text = "Conectores:";
            // 
            // lblCompatibilidad
            // 
            lblCompatibilidad.AutoSize = true;
            lblCompatibilidad.Location = new Point(562, 141);
            lblCompatibilidad.Name = "lblCompatibilidad";
            lblCompatibilidad.Size = new Size(117, 19);
            lblCompatibilidad.TabIndex = 8;
            lblCompatibilidad.Text = "Compatibilidad:";
            // 
            // lblMetros
            // 
            lblMetros.AutoSize = true;
            lblMetros.Location = new Point(561, 98);
            lblMetros.Name = "lblMetros";
            lblMetros.Size = new Size(60, 19);
            lblMetros.TabIndex = 3;
            lblMetros.Text = "Metros:";
            // 
            // chkMicrofono
            // 
            chkMicrofono.AutoSize = true;
            chkMicrofono.Location = new Point(562, 43);
            chkMicrofono.Name = "chkMicrofono";
            chkMicrofono.Size = new Size(138, 23);
            chkMicrofono.TabIndex = 2;
            chkMicrofono.Text = "Tiene micrófono";
            chkMicrofono.UseVisualStyleBackColor = true;
            // 
            // txtTipoAlimentacion
            // 
            txtTipoAlimentacion.BackColor = Color.White;
            txtTipoAlimentacion.Location = new Point(214, 129);
            txtTipoAlimentacion.Name = "txtTipoAlimentacion";
            txtTipoAlimentacion.Size = new Size(211, 26);
            txtTipoAlimentacion.TabIndex = 7;
            // 
            // cmbTipoConexion
            // 
            cmbTipoConexion.BackColor = Color.White;
            cmbTipoConexion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoConexion.FormattingEnabled = true;
            cmbTipoConexion.Location = new Point(179, 39);
            cmbTipoConexion.Name = "cmbTipoConexion";
            cmbTipoConexion.Size = new Size(245, 27);
            cmbTipoConexion.TabIndex = 1;
            // 
            // lblTipoConexion
            // 
            lblTipoConexion.AutoSize = true;
            lblTipoConexion.Location = new Point(21, 47);
            lblTipoConexion.Name = "lblTipoConexion";
            lblTipoConexion.Size = new Size(129, 19);
            lblTipoConexion.TabIndex = 0;
            lblTipoConexion.Text = "Tipo de conexion:";
            // 
            // lblTipoAlimentacion
            // 
            lblTipoAlimentacion.AutoSize = true;
            lblTipoAlimentacion.Location = new Point(21, 141);
            lblTipoAlimentacion.Name = "lblTipoAlimentacion";
            lblTipoAlimentacion.Size = new Size(156, 19);
            lblTipoAlimentacion.TabIndex = 6;
            lblTipoAlimentacion.Text = "Tipo de Alimentación:";
            // 
            // grpDatosGenerales
            // 
            grpDatosGenerales.Anchor = AnchorStyles.Top;
            grpDatosGenerales.AutoSize = true;
            grpDatosGenerales.BackColor = Color.White;
            grpDatosGenerales.Controls.Add(txtDescripcion);
            grpDatosGenerales.Controls.Add(lblDescripcion);
            grpDatosGenerales.Controls.Add(cmbCategoria);
            grpDatosGenerales.Controls.Add(lblCategoria);
            grpDatosGenerales.Controls.Add(nudStock);
            grpDatosGenerales.Controls.Add(lblStock);
            grpDatosGenerales.Controls.Add(textMarca);
            grpDatosGenerales.Controls.Add(lblMarca);
            grpDatosGenerales.Controls.Add(nudPrecio);
            grpDatosGenerales.Controls.Add(lblPrecio);
            grpDatosGenerales.Controls.Add(textNombre);
            grpDatosGenerales.Controls.Add(lblNombre);
            grpDatosGenerales.Controls.Add(txtCodigo);
            grpDatosGenerales.Controls.Add(lblCodigo);
            grpDatosGenerales.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDatosGenerales.ForeColor = Color.Black;
            grpDatosGenerales.Location = new Point(21, 15);
            grpDatosGenerales.Name = "grpDatosGenerales";
            grpDatosGenerales.Size = new Size(937, 300);
            grpDatosGenerales.TabIndex = 2;
            grpDatosGenerales.TabStop = false;
            grpDatosGenerales.Text = "Información general del producto";
            // 
            // txtDescripcion
            // 
            txtDescripcion.BackColor = Color.White;
            txtDescripcion.Location = new Point(124, 202);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(789, 60);
            txtDescripcion.TabIndex = 13;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Location = new Point(6, 207);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(112, 25);
            lblDescripcion.TabIndex = 12;
            lblDescripcion.Text = "Descripcion:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.BackColor = Color.White;
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(672, 147);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(241, 27);
            cmbCategoria.TabIndex = 11;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Cursor = Cursors.SizeAll;
            lblCategoria.Location = new Point(573, 158);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(79, 19);
            lblCategoria.TabIndex = 10;
            lblCategoria.Text = "Categoria:";
            // 
            // nudStock
            // 
            nudStock.BackColor = Color.White;
            nudStock.Cursor = Cursors.SizeAll;
            nudStock.Location = new Point(93, 147);
            nudStock.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(247, 26);
            nudStock.TabIndex = 9;
            nudStock.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            lblStock.Location = new Point(6, 158);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(82, 25);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock:";
            // 
            // textMarca
            // 
            textMarca.BackColor = Color.White;
            textMarca.Location = new Point(672, 101);
            textMarca.Name = "textMarca";
            textMarca.Size = new Size(241, 26);
            textMarca.TabIndex = 7;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Cursor = Cursors.SizeAll;
            lblMarca.Location = new Point(573, 108);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(55, 19);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca:";
            // 
            // nudPrecio
            // 
            nudPrecio.BackColor = Color.White;
            nudPrecio.Cursor = Cursors.SizeAll;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(93, 101);
            nudPrecio.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(247, 26);
            nudPrecio.TabIndex = 5;
            nudPrecio.ThousandsSeparator = true;
            // 
            // lblPrecio
            // 
            lblPrecio.Location = new Point(5, 108);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(82, 25);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio:";
            // 
            // textNombre
            // 
            textNombre.BackColor = Color.White;
            textNombre.Location = new Point(672, 49);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(241, 26);
            textNombre.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Cursor = Cursors.SizeAll;
            lblNombre.Location = new Point(573, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(69, 19);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.White;
            txtCodigo.Enabled = false;
            txtCodigo.Location = new Point(93, 51);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.ReadOnly = true;
            txtCodigo.Size = new Size(247, 26);
            txtCodigo.TabIndex = 1;
            // 
            // lblCodigo
            // 
            lblCodigo.Location = new Point(5, 56);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(82, 25);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // FrmProductos
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1084, 1053);
            Controls.Add(panelContenido);
            Controls.Add(IblTitulo);
            Font = new Font("Segoe UI", 10F);
            Location = new Point(41, 63);
            Margin = new Padding(6);
            MinimumSize = new Size(1100, 1030);
            Name = "FrmProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - Gestión de Productos";
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            grpCaracteristicas.ResumeLayout(false);
            grpCaracteristicas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMetros).EndInit();
            grpDatosGenerales.ResumeLayout(false);
            grpDatosGenerales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label IblTitulo;
        private Panel panelContenido;
        private TextBox txtBuscar;
        private DataGridView dgvProductos;
        private GroupBox grpCaracteristicas;
        private NumericUpDown nudMetros;
        private TextBox txtCompatibilidad;
        private Label lblCompatibilidad;
        private TextBox txtTipoAlimentacion;
        private Label lblTipoAlimentacion;
        private TextBox txtConectores;
        private Label lblConectores;
        private Label lblMetros;
        private CheckBox chkMicrofono;
        private ComboBox cmbTipoConexion;
        private Label lblTipoConexion;
        private GroupBox grpDatosGenerales;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private ComboBox cmbCategoria;
        private Label lblCategoria;
        private NumericUpDown nudStock;
        private Label lblStock;
        private TextBox textMarca;
        private Label lblMarca;
        private NumericUpDown nudPrecio;
        private Label lblPrecio;
	    private TextBox textNombre;
        private Label lblNombre;
	    private TextBox txtCodigo;
        private Label lblCodigo;
        private Button btnBuscar;
        private Button bntLimpiar;
        private Button btnEliminar;
        private Button bntModificar;
        private Button btnGuardar;
        private Button button2;
        private Button btnMenuPrincipal;
    }
}