
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ProyectoP5.Entidades;
using ProyectoP5.Negocio;

namespace ProyectoP5
{
    /// <summary>
    /// Formulario para consultar el historial de ventas
    /// y los productos vendidos.
    /// </summary>
    public partial class FrmHistorialVentas : Form
    {
        private readonly VentaHistorialServicio servicio;

        public FrmHistorialVentas()
        {
            InitializeComponent();

            servicio = new VentaHistorialServicio();

            dtpInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFin.Value = DateTime.Today;
            btnBuscar.Click += (s, e) => CargarHistorial();
            dgvVentas.SelectionChanged +=
                            (s, e) => CargarDetalleSeleccionado();

            Shown += (s, e) => CargarHistorial();
        }

/// <summary>
        /// Busca ventas dentro del período indicado.
        /// </summary>
        private void CargarHistorial()
        {
            try
            {
                btnBuscar.Enabled = false;

                var ventas = servicio.ConsultarVentas(
                    dtpInicio.Value,
                    dtpFin.Value);

                // Evita ejecutar una consulta de detalle
                // mientras se reemplazan las filas.
                dgvVentas.SelectionChanged -=
                    DgvVentas_SelectionChanged;

                dgvVentas.DataSource = null;

                dgvDetalle.DataSource = null;

                dgvVentas.DataSource = ventas;

                ConfigurarTablaVentas();

                lblCantidad.Text =
                    $"Ventas encontradas: {ventas.Count}";

                lblTotalVentas.Text =
                    $"Total del período: ₡{ventas.Sum(v => v.Total):N2}";

                if (ventas.Count > 0)
                {
                    dgvVentas.Rows[0].Selected = true;
                    dgvVentas.CurrentCell =
                        dgvVentas.Rows[0]
                        .Cells["Id"];

                    CargarDetalleSeleccionado();
                }
                else
                {
                    lblVentaSeleccionada.Text =
                        "DETALLE DE VENTA";

                    lblTotalDetalle.Text = "TOTAL: ₡0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo consultar el historial:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                dgvVentas.SelectionChanged -=
                    DgvVentas_SelectionChanged;

                dgvVentas.SelectionChanged +=
                    DgvVentas_SelectionChanged;

                btnBuscar.Enabled = true;
            }
        }

        /// <summary>
        /// Evento de selección de una venta.
        /// </summary>
        private void DgvVentas_SelectionChanged(
            object? sender,
            EventArgs e)
        {
            CargarDetalleSeleccionado();
        }

        /// <summary>
        /// Configura las columnas del historial.
        /// </summary>
        private void ConfigurarTablaVentas()
        {
            if (dgvVentas.Columns["Id"] != null)
                dgvVentas.Columns["Id"]!.HeaderText =
                    "N.º Venta";

            if (dgvVentas.Columns["Fecha"] != null)
            {
                dgvVentas.Columns["Fecha"]!.HeaderText =
                    "Fecha";

                dgvVentas.Columns["Fecha"]!
                    .DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";
            }

            if (dgvVentas.Columns["ClienteId"] != null)
                dgvVentas.Columns["ClienteId"]!.Visible =
                    false;

            if (dgvVentas.Columns["Cliente"] != null)
                dgvVentas.Columns["Cliente"]!.HeaderText =
                    "Cliente";

            if (dgvVentas.Columns["Total"] != null)
            {
                dgvVentas.Columns["Total"]!.HeaderText =
                    "Total (₡)";

                dgvVentas.Columns["Total"]!
                    .DefaultCellStyle.Format = "N2";
            }
        }

        /// <summary>
        /// Muestra los productos de la venta seleccionada.
        /// </summary>
        private void CargarDetalleSeleccionado()
        {
            if (dgvVentas.CurrentRow?.DataBoundItem
                is not VentaHistorialItem venta)
            {
                dgvDetalle.DataSource = null;

                lblVentaSeleccionada.Text =
                    "DETALLE DE VENTA";

                lblTotalDetalle.Text =
                    "TOTAL: ₡0.00";

                return;
            }

            try
            {
                var detalles =
                    servicio.ConsultarDetalle(venta.Id);

                dgvDetalle.DataSource = null;
                dgvDetalle.DataSource = detalles;

                ConfigurarTablaDetalle();

                lblVentaSeleccionada.Text =
                    $"DETALLE DE VENTA #{venta.Id} - " +
                    venta.Cliente;

                lblTotalDetalle.Text =
                    $"TOTAL: ₡{venta.Total:N2}";
            }
            catch (Exception ex)
            {
                dgvDetalle.DataSource = null;

                lblVentaSeleccionada.Text =
                    "DETALLE DE VENTA";

                lblTotalDetalle.Text =
                    "TOTAL: ₡0.00";

                MessageBox.Show(
                    "No se pudo consultar el detalle:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas de productos vendidos.
        /// </summary>
        private void ConfigurarTablaDetalle()
        {
            string[] columnasOcultas =
            {
                "Id", "VentaId", "ProductoId"
            };

            foreach (string nombre in columnasOcultas)
            {
                if (dgvDetalle.Columns[nombre] != null)
                    dgvDetalle.Columns[nombre]!.Visible =
                        false;
            }

            if (dgvDetalle.Columns["Codigo"] != null)
                dgvDetalle.Columns["Codigo"]!.HeaderText =
                    "Código";

            if (dgvDetalle.Columns["Producto"] != null)
                dgvDetalle.Columns["Producto"]!.HeaderText =
                    "Producto";

            if (dgvDetalle.Columns["Cantidad"] != null)
                dgvDetalle.Columns["Cantidad"]!.HeaderText =
                    "Cantidad";

            if (dgvDetalle.Columns["PrecioUnitario"] != null)
            {
                dgvDetalle.Columns["PrecioUnitario"]!
                    .HeaderText = "Precio Unitario (₡)";

                dgvDetalle.Columns["PrecioUnitario"]!
                    .DefaultCellStyle.Format = "N2";
            }

            if (dgvDetalle.Columns["Subtotal"] != null)
            {
                dgvDetalle.Columns["Subtotal"]!
                    .HeaderText = "Subtotal (₡)";

                dgvDetalle.Columns["Subtotal"]!
                    .DefaultCellStyle.Format = "N2";
            }
        }

        private void FrmHistorialVentas_Load(object sender, EventArgs e)
        {

        }
    }
}
