using ProyectoP5.Entidades;
using ProyectoP5.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoP5.Presentacion
{
    public partial class FrmReportes : Form
    {
        private readonly ReporteServicio servicio;

        public FrmReportes()
        {
            InitializeComponent();
            servicio = new ReporteServicio();

            dtpInicio.Value = DateTime.Today.AddDays(-30);
            dtpFin.Value = DateTime.Today;

            btnGenerar.Click += BtnGenerar_Click;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            FrmMenuPrincipal menu = Application.OpenForms.OfType<FrmMenuPrincipal>().LastOrDefault();
            if (menu == null)
                menu = new FrmMenuPrincipal();
            menu.Show();
            this.Close();
        }

        /// <summary>
        /// Generar Reporte al Presionar Botón.
        /// </summary>
        private void BtnGenerar_Click(object? sender, EventArgs e)
        {
            try
            {
                Reportes reporte = servicio.GenerarReporteVentas(
                    dtpInicio.Value,
                    dtpFin.Value);

                MostrarReporte(reporte);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el reporte.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Mostrar Resultados del Reporte.
        /// </summary>
        private void MostrarReporte(Reportes reporte)
        {
            dgvVentas.Rows.Clear();

            foreach (var venta in reporte.Ventas)
            {
                dgvVentas.Rows.Add(
                    venta.Id,
                    venta.Fecha,
                    venta.ClienteId,
                    venta.Cliente,
                    venta.Total);
            }

            lblCantidadVentas.Text =
                $"Cantidad de ventas: {reporte.CantidadVentas}";

            lblTotalVentas.Text =
                $"Total vendido: ₡{reporte.TotalVentas:N2}";

            lblUnidadesVendidas.Text =
                $"Unidades vendidas: " +
                $"{reporte.TotalProductosVendidos}";
        }

        private void pnlFiltros_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
