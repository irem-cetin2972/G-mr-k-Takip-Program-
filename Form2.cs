using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GümrükTakipProgramı
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection("server=DESKTOP-9LA6BAG\\SQLEXPRESS;database=gumruk;Integrated Security=true");
        SqlCommand komut = new SqlCommand();
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(); // Form1'yi göster
            form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String sorgu = "INSERT INTO yetkilibilgileri (ad,soyad,tc,telefon,email,yetadı,yetsifre) VALUES (@ad,@soyad,@tc,@telefon,@email,@yetadı,@yetsifre)";
            komut = new SqlCommand(sorgu, bag);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@soyad", textBox2.Text);
            komut.Parameters.AddWithValue("@tc", textBox3.Text);
            komut.Parameters.AddWithValue("@telefon", textBox4.Text);
            komut.Parameters.AddWithValue("@email", textBox5.Text);
            komut.Parameters.AddWithValue("@yetadı", textBox6.Text);
            komut.Parameters.AddWithValue("@yetsifre", textBox7.Text);


            try
            {
                bag.Open();
                komut.ExecuteNonQuery();
                MessageBox.Show("Kaydınız Başarıyla Yapıldı Şifreniz:" + textBox7.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                bag.Close();
            }
        }
    }
}
