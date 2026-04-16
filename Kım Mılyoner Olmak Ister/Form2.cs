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
    public partial class Form2 : Form
    {
        public Form2(string ad, string soyAd)
        {
            InitializeComponent();
            label12.Text = ad;
            label14.Text = soyAd;
            
        }

        OleDbConnection connect = new OleDbConnection("Provider=Microsoft.JET.OLEDB.4.0;Data Source= Milyoner.mdb");

        int sayac = 60;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (sayac > 0)
            {
                sayac--;
                label13.Text = sayac.ToString();
            }
            else
            {
                timer1.Stop();
                label13.Text = "00";

                MessageBox.Show("Süreniz Bitti, Bilemediniz", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);

                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
                button7.Enabled = false;
                button8.Enabled = false;
                button9.Enabled = false;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (soruSayisi >= 11)
            {
                timer1.Stop();
            }
            else
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;

                sayac = 60;
                label13.Text = sayac.ToString();


                timer1.Stop();
                timer1.Start();

                connect.Open();

                OleDbCommand getir = new OleDbCommand("SELECT * FROM Soru", connect);
                OleDbDataReader read = getir.ExecuteReader();

                while (read.Read())
                {
                    if (read[0].ToString() == soruSayisi.ToString())
                    {
                        label1.Text = read[1].ToString();

                        button1.Text = read[2].ToString();
                        button2.Text = read[3].ToString();
                        button3.Text = read[4].ToString();
                        button4.Text = read[5].ToString();
                    }

                }
                connect.Close();
            }          
        }

        int soruSayisi = 1;
        private void button5_Click(object sender, EventArgs e)
        {
            soruSayisi++;
            button1.Text = "A";
            button2.Text = "B";
            button3.Text = "C";
            button4.Text = "D";
            label1.Text = "Soru";
            button5.Enabled = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;

            if (soruSayisi == 1)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 2)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 4)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 5)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 6)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 7)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 8)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton7.Checked = false;
                radioButton8.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 9)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 10)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            button5.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (soruSayisi == 1)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 2)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton2.Checked = false;
                radioButton3.Checked = true;
                timer1.Enabled = false;
            }

            else if (soruSayisi == 4)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 5)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 6)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 7)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 8)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 9)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton8.Checked = false;
                radioButton9.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 10)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            button5.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {         

            if (soruSayisi == 1)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 2)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton1.Checked = false;
                radioButton2.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 4)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton3.Checked = false;
                radioButton4.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 5)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton4.Checked = false;
                radioButton5.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 6)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton5.Checked = false;
                radioButton6.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 7)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 8)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 9)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 10)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            button5.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {           

            if (soruSayisi == 1)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton1.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 2)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 5)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 6)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 7)
            {
                MessageBox.Show("Tebrikler Bildiniz", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton6.Checked = false;
                radioButton7.Checked = true;
                timer1.Enabled = false;
            }
            else if (soruSayisi == 8)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 9)
            {
                MessageBox.Show("Bilemediniz", "Elendiniz", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
            }
            else if (soruSayisi == 10)
            {
                MessageBox.Show("Tebrikler Yarışmayı kazandınız", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                radioButton9.Checked = false;
                radioButton10.Checked = true;
                timer1.Enabled = false;
            }
            button5.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button7.Enabled = false;

            if (soruSayisi == 1)
            {
                button1.Enabled = false;
                button3.Enabled = false;                
            }
            else if (soruSayisi == 2)
            {
                button1.Enabled = false;
                button2.Enabled = false;
            }
            else if (soruSayisi == 3)
            {
                button1.Enabled = false;
                button3.Enabled = false;
            }
            else if (soruSayisi == 4)
            {
                button1.Enabled = false;
                button2.Enabled = false;
            }
            else if (soruSayisi == 5)
            {
                button2.Enabled = false;
                button4.Enabled = false;
            }
            else if (soruSayisi == 6)
            {
                button2.Enabled = false;
                button4.Enabled = false;
            }
            else if (soruSayisi == 7)
            {
                button1.Enabled = false;
                button3.Enabled = false;
            }
            else if (soruSayisi == 8)
            {
                button2.Enabled = false;
                button4.Enabled = false;
            }
            else if (soruSayisi == 9)
            {
                button3.Enabled = false;
                button4.Enabled = false;
            }
            else if (soruSayisi == 10)
            {
                button1.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(button2.Text, button4.Text, soruSayisi);
            form3.Show();
            button8.Enabled = false;
        }

        Random rnd = new Random();

        private void button9_Click(object sender, EventArgs e)
        {   
            int s1 = rnd.Next(0, 101);
            int s2 = rnd.Next(0, 101 - s1);
            int s3 = rnd.Next(0, 101 - s1 - s2);
            int s4 = 100 - (s1 + s2 + s3);

            MessageBox.Show($"A: %{s1} B: %{s2} C: %{s3} D: %{s4}","Seyirci Cevapları", MessageBoxButtons.OK);
        }
        int para;
        private void button10_Click(object sender, EventArgs e)
        { 

            if (radioButton1.Checked)
            {
                para = 2000;
            }
            else if (radioButton2.Checked)
            {
                para = 5000;
            }
            else if (radioButton3.Checked)
            {
                para = 10000;
            }
            else if (radioButton4.Checked)
            {
                para = 20000;
            }
            else if (radioButton5.Checked)
            {
                para = 50000;
            }
            else if (radioButton6.Checked)
            {
                para = 100000;
            }
            else if (radioButton7.Checked)
            {
                para = 200000;
            }
            else if (radioButton8.Checked)
            {
                para = 500000;
            }
            else if (radioButton9.Checked)
            {
                para = 1000000;
            }
            else if (radioButton10.Checked)
            {
                para = 5000000;
            }

            connect.Open();

            OleDbCommand ekle = new OleDbCommand("INSERT INTO Siralama (Ad, Soyad, Para) VALUES ('" + label12.Text + "','" + label14.Text + "','" + para + "')", connect);
            ekle.ExecuteNonQuery();
            connect.Close();

            Form4 form4 = new Form4();
            form4.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }
    }
}
