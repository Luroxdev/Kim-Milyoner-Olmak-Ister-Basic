using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Kım_Mılyoner_Olmak_Ister
{
    public partial class Form4 : Form
    {
        OleDbConnection connect = new OleDbConnection("Provider=Microsoft.JET.OLEDB.4.0;Data Source= Milyoner.mdb");

        public Form4()
        {
            InitializeComponent();

            string sorgu = "SELECT * FROM Siralama ORDER BY Para DESC";

            OleDbDataAdapter da = new OleDbDataAdapter(sorgu, connect);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
