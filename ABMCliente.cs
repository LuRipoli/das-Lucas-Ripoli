using Controladora;
using Entidades;
using System;
using System.Linq;
using System.Windows.Forms;
using TPParcial2;

namespace Vista
{
    public partial class ABMCliente : Form
    {
        private readonly Controladora.Controladora control = Controladora.Controladora.Instancia;

        // Lo seteamos SOLO cuando el usuario presiona “Modificar”
        private Cliente clienteSeleccionado;

        public ABMCliente()
        {
            InitializeComponent();

            grupoagg.Enabled = false;
            grupomod.Enabled = false;
        }

        // =================== CARGA INICIAL ===================
        private void ABMCliente_Load(object sender, EventArgs e)
        {
            // Opcional: dejar la grilla amigable
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarClientes();
            LimpiarCamposAgregar();
            LimpiarCamposModificar();

            clienteSeleccionado = null;
        }

        private void CargarClientes()
        {
            var data = control.ListarClientes();
            dgvClientes.DataSource = data.ToList();

            if (dgvClientes.Rows.Count > 0)
            {
                dgvClientes.Rows[0].Selected = true; // selecciono la primera
            }
            else
            {
                dgvClientes.ClearSelection();
            }

        }

        // =================== BOTONES ===================

        // Habilita sección Agregar
        private void btnagregar_Click(object sender, EventArgs e)
        {
            grupoagg.Enabled = true;
            grupomod.Enabled = false;

            LimpiarCamposAgregar();
            clienteSeleccionado = null;   // no estamos modificando a nadie
            dgvClientes.ClearSelection(); // opción estética

            txtnombre.Focus();
        }

        // Habilita sección Modificar y CARGA los datos del seleccionado recién acá
        private void btnmodificar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.DataBoundItem == null)
            {
                if (dgvClientes.Rows.Count == 0)
                {
                    MessageBox.Show("No hay clientes para modificar.", "ABM Cliente",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dgvClientes.Rows[0].Selected = true;
            }

            clienteSeleccionado = dgvClientes.CurrentRow?.DataBoundItem as Cliente;
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un cliente en la lista.", "ABM Cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Habilito Modificar y deshabilito Agregar
            grupoagg.Enabled = false;
            grupomod.Enabled = true;

            // Cargo los campos de edición recién ahora
            txtmodnombre.Text = clienteSeleccionado.Nombre;
            txtmodapellido.Text = clienteSeleccionado.Apellido;
            txtmoddni.Text = clienteSeleccionado.DNI;
            txtmodtelef.Text = clienteSeleccionado.Telefono;

            txtmodnombre.Focus();   //linda funcion me enseño chat muchachos
        }

        // Guardar: si Agregar está habilitado → agrega; si Modificar está habilitado → modifica
        private void btnguardar_Click(object sender, EventArgs e)
        {
            // AGREGAR
            if (grupoagg.Enabled)
            {
                var nuevo = new Cliente
                {
                    Nombre = txtnombre.Text.Trim(),
                    Apellido = txtapellido.Text.Trim(),
                    DNI = txtdni.Text.Trim(),
                    Telefono = txttelefono.Text.Trim()
                };

                string rta = control.AgregarCliente(nuevo);
                MessageBox.Show(rta, "ABM Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCamposAgregar();

                grupoagg.Enabled = false;
                clienteSeleccionado = null;
                return;
            }

            // ----- MODIFICAR -----
            if (grupomod.Enabled)
            {
                if (clienteSeleccionado == null)
                {
                    MessageBox.Show("No hay cliente seleccionado para modificar.");
                    return;
                }

                var editado = new Cliente
                {
                    Id = clienteSeleccionado.Id, // ¡Importante!
                    Nombre = txtmodnombre.Text.Trim(),
                    Apellido = txtmodapellido.Text.Trim(),
                    DNI = txtmoddni.Text.Trim(),
                    Telefono = txtmodtelef.Text.Trim()
                };

                string rta = control.ModificarCliente(editado);
                MessageBox.Show(rta, "ABM Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();          // refresca la grilla
                LimpiarCamposModificar();  // limpia los txt de mod
                grupomod.Enabled = false;  // cierra modo edición
                clienteSeleccionado = null;
                dgvClientes.ClearSelection();
                return;
            }


            MessageBox.Show("Hacé clic en Agregar o Modificar antes de Guardar.", "ABM Cliente",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "ABM Cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seleccionado = dgvClientes.CurrentRow.DataBoundItem as Cliente;
            if (seleccionado == null)
            {
                MessageBox.Show("No se pudo obtener el cliente seleccionado.", "ABM Cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"¿Eliminar al cliente '{seleccionado.Nombre} {seleccionado.Apellido}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                string rta = control.EliminarCliente(seleccionado.Id);
                MessageBox.Show(rta, "ABM Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCamposModificar();
                grupomod.Enabled = false;
                clienteSeleccionado = null;
            }
            catch (Exception ex)
            {
                // Si hay FK (p. ej., cuentas asociadas) puede fallar; mostramos causa
                MessageBox.Show("No se pudo eliminar el cliente. " +
                                "Es posible que tenga datos asociados.\n\nDetalle: " + ex.Message,
                                "ABM Cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        // =================== HELPERS ===================
        private void LimpiarCamposAgregar()
        {
            txtnombre.Clear();
            txtapellido.Clear();
            txtdni.Clear();
            txttelefono.Clear();
        }

        private void LimpiarCamposModificar()
        {
            txtmodnombre.Clear();
            txtmodapellido.Clear();
            txtmoddni.Clear();
            txtmodtelef.Clear();
        }

        private void btnomdificar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerClienteSeleccionado();
            if (seleccionado == null)
            {
                if (dgvClientes.Rows.Count == 0)
                {
                    MessageBox.Show("No hay clientes para modificar.");
                    return;
                }

                dgvClientes.ClearSelection();
                dgvClientes.Rows[0].Selected = true;
                seleccionado = ObtenerClienteSeleccionado();
                if (seleccionado == null)
                {
                    MessageBox.Show("No se pudo obtener el cliente seleccionado.");
                    return;
                }
            }

            clienteSeleccionado = seleccionado;

            grupomod.Enabled = true;
            grupoagg.Enabled = false;

            txtmodnombre.Text = clienteSeleccionado.Nombre;
            txtmodapellido.Text = clienteSeleccionado.Apellido;
            txtmoddni.Text = clienteSeleccionado.DNI;
            txtmodtelef.Text = clienteSeleccionado.Telefono;

            txtmodnombre.Focus(); //otra cosa nueva, lo que hace es poner como si ya hubieces clikeado la casilla de nombre una vez que le des al modificar
        }

        private Cliente ObtenerClienteSeleccionado()
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index < 0)
                return null;

            return dgvClientes.CurrentRow.DataBoundItem as Cliente;
        }

        private void btneliminar_Click_1(object sender, EventArgs e)
        {
            // 1) Validar selección en la grilla
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Seleccioná un cliente en la lista.", "ABM Cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Obtener el cliente seleccionado
            var seleccionado = dgvClientes.CurrentRow.DataBoundItem as Cliente;
            if (seleccionado == null)
            {
                MessageBox.Show("No se pudo obtener el cliente seleccionado.", "ABM Cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3) Confirmación
            var confirm = MessageBox.Show(
                $"¿Eliminar al cliente '{seleccionado.Nombre} {seleccionado.Apellido}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // 4) Ejecutar eliminación (Controladora) + refrescar vista
            try
            {
                // si tu controladora devuelve string:
                string rta = control.EliminarCliente(seleccionado.Id);
                MessageBox.Show(rta, "ABM Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();          // refresca la grilla
                LimpiarCamposModificar();  // limpia panel modificar
                grupomod.Enabled = false;  // deshabilita modificar
                clienteSeleccionado = null;
                dgvClientes.ClearSelection();
            }
            catch (Exception ex)
            {
                // Si hay FK (cuentas/movimientos) y no hay Cascade, puede fallar
                MessageBox.Show(
                    "No se pudo eliminar el cliente. Es posible que tenga datos asociados.\n\nDetalle: " +
                    (ex.InnerException?.Message ?? ex.Message),
                    "ABM Cliente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnInstrucciones_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Agregar nuevo:\r\nPresioná “Agregar” para habilitar los campos.\r\nCompletá Nombre, Apellido, DNI (único) y Teléfono, y luego hacé clic en “Guardar”.\r\nEl sistema confirmará el alta o mostrará un aviso si hay errores.\r\n\r\nModificar existente:\r\nSeleccioná un cliente en la tabla y hacé clic en “Modificar”.\r\nEditá los datos necesarios y presioná “Guardar” para aplicar los cambios.\r\nEl sistema actualizará el registro en la tabla.\r\n\r\nEliminar cliente:\r\nSeleccioná el cliente y hacé clic en “Eliminar”.\r\nConfirmá la eliminación en el mensaje que aparece.\r\nEl cliente se borrará de la lista si no tiene datos asociados.\r\n\r\nSalir:\r\nUsá el botón “Salir” para volver al menú principal.");
        }
    }
}