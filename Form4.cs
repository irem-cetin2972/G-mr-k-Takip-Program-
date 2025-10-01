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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection("server=DESKTOP-9LA6BAG\\SQLEXPRESS;database=gumruk;Integrated Security=true");
        SqlCommand komut = new SqlCommand();
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            //  MessageBox.Show(dateTimePicker1.Text);
            String sorgu = "INSERT INTO girisarac (plaka,yukcinsi,olcubirimi,miktar,ulkesi,firma,araccinsi,uyruk,ad,soyad,pasaportno,giriszamanı,gidecegiyer,geldigiyer) VALUES (@plaka,@yukcinsi,@olcubirimi,@miktar,@ulkesi,@firma,@araccinsi,@uyruk,@ad,@soyad,@pasaportno,@giriszamanı,@gidecegiyer,@geldigiyer)";
            komut = new SqlCommand(sorgu, bag);

            komut.Parameters.AddWithValue("@plaka", textBox9.Text);
            komut.Parameters.AddWithValue("@miktar", textBox5.Text);
            komut.Parameters.AddWithValue("@ulkesi", textBox8.Text);
            komut.Parameters.AddWithValue("@uyruk", textBox3.Text);
            komut.Parameters.AddWithValue("@ad", textBox4.Text);
            komut.Parameters.AddWithValue("@yukcinsi", comboBox3.Text);
            komut.Parameters.AddWithValue("@olcubirimi", comboBox4.Text);
            komut.Parameters.AddWithValue("@firma", comboBox1.Text);
            komut.Parameters.AddWithValue("@araccinsi", comboBox2.Text);

            komut.Parameters.AddWithValue("@soyad", textBox2.Text);
            komut.Parameters.AddWithValue("@pasaportno", textBox10.Text);
            //komut.Parameters.AddWithValue("@giriszamanı", dateTimePicker1.Value);
            komut.Parameters.AddWithValue("@gidecegiyer", textBox6.Text);
            komut.Parameters.AddWithValue("@geldigiyer", textBox7.Text);


            DateTime secilenTarih = dateTimePicker1.Value;
            komut.Parameters.Add("@giriszamanı", SqlDbType.DateTime).Value = secilenTarih;

            try
            {
                bag.Open();
                komut.ExecuteNonQuery();
                MessageBox.Show("ARAÇ EKLENDİ");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(sorgu);
            }
            finally
            {
                bag.Close();
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'gumrukDataSet.cikisarac' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.cikisaracTableAdapter.Fill(this.gumrukDataSet.cikisarac);
            // TODO: Bu kod satırı 'gumrukDataSet.girisarac' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.girisaracTableAdapter.Fill(this.gumrukDataSet.girisarac);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "server=DESKTOP-9LA6BAG\\SQLEXPRESS;database=gumruk;Integrated Security=true";
                using (SqlConnection bag = new SqlConnection(connectionString))
                {
                    bag.Open();
                    SqlCommand komut = new SqlCommand("SELECT * FROM girisarac", bag);
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(komut);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verileri yüklerken bir hata oluştu: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Form3 form3 = new Form3(); // Form1'yi göster
            form3.Show();
            this.Hide();
        }
    }
}
