namespace Jual_pulsa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbproduk.Items.Add("Pulsa 5k");
            cbproduk.Items.Add("Pulsa 10k");
            cbproduk.Items.Add("Pulsa 20k");
            cbproduk.Items.Add("Pulsa 50k");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void cbproduk_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbproduk.Text == "Pulsa 5k")
            {
                textBox2.Text = "7000";
            }
            else if (cbproduk.Text == "Pulsa 10k")
            {
                textBox2.Text = "12000";
            }
            else if (cbproduk.Text == "Pulsa 20k")
            {
                textBox2.Text = "22000";
            }
            else if (cbproduk.Text == "Pulsa 50k")
            {
                textBox2.Text = "52000";
            }

            textBox2.ReadOnly = true;
            textBox3.Focus();
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnhitung_Click(object sender, EventArgs e)
        {
            int harga, jumlah;
            if (!int.TryParse(textBox2.Text, out harga))
            {
                MessageBox.Show("silahkan pilih produk terlebih dahulu");
                cbproduk.Focus();
                return;
            }

            if (!int.TryParse(textBox3.Text, out jumlah))
            {
                MessageBox.Show("jumlah harus diisi angka");
                textBox3.Focus();
                return;
            }
            int total = harga * jumlah;
            tbtotal.Text = total.ToString();
            tbtotal.ReadOnly = true;
            textBox5.Focus();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            int total = int.Parse(tbtotal.Text);
            int bayar = int.Parse(textBox5.Text);
            int kembalian = bayar - total;
            textBox6.Text = kembalian.ToString();
            textBox5.ReadOnly = true;
        }

        private void btntampil_Click(object sender, EventArgs e)
        {
            string struk =
                "===== STRUK PEMBELIAN PULSA =====\n" +
                "Nama : " + textBox1.Text + "\n" +
                "Produk : " + cbproduk.Text + "\n" +
                "Jumlah : " + textBox3.Text + "\n" +
                "Harga : " + textBox2.Text + "\n" +
                "Total : " + tbtotal.Text + "\n" +
                "Uang bayar : " + textBox5.Text + "\n" +
                "Uang kembali : " + textBox6.Text + "\n" +
                "===== TERIMA KASIH =====";

            MessageBox.Show(struk, "Struk Pembayaran");
                

        }
    }
}
