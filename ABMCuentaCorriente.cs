using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPParcial2;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vista
{
    public partial class ABMCuentaCorriente : Form
    {
        public ABMCuentaCorriente()
        {
            InitializeComponent();
        }

        private readonly Controladora.Controladora control = Controladora.Controladora.Instancia;
        private CuentaCorriente cuentaSeleccionada;

        private void ABMCuentaCorriente_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarCuentas();
            CargarClientesEnCombo();
            CargarClientesEnCombo2();
            CargarClientesEnCombo3();
            grupoagg.Enabled = false;
            grupomod.Enabled = false;
        }

        private void ConfigurarGrilla()
        {
            dgvCuentas.AutoGenerateColumns = true;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.MultiSelect = false;
            dgvCuentas.ReadOnly = true;
            dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarCuentas()
        {
            var cuentas = control.ListarCuentas();   // trae TODAS del sistema
            dgvCuentas.DataSource = cuentas.ToList();
            dgvCuentas.ClearSelection();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbClienteId_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void CargarClientesEnCombo()
        {
            var clientes = control.ListarClientes().ToList();

            cmbClienteId.DataSource = clientes;

            cmbClienteId.DisplayMember = "Id";
            cmbClienteId.ValueMember = "Id";

            cmbClienteId.SelectedIndex = -1;
            cmbClienteId.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void cmbClienteIdModificar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CargarClientesEnCombo2()
        {
            var clientes = control.ListarClientes().ToList();

            cmbClienteIdModificar.DataSource = clientes;

            cmbClienteIdModificar.DisplayMember = "Id";
            cmbClienteIdModificar.ValueMember = "Id";


            cmbClienteIdModificar.SelectedIndex = -1;
            cmbClienteIdModificar.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            grupoagg.Enabled = true;

            cmbClienteId.SelectedIndex = -1;
            txtNumero.Clear();

            cmbClienteId.Focus();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            if (!grupoagg.Enabled && !grupomod.Enabled)
            {
                MessageBox.Show("Hacé clic en Agregar o modificar antes de Guardar.");
                return;
            }

            if (grupoagg.Enabled)
            {
                if (cmbClienteId.SelectedValue == null)
                {
                    MessageBox.Show("Seleccioná un cliente.");
                    cmbClienteId.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNumero.Text))
                {
                    MessageBox.Show("Ingresá el número de cuenta.");
                    txtNumero.Focus();
                    return;
                }

                int clienteId = (int)cmbClienteId.SelectedValue;
                string numeroCuenta = txtNumero.Text.Trim();

                string rta = control.CrearCuentaCorriente(clienteId, numeroCuenta);

                MessageBox.Show(rta, "Cuentas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarCuentas();
                grupoagg.Enabled = false;
                txtNumero.Clear();
                cmbClienteId.SelectedIndex = -1;
            }


            // ====== MODIFICAR ======
            if (grupomod.Enabled)
            {
                var seleccionado = ObtenerCuentaSeleccionada();
                if (seleccionado == null)
                {
                    MessageBox.Show("No hay una cuenta seleccionada.");
                    return;
                }

                if (cmbClienteIdModificar.SelectedValue == null)
                {
                    MessageBox.Show("Seleccioná un Cliente Id.");
                    cmbClienteIdModificar.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtNumeroModificar.Text))
                {
                    MessageBox.Show("Ingresá el número de cuenta.");
                    txtNumeroModificar.Focus();
                    return;
                }

                int nuevoClienteId = (int)cmbClienteIdModificar.SelectedValue;
                string nuevoNumero = txtNumeroModificar.Text.Trim();


                string rta2 = control.ModificarCuentaCorriente(
                    seleccionado.Id,
                    nuevoClienteId,
                    nuevoNumero
                );

                MessageBox.Show(rta2, "Cuentas", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCuentas();
                cmbClienteIdModificar.SelectedIndex = -1;
                txtNumeroModificar.Clear();
                grupomod.Enabled = false;
                dgvCuentas.ClearSelection();
                return;
            }

        }

        private void btnomdificar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerCuentaSeleccionada();

            if (seleccionado == null && dgvCuentas.Rows.Count > 0)
            {
                dgvCuentas.ClearSelection();
                dgvCuentas.Rows[0].Selected = true;
                seleccionado = ObtenerCuentaSeleccionada();
            }

            if (seleccionado == null)
            {
                MessageBox.Show("Seleccioná una cuenta en la grilla para modificar.");
                return;
            }

            grupomod.Enabled = true;

            cmbClienteIdModificar.SelectedValue = seleccionado.ClienteId;
            txtNumeroModificar.Text = seleccionado.Numero;

            cmbClienteIdModificar.Focus();
        }

        private CuentaCorriente ObtenerCuentaSeleccionada()
        {
            if (dgvCuentas.CurrentRow == null || dgvCuentas.CurrentRow.DataBoundItem == null)
                return null;

            return dgvCuentas.CurrentRow.DataBoundItem as CuentaCorriente;
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            // 1) Obtener selección
            var seleccionada = ObtenerCuentaSeleccionada();

            // Si no hay fila activa, intento pararme en la primera
            if (seleccionada == null && dgvCuentas.Rows.Count > 0)
            {
                dgvCuentas.ClearSelection();
                dgvCuentas.Rows[0].Selected = true;
                seleccionada = ObtenerCuentaSeleccionada();
            }

            if (seleccionada == null)
            {
                MessageBox.Show("Seleccioná una cuenta en la grilla para eliminar.",
                                "Cuentas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Confirmación
            var conf = MessageBox.Show(
                $"¿Eliminar la cuenta Nº {seleccionada.Numero} (Id {seleccionada.Id})?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (conf != DialogResult.Yes) return;

            // 3) Eliminar vía controladora
            try
            {
                string rta = control.EliminarCuentaCorriente(seleccionada.Id);
                MessageBox.Show(rta, "Cuentas", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4) Refrescar y limpiar estado de la UI
                CargarCuentas();
                dgvCuentas.ClearSelection();
                // si tenés paneles habilitados, cerralos
                if (grupomod.Enabled) grupomod.Enabled = false;
                if (grupoagg.Enabled) grupoagg.Enabled = false;
            }
            catch (Exception ex)
            {
                // Si hay FK (movimientos asociados) puede fallar según tus reglas de borrado
                MessageBox.Show("No se pudo eliminar la cuenta. Es posible que tenga movimientos asociados o que halla sido recientemente creada (se debe cerrar la app almenos una vez luego de su creacion para poder ser eliminada).\n\n" +
                                "Detalle: " + (ex.InnerException?.Message ?? ex.Message),
                                "Cuentas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void CargarClientesEnCombo3()
        {
            var clientes = control.ListarClientes().ToList();

            cmbFiltrar.DataSource = clientes;

            cmbFiltrar.DisplayMember = "Id";
            cmbFiltrar.ValueMember = "Id";

            cmbFiltrar.SelectedIndex = -1;
            cmbFiltrar.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void cmbFiltrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltrar.SelectedIndex != -1)
            {
                if (cmbFiltrar.SelectedValue == null)
                    return;

                if (!int.TryParse(cmbFiltrar.SelectedValue.ToString(), out int clienteId))
                    return;

                var cuentas = control.ListarCuentasPorCliente(clienteId);
                dgvCuentas.DataSource = cuentas.ToList();

            }
        }

        private void btnInstrucciones_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Abrir el formulario:\r\nDesde el menú principal, hacé clic en “Cuentas Corrientes”.\r\n\r\nAgregar nueva cuenta:\r\n\r\nPresioná “Agregar” para habilitar el panel Agregar Cuenta.\r\n\r\nSeleccioná el Cliente Id desde la lista desplegable.\r\n\r\nIngresá el Número de cuenta.\r\n\r\nHacé clic en Guardar.\r\n\r\nSi los datos son válidos, se mostrará un mensaje confirmando el alta.\r\n\r\nSi falta información o el número ya existe, aparecerá un aviso.\r\n\r\nModificar cuenta existente:\r\n\r\nSeleccioná una cuenta en la tabla.\r\n\r\nHacé clic en Modificar para habilitar el panel Modificar Cuenta.\r\n\r\nCambiá el Cliente Id o el Número según corresponda.\r\n\r\nGuardá los cambios con Guardar.\r\n\r\nEliminar cuenta:\r\n\r\nSeleccioná la cuenta que querés borrar en la tabla.\r\n\r\nHacé clic en Eliminar.\r\n\r\nConfirmá en el mensaje que aparece.\r\n\r\nFiltrar por cliente:\r\nUsá el combo “Filtrar por Id” para mostrar solo las cuentas de un cliente específico.\r\n\r\nSalir:\r\nPresioná Salir para volver al menú principal.");
        }
    }
}
