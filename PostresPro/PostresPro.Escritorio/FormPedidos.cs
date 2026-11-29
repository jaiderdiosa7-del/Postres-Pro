using System;
using System.Linq;
using System.Windows.Forms;
using PostresPro.Modelos;
using PostresPro.Servicios;

namespace PostresPro.Escritorio
{
    public partial class FormPedidos : Form
    {
        private ClienteServicio servicioClientes = new ClienteServicio();
        private PedidoServicio servicioPedidos = new PedidoServicio();

        private int pedidoSeleccionado = 0;

        public FormPedidos()
        {
            InitializeComponent();

            CargarClientes();
            CargarEstados();
            ConfigurarTabla();
            CargarPedidos();
            ConectarEventos();
            ActualizarTotal();
        }

        private void ConectarEventos()
        {
            btnGuardar.Click -= btnGuardar_Click;
            btnGuardar.Click += btnGuardar_Click;

            btnActualizar.Click -= btnActualizar_Click;
            btnActualizar.Click += btnActualizar_Click;

            btnEliminar.Click -= btnEliminar_Click;
            btnEliminar.Click += btnEliminar_Click;

            btnLimpiar.Click -= btnLimpiar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvPedidos.CellClick -= dgvPedidos_CellClick;
            dgvPedidos.CellClick += dgvPedidos_CellClick;

            nudCantidad.ValueChanged += (s, e) => ActualizarTotal();
            nudPrecio.ValueChanged += (s, e) => ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal cantidad = nudCantidad.Value;
            decimal precio = nudPrecio.Value;
            decimal total = cantidad * precio;

            lblTotal.Text = "$ " + total.ToString("N0");
        }

        private void CargarClientes()
        {
            var clientes = servicioClientes.Listar()
                .Where(c => c.Activo)
                .ToList();

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "Id";
            cmbCliente.SelectedIndex = -1;
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En preparación");
            cmbEstado.Items.Add("Entregado");

            cmbEstado.SelectedIndex = 0;
        }

        private void ConfigurarTabla()
        {
            dgvPedidos.ReadOnly = true;
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPedidos.MultiSelect = false;
            dgvPedidos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPedidos.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvPedidos.RowTemplate.Height = 30;
            dgvPedidos.ColumnHeadersHeight = 35;

            dgvPedidos.AllowUserToResizeRows = false;
            dgvPedidos.RowHeadersWidth = 35;
        }

        private void CargarPedidos()
        {
            var pedidos = servicioPedidos.Listar();
            var clientes = servicioClientes.Listar();

            var datos = pedidos.Select(p => new
            {
                p.Id,

                Cliente = clientes.FirstOrDefault(c => c.Id == p.ClienteId)?.Nombre
                    ?? "Cliente no disponible",

                p.NombrePostre,
                p.Descripcion,
                p.Cantidad,
                p.PrecioUnitario,
                p.Fecha,
                p.Estado,
                p.Total
            }).ToList();

            dgvPedidos.DataSource = null;
            dgvPedidos.DataSource = datos;

            // Nombres de las columnas
            if (dgvPedidos.Columns.Contains("Id"))
                dgvPedidos.Columns["Id"]!.HeaderText = "Código";

            if (dgvPedidos.Columns.Contains("Cliente"))
                dgvPedidos.Columns["Cliente"]!.HeaderText = "Cliente";

            if (dgvPedidos.Columns.Contains("NombrePostre"))
                dgvPedidos.Columns["NombrePostre"]!.HeaderText = "Postre";

            if (dgvPedidos.Columns.Contains("Descripcion"))
                dgvPedidos.Columns["Descripcion"]!.HeaderText = "Descripción";

            if (dgvPedidos.Columns.Contains("Cantidad"))
                dgvPedidos.Columns["Cantidad"]!.HeaderText = "Cantidad";

            if (dgvPedidos.Columns.Contains("PrecioUnitario"))
                dgvPedidos.Columns["PrecioUnitario"]!.HeaderText = "Precio";

            if (dgvPedidos.Columns.Contains("Fecha"))
                dgvPedidos.Columns["Fecha"]!.HeaderText = "Fecha";

            if (dgvPedidos.Columns.Contains("Estado"))
                dgvPedidos.Columns["Estado"]!.HeaderText = "Estado";

            if (dgvPedidos.Columns.Contains("Total"))
                dgvPedidos.Columns["Total"]!.HeaderText = "Total";

            if (dgvPedidos.Columns.Contains("PrecioUnitario"))
                dgvPedidos.Columns["PrecioUnitario"]!.DefaultCellStyle.Format = "C0";

            if (dgvPedidos.Columns.Contains("Total"))
                dgvPedidos.Columns["Total"]!.DefaultCellStyle.Format = "C0";

            if (dgvPedidos.Columns.Contains("Fecha"))
                dgvPedidos.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvPedidos.Columns.Contains("Id"))
                dgvPedidos.Columns["Id"]!.FillWeight = 45;

            if (dgvPedidos.Columns.Contains("Cliente"))
                dgvPedidos.Columns["Cliente"]!.FillWeight = 90;

            if (dgvPedidos.Columns.Contains("NombrePostre"))
                dgvPedidos.Columns["NombrePostre"]!.FillWeight = 115;

            if (dgvPedidos.Columns.Contains("Descripcion"))
                dgvPedidos.Columns["Descripcion"]!.FillWeight = 140;

            if (dgvPedidos.Columns.Contains("Cantidad"))
                dgvPedidos.Columns["Cantidad"]!.FillWeight = 65;

            if (dgvPedidos.Columns.Contains("PrecioUnitario"))
                dgvPedidos.Columns["PrecioUnitario"]!.FillWeight = 100;

            if (dgvPedidos.Columns.Contains("Fecha"))
                dgvPedidos.Columns["Fecha"]!.FillWeight = 85;

            if (dgvPedidos.Columns.Contains("Estado"))
                dgvPedidos.Columns["Estado"]!.FillWeight = 100;

            if (dgvPedidos.Columns.Contains("Total"))
                dgvPedidos.Columns["Total"]!.FillWeight = 100;

            ActualizarReportes();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            Pedido pedido = new Pedido
            {
                ClienteId = Convert.ToInt32(cmbCliente.SelectedValue),
                NombrePostre = txtNombrePostre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Cantidad = (int)nudCantidad.Value,
                PrecioUnitario = nudPrecio.Value,
                Fecha = dtpFecha.Value,
                Estado = cmbEstado.Text
            };

            string? error = servicioPedidos.Agregar(pedido);

            if (error != null)
            {
                MessageBox.Show(
                    error,
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show("Pedido guardado correctamente.");

            CargarPedidos();
            LimpiarCampos();
        }

        private void dgvPedidos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            pedidoSeleccionado = Convert.ToInt32(
                dgvPedidos.Rows[e.RowIndex].Cells["Id"].Value
            );

            Pedido? pedido = servicioPedidos.Buscar(pedidoSeleccionado);

            if (pedido == null)
                return;

            cmbCliente.SelectedValue = pedido.ClienteId;
            txtNombrePostre.Text = pedido.NombrePostre;
            txtDescripcion.Text = pedido.Descripcion;
            nudCantidad.Value = pedido.Cantidad;
            nudPrecio.Value = pedido.PrecioUnitario;
            dtpFecha.Value = pedido.Fecha;
            cmbEstado.SelectedItem = pedido.Estado;

            ActualizarTotal();
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (pedidoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un pedido de la tabla.");
                return;
            }

            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            Pedido? pedido = servicioPedidos.Buscar(pedidoSeleccionado);

            if (pedido == null)
            {
                MessageBox.Show("No se encontró el pedido.");
                return;
            }

            pedido.ClienteId = Convert.ToInt32(cmbCliente.SelectedValue);
            pedido.NombrePostre = txtNombrePostre.Text.Trim();
            pedido.Descripcion = txtDescripcion.Text.Trim();
            pedido.Cantidad = (int)nudCantidad.Value;
            pedido.PrecioUnitario = nudPrecio.Value;
            pedido.Fecha = dtpFecha.Value;
            pedido.Estado = cmbEstado.Text;

            string? error = servicioPedidos.Actualizar(pedido);

            if (error != null)
            {
                MessageBox.Show(
                    error,
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show("Pedido actualizado correctamente.");

            CargarPedidos();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (pedidoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un pedido de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este pedido?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                servicioPedidos.Eliminar(pedidoSeleccionado);

                MessageBox.Show("Pedido eliminado correctamente.");

                CargarPedidos();
                LimpiarCampos();
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            pedidoSeleccionado = 0;

            cmbCliente.SelectedIndex = -1;

            txtNombrePostre.Clear();
            txtDescripcion.Clear();

            nudCantidad.Value = 1;
            nudPrecio.Value = 0;

            dtpFecha.Value = DateTime.Now;

            cmbEstado.SelectedIndex = 0;

            dgvPedidos.ClearSelection();

            ActualizarTotal();
        }

        private void ActualizarReportes()
        {
            lblTotalPedidos.Text = "Total pedidos: " +
                servicioPedidos.TotalPedidos();

            lblPendientes.Text = "Pendientes: " +
                servicioPedidos.ContarPorEstado("Pendiente");

            lblPreparacion.Text = "En preparación: " +
                servicioPedidos.ContarPorEstado("En preparación");

            lblEntregados.Text = "Entregados: " +
                servicioPedidos.ContarPorEstado("Entregado");

            lblVentas.Text = "Ventas entregadas: $ " +
                servicioPedidos.TotalVentas().ToString("N0");
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}