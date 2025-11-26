using Vista;

namespace TPParcial2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncliente_Click(object sender, EventArgs e)
        {
            ABMCliente formcliente = new ABMCliente();
            formcliente.Show();
            this.Hide();
        }

        private void btncuentacorriente_Click(object sender, EventArgs e)
        {
            ABMCuentaCorriente formcuentacorriente = new ABMCuentaCorriente();
            formcuentacorriente.Show();
            this.Hide();
        }

        private void btninforme_Click(object sender, EventArgs e)
        {
            Movimientos frmMovimientos = new Movimientos();
            frmMovimientos.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
