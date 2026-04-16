using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Kım_Mılyoner_Olmak_Ister
{
    public partial class Form3 : Form
    {
        public Form3(string soru1, string soru2, int soruSayisi)
        {
            InitializeComponent();
            connect.Open();

            OleDbCommand getir = new OleDbCommand("SELECT * FROM Soru", connect);
            OleDbDataReader read = getir.ExecuteReader();

            while (read.Read())
            {
                if (soruSayisi == 1)
                {
                    label1.Text = "B ile D arasında kaldım";
                }
                else if (soruSayisi == 2)
                {
                    label1.Text = "C ile D arasında kaldım";
                }
                else if (soruSayisi == 3)
                {
                    label1.Text = "A ile B arasında kaldım";
                }
                else if (soruSayisi == 4)
                {
                    label1.Text = "C ile D arasında kaldım";
                }
                else if (soruSayisi == 5)
                {
                    label1.Text = "B ile C arasında kaldım";
                }
                else if (soruSayisi == 6)
                {
                    label1.Text = "A ile C arasında kaldım";
                }
                else if (soruSayisi == 7)
                {
                    label1.Text = "B ile D arasında kaldım";
                }
                else if (soruSayisi == 8)
                {
                    label1.Text = "A ile C arasında kaldım";
                }
                else if (soruSayisi == 9)
                {
                    label1.Text = "B ile D arasında kaldım";
                }
                else if (soruSayisi == 10)
                {
                    label1.Text = "A ile D arasında kaldım";
                }
            }
            connect.Close();
            
        }

        OleDbConnection connect = new OleDbConnection("Provider=Microsoft.JET.OLEDB.4.0;Data Source= Milyoner.mdb");

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
