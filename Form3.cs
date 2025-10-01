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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(); // Form1'yi göster
            form5.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'gumrukDataSet.girisarac' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.girisaracTableAdapter.Fill(this.gumrukDataSet.girisarac);
            // TODO: Bu kod satırı 'gumrukDataSet.cikisarac' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.cikisaracTableAdapter.Fill(this.gumrukDataSet.cikisarac);
            // LoadData();
        }
        private void LoadData()
        {
            // Connection string'i kendi veritabanı bilgilerinizle doldurun
            string connectionString = "Data Source= DESKTOP - 9LA6BAG\\SQLEXPRESS;Initial Catalog=gumruk;Integrated Security=True";

            // SQL sorguları
            string query1 = "SELECT plaka,yukcinsi,olcubirimi,miktar,ulkesi,firma,araccinsi,uyruk,ad,soyad,pasaportno,giriszamanı,gidecegiyer,geldigiyer  FROM girisarac";
            string query2 = "SELECT plaka,yukcinsi,olcubirimi,miktar,ulkesi,firma,araccinsi,uyruk,ad,soyad,pasaportno,cikiszamani,gidecegiyer,geldigiyer  FROM cikisarac";

            DataTable combinedDataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter dataAdapter1 = new SqlDataAdapter(query1, connection);
                SqlDataAdapter dataAdapter2 = new SqlDataAdapter(query2, connection);

                DataTable dataTable1 = new DataTable();
                DataTable dataTable2 = new DataTable();

                try
                {
                    connection.Open();

                    // İlk tablodan verileri doldur
                    dataAdapter1.Fill(dataTable1);

                    // İkinci tablodan verileri doldur
                    dataAdapter2.Fill(dataTable2);

                    // İki DataTable'ı birleştirmek için kolonları uygun şekilde yeniden adlandır veya ekle
                    foreach (DataColumn column in dataTable2.Columns)
                    {
                        dataTable1.Columns.Add(column.ColumnName, column.DataType);
                    }

                    foreach (DataRow row in dataTable2.Rows)
                    {
                        dataTable1.ImportRow(row);
                    }

                    // Birleştirilen DataTable'ı DataGridView'e ata
                    dataGridView1.DataSource = dataTable1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message);
                }
            }
            //private void LoadData()
            //{
            //    // Connection string'i kendi veritabanı bilgilerinizle doldurun
            //    string connectionString = "Data Source= DESKTOP - 9LA6BAG\\SQLEXPRESS;Initial Catalog=gumruk;Integrated Security=True";

            //    // SQL sorgusu
            //    string query = @"
            //    SELECT t1.Column1, t1.Column2, t2.Column3, t2.Column4
            //    FROM girisarac t1
            //    INNER JOIN cikisarac t2 ON t1.CommonColumn = t2.CommonColumn;";

            //    using (SqlConnection connection = new SqlConnection(connectionString))
            //    {
            //        SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
            //        DataTable dataTable = new DataTable();

            //        try
            //        {
            //            connection.Open();
            //            dataAdapter.Fill(dataTable);

            //            // DataGridView'e verileri yükleyin
            //            dataGridView1.DataSource = dataTable;
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message);
            //        }
            //    }
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(); // Form1'yi göster
            form4.Show();
            this.Hide();
        }
        private string connectionString = "server=DESKTOP-9LA6BAG\\SQLEXPRESS;database=gumruk;Integrated Security=true";
        private void button5_Click(object sender, EventArgs e)
        {
            string plaka = textBox1.Text;

            if (string.IsNullOrEmpty(plaka))
            {
                MessageBox.Show("Lütfen bir plaka girin.");
                return;
            }

            try
            {
                using (SqlConnection bag = new SqlConnection(connectionString))
                {
                    bag.Open();
                    string query = "SELECT * FROM girisarac WHERE plaka = @plaka";
                    SqlCommand komut = new SqlCommand(query, bag);
                    komut.Parameters.AddWithValue("@plaka", plaka);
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


        }    } 
}
