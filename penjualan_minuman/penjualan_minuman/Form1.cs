using System.Text;

namespace penjualan_minuman
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void form_Load(object sender, EventArgs e)
        {
            cmbproduk.Items.Add("Lee Mineral 600 ml");
            cmbproduk.Items.Add("Lee Mineral 300 ml");
            cmbproduk.Items.Add("Aqua 600 ml");
            cmbproduk.Items.Add("Prima 600 ml");

            tbJumlah.Enabled = false;
            tbharga.ReadOnly = true;
        }

        private void cmbproduk_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbproduk.Text)
            {
                case "Lee Mineral 600ml":
                    tbJumlah.Text = "3000";
                    break;
                case "Lee Mineral 300":
                    tbJumlah.Text = "2000";
                    break;
                case "Aqua 600 ml":
                    tbJumlah.Text = "3000";
                    break;
                case "Prima 600 ml":
                    tbJumlah.Text = "2000";
                    break;

            }

        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int harga, jumlah;
            if (!int.TryParse(tbJumlah.Text, out harga) ||
                 !int.TryParse(tbTotal.Text, out jumlah))
            {
                MessageBox.Show("Masukan jumlah dalam angka!");
                tbTotal.Focus();
                return;
            }
            int total = harga * jumlah;
            tbharga.Text = total.ToString();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            string nama = tbNama.Text.Trim();
            string harga = tbJumlah.Text;
            StringBuilder tampil = new StringBuilder("Data yang anda masukan: ")
                .AppendLine()
                .Append("Nama pemesan  :".PadRight(15)).AppendLine(nama)
                .Append("Harga     : ".PadRight(15)).AppendLine(harga);

            tbtampil.Text = tampil.ToString();
        }
    }
}
