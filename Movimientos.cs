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
using Entidades;

namespace Vista
{
    public partial class Movimientos : Form
    {
        private readonly Controladora.Controladora control = Controladora.Controladora.Instancia;
        public Movimientos()
        {
            InitializeComponent();
            CargarCuentasEnCombo();
            mostrarDatos();
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CargarCuentasEnCombo()
        {
            var cuentas = control.ListarCuentas().ToList();

            cmbCuentas.DataSource = cuentas;

            cmbCuentas.DisplayMember = "Id";
            cmbCuentas.ValueMember = "Id";

            cmbCuentas.SelectedIndex = -1;
            cmbCuentas.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void btnRegistrarMonto_Click(object sender, EventArgs e)
        {
            if (rbtCredito.Checked == false && rbtDebito.Checked == false)
            {
                MessageBox.Show("Seleccione un tipo de movimiento (Crédito o Débito).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (cmbCuentas.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una cuenta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
                {
                    MessageBox.Show("Ingrese un monto válido mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int cuentaId = (int)cmbCuentas.SelectedValue;
                string resultado;
                if (rbtCredito.Checked)
                {
                    resultado = control.RegistrarCredito(cuentaId, monto);
                }
                else // rbtDebito.Checked
                {
                    resultado = control.RegistrarDebito(cuentaId, monto);
                }
                MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mostrarDatos();
            }
        }

        public void mostrarDatos()
        {
            var movimientos = control.ListarMovimientos().ToList();
            var clientes = control.ListarClientes()
                                 .ToDictionary(c => c.Id, c => $"{c.Nombre} {c.Apellido}");

            var data = movimientos
                .Select(m => new
                {
                    m.Id,
                    Fecha = m.Fecha,
                    m.Monto,
                    Tipo = m.Tipo.ToString(),
                    CuentaCorrienteId = m.CuentaCorriente != null ? m.CuentaCorriente.Id : 0,
                    ClienteNombre = (m.CuentaCorriente != null && clientes.TryGetValue(m.CuentaCorriente.ClienteId, out var nombre)) ? nombre : string.Empty
                })
                .ToList();

            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.Columns.Clear();

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Movimiento" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Fecha", HeaderText = "Fecha" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descripcion", HeaderText = "Descripción" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Monto", HeaderText = "Monto" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CuentaCorrienteId", HeaderText = "Cuenta Id" });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ClienteNombre", HeaderText = "Cliente" });

            dgvMovimientos.DataSource = data;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void btnGenerarInforme_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCuentas.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una cuenta para generar el informe.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int cuentaId = (int)cmbCuentas.SelectedValue;

                // Obtener movimientos solo de la cuenta seleccionada
                var movimientos = control.VerHistorialDeCuenta(cuentaId)?.ToList();
                if (movimientos == null || movimientos.Count == 0)
                {
                    MessageBox.Show("No hay movimientos para la cuenta seleccionada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Obtener datos de la cuenta y del cliente dueño
                var cuenta = control.BuscarCuentaPorId(cuentaId);
                var cliente = cuenta != null ? control.BuscarClientePorId(cuenta.ClienteId) : null;
                var clienteNombre = cliente != null ? $"{cliente.Nombre} {cliente.Apellido}" : string.Empty;
                var cuentaNumero = cuenta?.Numero ?? cuentaId.ToString();

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                    sfd.FileName = $"Informe_Movimientos_Cuenta_{cuentaId}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                    sfd.Title = "Guardar informe de movimientos (cuenta seleccionada)";

                    if (sfd.ShowDialog() != DialogResult.OK)
                        return;

                    var sb = new StringBuilder();
                    sb.AppendLine("Informe de Movimientos - Cuenta seleccionada");
                    sb.AppendLine($"CuentaId: {cuentaId}    CuentaNumero: {cuentaNumero}");
                    sb.AppendLine($"Cliente: {clienteNombre}");
                    sb.AppendLine($"Generado: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine(new string('-', 80));
                    sb.AppendLine("Id\tFecha\t\tTipo\tDescripción\tMonto\tCuentaId\tCliente");
                    sb.AppendLine(new string('-', 80));

                    decimal totalDebitos = 0m;
                    decimal totalCreditos = 0m;

                    foreach (var m in movimientos.OrderBy(x => x.Fecha))
                    {
                        var fecha = m.Fecha.ToString("yyyy-MM-dd HH:mm:ss");
                        var tipo = m.Tipo.ToString();
                        var monto = m.Monto.ToString("F2");
                        var cuentaIdLinea = cuentaId;
                        sb.AppendLine($"{m.Id}\t{fecha}\t{tipo}\t{monto}\t{cuentaIdLinea}\t{clienteNombre}");


                        if (m.Tipo == TipoMovimiento.Debito)
                            totalDebitos += m.Monto;
                        else if (m.Tipo == TipoMovimiento.Credito)
                            totalCreditos += m.Monto;
                    }

                    sb.AppendLine(new string('-', 80));
                    sb.AppendLine($"Total Créditos: {totalCreditos:F2}");
                    sb.AppendLine($"Total Débitos : {totalDebitos:F2}");
                    sb.AppendLine($"Saldo neto    : {(totalCreditos - totalDebitos):F2}");

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show($"Informe generado correctamente:\n{sfd.FileName}", "Informe generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el informe:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Movimientos_Load(object sender, EventArgs e)
        {

        }

        private void btnInstrucciones_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seleccionar cuenta\r\nElegí una cuenta desde el combo “ID Cuenta”.\r\n\r\nElegir tipo de movimiento\r\nMarcá si será Crédito (ingreso) o Débito (egreso).\r\n\r\nIngresar monto\r\nEscribí el monto en el campo de texto.\r\n\r\nRegistrar\r\nHacé clic en “Registrar Monto”.\r\n\r\nSi los datos son válidos, el sistema mostrará un mensaje confirmando el registro.\r\n\r\nSi hay un error (por ejemplo, monto vacío o cuenta no seleccionada), se mostrará un aviso.\r\n\r\nVer movimientos\r\nLos movimientos registrados aparecerán en la tabla del centro.\r\n\r\nGenerar informe\r\nPresioná “Generar Informe” para crear un resumen ordenado por fecha con todos los movimientos.\r\n\r\nSalir\r\nUsá el botón “Salir” para volver al menú principal.");
        }
    }
}
