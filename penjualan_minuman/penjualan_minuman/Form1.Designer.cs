namespace penjualan_minuman
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbproduk = new ComboBox();
            tbharga = new TextBox();
            tbJumlah = new TextBox();
            tbTotal = new TextBox();
            btnTotal = new Button();
            btnTampil = new Button();
            tbtampil = new TextBox();
            label5 = new Label();
            tbNama = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 71);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Pilih air mineral";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 110);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Harga";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 149);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "Jumlah beli";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(73, 184);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 3;
            label4.Text = "Total";
            // 
            // cmbproduk
            // 
            cmbproduk.FormattingEnabled = true;
            cmbproduk.Location = new Point(193, 68);
            cmbproduk.Name = "cmbproduk";
            cmbproduk.Size = new Size(121, 23);
            cmbproduk.TabIndex = 4;
            cmbproduk.Text = " ---pilih produk---";
            cmbproduk.SelectedIndexChanged += cmbproduk_SelectedIndexChanged;
            // 
            // tbharga
            // 
            tbharga.Location = new Point(193, 181);
            tbharga.Name = "tbharga";
            tbharga.Size = new Size(100, 23);
            tbharga.TabIndex = 5;
            // 
            // tbJumlah
            // 
            tbJumlah.Location = new Point(193, 107);
            tbJumlah.Name = "tbJumlah";
            tbJumlah.Size = new Size(100, 23);
            tbJumlah.TabIndex = 6;
            // 
            // tbTotal
            // 
            tbTotal.Location = new Point(193, 146);
            tbTotal.Name = "tbTotal";
            tbTotal.Size = new Size(100, 23);
            tbTotal.TabIndex = 7;
            // 
            // btnTotal
            // 
            btnTotal.Location = new Point(73, 239);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(75, 23);
            btnTotal.TabIndex = 8;
            btnTotal.Text = "Total";
            btnTotal.UseVisualStyleBackColor = true;
            btnTotal.Click += btnTotal_Click;
            // 
            // btnTampil
            // 
            btnTampil.Location = new Point(177, 239);
            btnTampil.Name = "btnTampil";
            btnTampil.Size = new Size(75, 23);
            btnTampil.TabIndex = 9;
            btnTampil.Text = "Tampil";
            btnTampil.UseVisualStyleBackColor = true;
            btnTampil.Click += btnTampil_Click;
            // 
            // tbtampil
            // 
            tbtampil.BackColor = SystemColors.InactiveCaption;
            tbtampil.Location = new Point(350, 31);
            tbtampil.Multiline = true;
            tbtampil.Name = "tbtampil";
            tbtampil.Size = new Size(159, 139);
            tbtampil.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(73, 31);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 11;
            label5.Text = "Nama pembeli\r\n";
            // 
            // tbNama
            // 
            tbNama.Location = new Point(193, 28);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(100, 23);
            tbNama.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(595, 450);
            Controls.Add(tbNama);
            Controls.Add(label5);
            Controls.Add(tbtampil);
            Controls.Add(btnTampil);
            Controls.Add(btnTotal);
            Controls.Add(tbTotal);
            Controls.Add(tbJumlah);
            Controls.Add(tbharga);
            Controls.Add(cmbproduk);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "penjualan_minuman";
            Load += form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbproduk;
        private TextBox tbharga;
        private TextBox tbJumlah;
        private TextBox tbTotal;
        private Button btnTotal;
        private Button btnTampil;
        private TextBox tbtampil;
        private Label label5;
        private TextBox tbNama;
    }
}
