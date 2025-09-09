namespace crud2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Refreh();
        }

        private void Refreh()
        {
            sdCrudTableAdapters.peopleTableAdapter ta = new sdCrudTableAdapters.peopleTableAdapter();

            sdCrud.peopleDataTable dt = ta.GetData();

            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Refreh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmPeople frm = new FrmPeople();
            frm.ShowDialog();

            Refreh();
        }

        private int? GetId()
        {
            try
            {
                return int.Parse(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].Value.ToString());
            }
            catch
            {
                return null;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int? Id = GetId();

            if (Id != null)
            {
                FrmPeople frm = new FrmPeople(Id);
                frm.ShowDialog();
                Refreh();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int? Id = GetId();
            if (Id != null)
            {
                sdCrudTableAdapters.peopleTableAdapter ta = new sdCrudTableAdapters.peopleTableAdapter();
                ta.Remove((int)Id);
                Refreh();
            }
        }
    }
}
