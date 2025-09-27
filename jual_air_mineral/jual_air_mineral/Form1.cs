using System.Text;

namespace jual_air_mineral
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbPilihAir.Items.Add("Lee mineral 600 ml");
            cbPilihAir.Items.Add("Lee mineral 300 ml");
            cbPilihAir.Items.Add("Aqua 600");
            cbPilihAir.Items.Add("Prima 600 ml");

            tbharga.Enabled = false;
            tbtotal.Enabled = true;
        }

        private void cbPilihAir_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbPilihAir.Text)
            {
                case "Lee mineral 600 ml":
                    tbharga.Text = "3000";
                    break;
                case "Lee mineral 300 ml":
                    tbharga.Text = "2000";
                    break;
                case "Aqua 600 ml":
                    tbharga.Text = "3000";
                    break;
                case "Prima 600 ml":
                    tbharga.Text = "2000";
                    break;

            }

            tbjumlah.Focus();

        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            int harga, jumlah;
            if (!int.TryParse(tbharga.Text, out harga) ||
                !int.TryParse(tbjumlah.Text, out jumlah))
            {
                MessageBox.Show("Masukan jumlah dalam angka");
                tbjumlah.Focus();
                return;
            }
            int total = harga * jumlah;
            tbtotal.Text = total.ToString();
        }

        private void btntampil_Click(object sender, EventArgs e)
        {
            string nama = tbnama.Text.Trim();
            //intharga = int Parse(txtHarga Text);
            string harga = tbharga.Text.Trim();
            string total = tbtotal.Text.Trim();
            StringBuilder tampil = new StringBuilder("Data yang Anda Masukkan: ")
            .AppendLine()
            .Append("Nama Pemesan  : ".PadRight(15)).AppendLine(nama)
            .Append("Harga         : ".PadRight(15)).AppendLine(harga)
            .Append("Total         : ".PadRight(15)).AppendLine(total);
            tbhasil.Text = tampil.ToString();
        }
    }
}
