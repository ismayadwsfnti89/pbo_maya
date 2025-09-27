namespace Kalkulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            double x, y;
            //contoh jia inputan yang memakai validasi harus angka

            if (double.TryParse(tbngka1.Text, out x) &&
                double.TryParse(tbangka2.Text, out y))
            {
                tbhasil.Text = (x + y).ToString();
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid");
            }
        }

        private void btnkurang_Click(object sender, EventArgs e)
        {
            //contoh jika inputannya tidak memakai validasi harus angka
            double x = double.Parse(tbngka1.Text);
            double y = double.Parse(tbangka2.Text);
            tbhasil.Text += (x + y).ToString();
        }

        private void btnkali_Click(object sender, EventArgs e)
        {
            double x, y;
            //contoh jika inputannya memakai validasi harus angka
            if (double.TryParse(tbngka1.Text, out x) &&
                double.TryParse(tbangka2.Text, out y))
            {
                tbhasil.Text = (x * y).ToString();
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid");
            }
        }

        private void btnbagi_Click(object sender, EventArgs e)
        {
            double x, y;

            if(double.TryParse(tbngka1.Text,out x) &&
                double.TryParse(tbangka2.Text,out y))
            {
                if (y == 0)
                {
                    MessageBox.Show("Pembagi tidak boleh 0!");
                    return;
                }
                tbhasil.Text= (x / y).ToString("F2");
            }
            else
            {
                MessageBox.Show("Masukan angka yang valid!");
            }
        }
    }
}
