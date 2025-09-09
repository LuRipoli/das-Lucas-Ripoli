using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace crud2
{
    public partial class FrmPeople : Form
    {
        private int? Id;
        public FrmPeople(int? id=null)
        {
            InitializeComponent();
            this.Id = id;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sdCrudTableAdapters.peopleTableAdapter ta = new sdCrudTableAdapters.peopleTableAdapter();

            if(Id == null)
            {
                ta.Add(txtName.Text.Trim(), (int)txtAge.Value);
            }
            else
            {
                ta.Edit(txtName.Text.Trim(), (int)txtAge.Value,(int)Id);
            }

            this.Close();

        }

        private void FrmPeople_Load(object sender, EventArgs e)
        {
            if (Id != null)
            {
                sdCrudTableAdapters.peopleTableAdapter ta = new sdCrudTableAdapters.peopleTableAdapter();

                sdCrud.peopleDataTable dt = ta.GetDataById((int)Id);
                sdCrud.peopleRow row = (sdCrud.peopleRow)dt.Rows[0];
                txtName.Text = row.name;
                txtAge.Value = row.age;
            }
        }
    }
}
