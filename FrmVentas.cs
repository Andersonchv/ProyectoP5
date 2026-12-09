
using ProyectoP5.Entidades;
using ProyectoP5.Negocio;
using ProyectoP5.Presentacion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoP5
{
    /// <summary>
    /// Formulario principal del módulo de Ventas.
    /// Permite seleccionar clientes, agregar productos
    /// y registrar ventas en MySQL.
    /// </summary>
    public partial class FrmVentas : Form
    {
        private readonly VentaServicio servicio;
        private readonly List<DetalleVenta> carrito;

        private bool registrandoVenta = false;

        public FrmVentas()
        {
            InitializeComponent();

            servicio = new VentaServicio();
            carrito = new List<DetalleVenta>();

            lblFecha.Text = "Fecha: " +
                                   DateTime.Now.ToString("dd/MM/yyyy");
            ActualizarTabla();
            btnActualizar.Click +=
                            (s, e) => ActualizarDatosManual();
            cboProductos.SelectedIndexChanged +=
                            (s, e) => ActualizarInformacionProducto();
            btnAgregar.Click +=
                            (s, e) => AgregarProducto();
            btnEliminar.Click +=
                            (s, e) => QuitarProducto();
            btnLimpiar.Click +=
                            (s, e) => LimpiarVenta();
            btnMenuPrincipal.Click += (s, e) =>
                        {
                            FrmMenuPrincipal menu = new FrmMenuPrincipal();
                            menu.Show();
                            this.Close();
                        };
            btnRegistrar.Click +=
                            (s, e) => RegistrarVenta();

            Shown += (s, e) => CargarDatos();
        }

        /// <summary>
        /// Carga clientes y productos desde MySQL.
        /// </summary>
        private bool CargarDatos()
        {
            try
            {
                int clienteAnterior =
                    (cboClientes.SelectedItem
                    as VentaClienteOpcion)?.Id ?? 0;

                int productoAnterior =
                    (cboProductos.SelectedItem
                    as VentaProductoOpcion)?.Id ?? 0;

                // Consultar primero. Si falla MySQL,
                // conservamos las opciones anteriores.
                var clientes = servicio.ObtenerClientes();
                var productos = servicio.ObtenerProductos();

                cboClientes.DataSource = null;
                cboProductos.DataSource = null;

                cboClientes.DataSource = clientes;
                cboProductos.DataSource = productos;

                var cliente = clientes.FirstOrDefault(
                    c => c.Id == clienteAnterior);

                if (cliente != null)
                {
                    cboClientes.SelectedItem = cliente;
                }

                var producto = productos.FirstOrDefault(
                    p => p.Id == productoAnterior);

                if (producto != null)
                {
                    cboProductos.SelectedItem = producto;
                }

                ActualizarInformacionProducto();

                lblEstado.Text =
                    "Información actualizada correctamente.";

                return true;
            }
            catch (Exception ex)
            {
                lblEstado.Text =
                    "No se pudo actualizar la información.";

                MessageBox.Show(
                    "Error al consultar MySQL:\n" +
                    ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        /// <summary>
        /// Solicita confirmación antes de actualizar
        /// si hay productos en el carrito.
        /// </summary>
        private void ActualizarDatosManual()
        {
            if (registrandoVenta)
                return;

            if (carrito.Count > 0)
            {
                var respuesta = MessageBox.Show(
                    "Al actualizar los productos se limpiará " +
                    "la venta que está preparando.\n" +
                    "¿Desea continuar?",
                    "Confirmar actualización",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;
            }

            if (CargarDatos())
            {
                carrito.Clear();
                ActualizarTabla();
            }
        }

        /// <summary>
        /// Muestra precio y stock disponible.
        /// </summary>
        private void ActualizarInformacionProducto()
        {
            if (cboProductos.SelectedItem
                is VentaProductoOpcion producto)
            {
                int agregado = carrito
                    .Where(p => p.ProductoId == producto.Id)
                    .Sum(p => p.Cantidad);

                int disponible = Math.Max(
                    0, producto.Stock - agregado);

                lblPrecio.Text =
                    $"Precio: ₡{producto.Precio:N2}";

                lblStock.Text =
                    $"Stock disponible: {disponible}";
            }
            else
            {
                lblPrecio.Text = "Precio: ₡0.00";
                lblStock.Text = "Stock disponible: 0";
            }
        }

        /// <summary>
        /// Agrega un producto al carrito.
        /// </summary>
        private void AgregarProducto()
        {
            if (registrandoVenta)
                return;

            if (cboProductos.SelectedItem
                is not VentaProductoOpcion producto)
            {
                MessageBox.Show(
                    "Seleccione un producto válido.");
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            var existente = carrito.FirstOrDefault(
                p => p.ProductoId == producto.Id);

            int agregado = existente?.Cantidad ?? 0;

            int disponible = Math.Max(
                0, producto.Stock - agregado);

            if (cantidad > disponible)
            {
                MessageBox.Show(
                    $"No hay suficientes unidades de " +
                    $"{producto.Nombre}.\n" +
                    $"Disponibles: {disponible}",
                    "Inventario insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio
                });
            }

            ActualizarTabla();

            nudCantidad.Value = 1;

            lblEstado.Text =
                "Producto agregado correctamente.";
        }

        /// <summary>
        /// Actualiza el listado y el total de la venta.
        /// </summary>
        private void ActualizarTabla()
        {
            dgvDetalles.DataSource = null;

            dgvDetalles.DataSource = carrito.Select(p => new
            {
                p.ProductoId,
                Producto = p.NombreProducto,
                p.Cantidad,
                Precio = p.PrecioUnitario,
                p.Subtotal
            }).ToList();

            if (dgvDetalles.Columns["ProductoId"] != null)
            {
                dgvDetalles.Columns["ProductoId"]!
                    .Visible = false;
            }

            if (dgvDetalles.Columns["Precio"] != null)
            {
                dgvDetalles.Columns["Precio"]!
                    .DefaultCellStyle.Format = "N2";
            }

            if (dgvDetalles.Columns["Subtotal"] != null)
            {
                dgvDetalles.Columns["Subtotal"]!
                    .DefaultCellStyle.Format = "N2";
            }

            decimal total = carrito.Sum(p => p.Subtotal);

            lblTotal.Text = $"TOTAL: ₡{total:N2}";

            ActualizarInformacionProducto();
        }

        /// <summary>
        /// Quita el producto seleccionado del carrito.
        /// </summary>
        private void QuitarProducto()
        {
            if (registrandoVenta)
                return;

            if (dgvDetalles.CurrentRow == null)
                return;

            object? valor =
                dgvDetalles.CurrentRow.Cells["ProductoId"].Value;

            if (valor == null)
                return;

            int productoId = Convert.ToInt32(valor);

            var detalle = carrito.FirstOrDefault(
                p => p.ProductoId == productoId);

            if (detalle != null)
            {
                carrito.Remove(detalle);

                ActualizarTabla();

                lblEstado.Text =
                    "Producto eliminado del carrito.";
            }
        }

        /// <summary>
        /// Vacía el carrito sin modificar MySQL.
        /// </summary>
        private void LimpiarVenta()
        {
            if (registrandoVenta)
                return;

            carrito.Clear();

            ActualizarTabla();

            lblEstado.Text = "Carrito vacío.";
        }

        /// <summary>
        /// Habilita o deshabilita los controles
        /// durante el registro de la venta.
        /// </summary>
        private void CambiarEstadoControles(bool habilitar)
        {
            cboClientes.Enabled = habilitar;
            cboProductos.Enabled = habilitar;
            nudCantidad.Enabled = habilitar;

            btnAgregar.Enabled = habilitar;
            btnEliminar.Enabled = habilitar;
            btnLimpiar.Enabled = habilitar;
            btnActualizar.Enabled = habilitar;
            btnRegistrar.Enabled = habilitar;
        }

        /// <summary>
        /// Valida y registra la venta en MySQL.
        /// </summary>
        private void RegistrarVenta()
        {
            // Evita iniciar otra operación mientras
            // ya se está procesando una venta.
            if (registrandoVenta)
                return;

            if (cboClientes.SelectedItem
                is not VentaClienteOpcion cliente)
            {
                MessageBox.Show(
                    "Seleccione un cliente válido.");
                return;
            }

            if (carrito.Count == 0)
            {
                MessageBox.Show(
                    "Debe agregar al menos un producto.");
                return;
            }

            decimal total = carrito.Sum(p => p.Subtotal);

            DialogResult confirmacion = MessageBox.Show(
                $"¿Desea registrar esta venta por ₡{total:N2}?",
                "Confirmar venta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            registrandoVenta = true;
            CambiarEstadoControles(false);

            lblEstado.Text = "Registrando venta...";

            try
            {
                // Crear una copia del carrito.
                var detalles = carrito.Select(
                    p => new DetalleVenta
                    {
                        ProductoId = p.ProductoId,
                        NombreProducto = p.NombreProducto,
                        Cantidad = p.Cantidad,
                        PrecioUnitario = p.PrecioUnitario
                    }).ToList();

                var venta = new VentaRegistro
                {
                    ClienteId = cliente.Id,
                    Fecha = DateTime.Now,
                    Detalles = detalles
                };

                // Enviar la operación a la capa Negocio.
                int ventaId = servicio.RegistrarVenta(venta);

                // La venta ya quedó confirmada en MySQL.
                carrito.Clear();
                ActualizarTabla();

                lblEstado.Text =
                    $"Venta #{ventaId} registrada correctamente.";

                MessageBox.Show(
                    $"Venta #{ventaId} registrada correctamente.",
                    "Venta guardada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Actualizar el catálogo y las existencias.
                CargarDatos();
            }
            catch (Exception ex)
            {
                lblEstado.Text =
                    "Ocurrió un problema al registrar la venta.";

                MessageBox.Show(
                    "No se pudo completar la operación:\n" +
                    ex.Message +
                    "\n\nSi la conexión se interrumpió, " +
                    "verifique el historial antes de intentarlo " +
                    "nuevamente.",
                    "Error al registrar venta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                registrandoVenta = false;
                CambiarEstadoControles(true);
            }
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void cboClientes_SelectedIndexChanged(object sender, EventArgs e)
       {

        }
    }
}
