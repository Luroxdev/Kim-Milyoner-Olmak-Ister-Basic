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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection connect = new OleDbConnection("Provider=Microsoft.JET.OLEDB.4.0;Data Source= Milyoner.mdb");

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            connect.Open();

            OleDbCommand ekle = new OleDbCommand("INSERT INTO Yarismaci (Ad, Soyad) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "')", connect);
            
            if (ekle.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Başarıyla Eklendi", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            connect.Close();
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connect.Open();

            OleDbCommand getir = new OleDbCommand("SELECT * FROM Yarismaci", connect);
            OleDbDataReader read = getir.ExecuteReader();

            while (read.Read())
            {
                if (textBox1.Text == read[1].ToString() && textBox2.Text == read[2].ToString())
                {
                    MessageBox.Show("Başarıyla Giriş Yapıldı", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form2 form2 = new Form2(textBox1.Text, textBox2.Text);
                    form2.ShowDialog();
                    this.Hide();
                }
               
            }
            connect.Close();
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}
