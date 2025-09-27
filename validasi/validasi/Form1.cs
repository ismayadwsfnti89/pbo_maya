namespace validasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnsimpan_Click(object sender, EventArgs e)
        {
            string nama = tbnama.Text.Trim();
            string email = tbemail.Text.Trim();
            int umur;
            string pass = tbPass.Text;
            string konfirmasi = tbKonfirpass.Text;

            //validasi nama
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama harus diisi!", "peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbnama.Focus();
                return;
            }
            //validasi email
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Format email tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbemail.Focus();
                return;
            }
            //validasi umur 
            if (string.IsNullOrWhiteSpace(tbumur.Text))
            {
                MessageBox.Show("Umur tidak boleh kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbumur.Focus();
                return;
            }
            else if (!int.TryParse(tbumur.Text.Trim(), out umur))
            {
                MessageBox.Show("Umur harus berupa angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbumur.Focus();
                return;
            }
            else if (umur < 17)
            {
                MessageBox.Show("Umur minimal 17 tahun!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbumur.Focus();
                return;
            }
            //validasi jenis kelamin
            string jk = "";
            if (rbjkL.Checked)
                jk = "Laki-laki";
            else if (rbjkP.Checked)
                jk = "Perempuan";
            else
            {
                MessageBox.Show("Jenis kelamin harus dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //validasi keahlian
            string keahlian = "";
            if (cbKeahlian1.Checked) keahlian += "Programmer, ";
            if (cbKeahlian2.Checked) keahlian += "Gammer, ";
            if (cbKeahlian3.Checked) keahlian += "Designer, ";
            if (cbKeahlian4.Checked) keahlian += "Data analyst, ";

            //hapus koma terahir
            if (keahlian.EndsWith(",")) 
                keahlian = keahlian.Substring(0, keahlian.Length - 2);

            if (string.IsNullOrEmpty(keahlian))
            {
                MessageBox.Show("Pilih minimal satu hobi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //kalau semua valid
            MessageBox.Show("Data berhasil disimpan:" +
                "\nNama: " + nama +
                "\nEmail: " + email +
                "\nUmur: " + umur +
                "\nJenis kelamin: " + jk +
                "\nKeahlian: " + keahlian,
                "sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //validasi pass
            if (pass.Length < 6)
            {
                MessageBox.Show("Password minimal 6 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbPass.Focus();
                return;
            }
            //validasi konfirmasi
            if (pass != konfirmasi)
            {
                MessageBox.Show("Password dan konfirmasi tidak sama!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbPass.Focus();
                return;
            }
        }

        private void cbKonfirpass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbKonfirpass.Checked)
            {
                //tampilkan pass
                tbPass.PasswordChar = '\0';
                tbKonfirpass.PasswordChar = '\0';
            }
            else
            {
                //hide pass dg bintang
                tbPass.PasswordChar = '*';
                tbKonfirpass.PasswordChar = '*';

            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            tbemail.Clear();
            tbnama.Clear();
            tbumur.Clear();
            tbPass.Clear();
            tbKonfirpass.Clear();

            //reset rb
            rbjkL.Checked = false;
            rbjkP.Checked = false;

            //reset cb
            cbKeahlian1.Checked = false;
            cbKeahlian2.Checked = false;
            cbKeahlian3.Checked = false;
            cbKeahlian4.Checked = false;
            cbKonfirpass.Checked = false;

        }
    }
}
