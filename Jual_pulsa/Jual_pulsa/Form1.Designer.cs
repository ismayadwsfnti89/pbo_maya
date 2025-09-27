namespace Jual_pulsa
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
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            tbtotal = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            cbproduk = new ComboBox();
            btnhitung = new Button();
            btnbatal = new Button();
            btntampil = new Button();
            btnkeluar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 57);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama pembeli";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 93);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 1;
            label2.Text = "Nama produk";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 130);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Harga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 170);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Jumlah";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 213);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 4;
            label5.Text = "Total bayar";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(317, 62);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 5;
            label6.Text = "Uang bayar";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(317, 135);
            label7.Name = "label7";
            label7.Size = new Size(80, 15);
            label7.TabIndex = 6;
            label7.Text = "Uang kembali";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(153, 54);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(114, 23);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(153, 127);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(114, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(153, 167);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(114, 23);
            textBox3.TabIndex = 9;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // tbtotal
            // 
            tbtotal.Location = new Point(153, 210);
            tbtotal.Name = "tbtotal";
            tbtotal.Size = new Size(114, 23);
            tbtotal.TabIndex = 10;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(317, 85);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 11;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(317, 162);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 12;
            // 
            // cbproduk
            // 
            cbproduk.FormattingEnabled = true;
            cbproduk.Location = new Point(153, 90);
            cbproduk.Name = "cbproduk";
            cbproduk.Size = new Size(114, 23);
            cbproduk.TabIndex = 13;
            cbproduk.Text = "---pilih produk---";
            cbproduk.SelectedIndexChanged += cbproduk_SelectedIndexChanged;
            // 
            // btnhitung
            // 
            btnhitung.Location = new Point(50, 302);
            btnhitung.Name = "btnhitung";
            btnhitung.Size = new Size(75, 23);
            btnhitung.TabIndex = 14;
            btnhitung.Text = "hitung";
            btnhitung.UseVisualStyleBackColor = true;
            btnhitung.Click += btnhitung_Click;
            // 
            // btnbatal
            // 
            btnbatal.Location = new Point(153, 302);
            btnbatal.Name = "btnbatal";
            btnbatal.Size = new Size(75, 23);
            btnbatal.TabIndex = 15;
            btnbatal.Text = "batal";
            btnbatal.UseVisualStyleBackColor = true;
            // 
            // btntampil
            // 
            btntampil.Location = new Point(257, 302);
            btntampil.Name = "btntampil";
            btntampil.Size = new Size(75, 23);
            btntampil.TabIndex = 16;
            btntampil.Text = "tampil";
            btntampil.UseVisualStyleBackColor = true;
            btntampil.Click += btntampil_Click;
            // 
            // btnkeluar
            // 
            btnkeluar.Location = new Point(363, 302);
            btnkeluar.Name = "btnkeluar";
            btnkeluar.Size = new Size(75, 23);
            btnkeluar.TabIndex = 17;
            btnkeluar.Text = "keluar";
            btnkeluar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 450);
            Controls.Add(btnkeluar);
            Controls.Add(btntampil);
            Controls.Add(btnbatal);
            Controls.Add(btnhitung);
            Controls.Add(cbproduk);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(tbtotal);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "jual pulsa";
            Load += Form1_Load;
            Shown += Form1_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox tbtotal;
        private TextBox textBox5;
        private TextBox textBox6;
        private ComboBox cbproduk;
        private Button btnhitung;
        private Button btnbatal;
        private Button btntampil;
        private Button btnkeluar;
    }
}
