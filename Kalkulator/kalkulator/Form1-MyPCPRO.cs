namespace kalkulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            double x, y;
            if (double.TryParse(tbangka1.Text, out x) &&
                double.TryParse(tbangka2.Text, out y))
            {
                tbhasil.Text = (x + y).ToString();
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid!");
            }
        }

        private void btnKurang_Click(object sender, EventArgs e)
        {
            double x = double.Parse(tbangka1.Text);
            double y = double.Parse(tbangka2.Text);
            tbhasil.Text = (x - y).ToString();
        }

        private void btnKali_Click(object sender, EventArgs e)
        {
            double x, y;
            if (double.TryParse(tbangka1.Text, out x) &&
                double.TryParse(tbangka2.Text, out y))
            {
                tbhasil.Text = (x * y).ToString();
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid!");
            }
        }

        private void btnBagi_Click(object sender, EventArgs e)
        {
            double x, y;
            if (double.TryParse(tbangka1.Text, out x) &&
                double.TryParse(tbangka2.Text, out y))
            {
                if (y == 0)
                {
                    MessageBox.Show("pembagi tidak boleh 0!");
                }
                tbhasil.Text = (x / y).ToString("F2");
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid!");
            }
        }

        private void btnbatal_Click(object sender, EventArgs e)
        {
            tbangka1.Clear();
            tbangka2.Clear();
            tbhasil.Clear();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Yakin ingin keluar?", "Korfirmasi", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            this.Close();

        }
    }
}
