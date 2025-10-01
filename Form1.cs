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

namespace GümrükTakipProgramı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection("server=DESKTOP-9LA6BAG\\SQLEXPRESS;database=gumruk;Integrated Security=true");
        SqlCommand komut = new SqlCommand();
        private bool KullaniciDogrula(string yetadı, string yetsifre)
        {
            try
            {
                bag.Open();
                string sorgu = "SELECT COUNT(*) FROM yetkilibilgileri WHERE yetadı=@yetadı AND yetsifre=@yetsifre";
                using (SqlCommand komut = new SqlCommand(sorgu, bag))
                {
                    komut.Parameters.AddWithValue("@yetadı", yetadı);
                    komut.Parameters.AddWithValue("@yetsifre", yetsifre);
                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());
                    return sonuc > 0;
                }
            }
            finally
            {
                bag.Close();
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void IkinciFormuAc()
        {
            Form3 form3 = new Form3(); // Form1'yi göster
            form3.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string yetad = textBox1.Text; // yetad string olarak alındı
            string yetsifre = textBox2.Text; // yetsifre string olarak alındı

            if (!string.IsNullOrWhiteSpace(yetad))
            {
                if (KullaniciDogrula(yetad, yetsifre))
                {
                    MessageBox.Show("Giriş başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Giriş başarılıysa ikinci forma geçiş yapılabilir
                     IkinciFormuAc();
                  
                }
                else
                {
                    MessageBox.Show("Yetkili adı veya şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Geçerli bir yetkili adı giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
