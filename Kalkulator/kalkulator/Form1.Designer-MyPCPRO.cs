namespace kalkulator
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
            btnbatal = new Button();
            btnKeluar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbangka1 = new TextBox();
            tbangka2 = new TextBox();
            tbhasil = new TextBox();
            btnTambah = new Button();
            btnKurang = new Button();
            btnKali = new Button();
            btnBagi = new Button();
            btnMod = new Button();
            SuspendLayout();
            // 
            // btnbatal
            // 
            btnbatal.Location = new Point(145, 254);
            btnbatal.Name = "btnbatal";
            btnbatal.Size = new Size(75, 23);
            btnbatal.TabIndex = 0;
            btnbatal.Text = "Batal";
            btnbatal.UseVisualStyleBackColor = true;
            btnbatal.Click += btnbatal_Click;
            // 
            // btnKeluar
            // 
            btnKeluar.Location = new Point(249, 254);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(75, 23);
            btnKeluar.TabIndex = 1;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = true;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(120, 70);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 2;
            label1.Text = "Angka1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(120, 121);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 3;
            label2.Text = "Angka2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(120, 177);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "hasil";
            // 
            // tbangka1
            // 
            tbangka1.Location = new Point(249, 62);
            tbangka1.Name = "tbangka1";
            tbangka1.Size = new Size(100, 23);
            tbangka1.TabIndex = 5;
            // 
            // tbangka2
            // 
            tbangka2.Location = new Point(249, 118);
            tbangka2.Name = "tbangka2";
            tbangka2.Size = new Size(100, 23);
            tbangka2.TabIndex = 6;
            // 
            // tbhasil
            // 
            tbhasil.Location = new Point(249, 174);
            tbhasil.Name = "tbhasil";
            tbhasil.Size = new Size(100, 23);
            tbhasil.TabIndex = 7;
            // 
            // btnTambah
            // 
            btnTambah.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.Location = new Point(458, 48);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(75, 37);
            btnTambah.TabIndex = 8;
            btnTambah.Text = "+";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnKurang
            // 
            btnKurang.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKurang.Location = new Point(539, 48);
            btnKurang.Name = "btnKurang";
            btnKurang.Size = new Size(75, 37);
            btnKurang.TabIndex = 9;
            btnKurang.Text = "-";
            btnKurang.UseVisualStyleBackColor = true;
            btnKurang.Click += btnKurang_Click;
            // 
            // btnKali
            // 
            btnKali.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKali.Location = new Point(458, 91);
            btnKali.Name = "btnKali";
            btnKali.Size = new Size(75, 35);
            btnKali.TabIndex = 10;
            btnKali.Text = "x";
            btnKali.UseVisualStyleBackColor = true;
            btnKali.Click += btnKali_Click;
            // 
            // btnBagi
            // 
            btnBagi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBagi.Location = new Point(539, 91);
            btnBagi.Name = "btnBagi";
            btnBagi.Size = new Size(75, 35);
            btnBagi.TabIndex = 11;
            btnBagi.Text = "/";
            btnBagi.UseVisualStyleBackColor = true;
            btnBagi.Click += btnBagi_Click;
            // 
            // btnMod
            // 
            btnMod.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMod.Location = new Point(458, 132);
            btnMod.Name = "btnMod";
            btnMod.Size = new Size(156, 34);
            btnMod.TabIndex = 12;
            btnMod.Text = "%";
            btnMod.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 450);
            Controls.Add(btnMod);
            Controls.Add(btnBagi);
            Controls.Add(btnKali);
            Controls.Add(btnKurang);
            Controls.Add(btnTambah);
            Controls.Add(tbhasil);
            Controls.Add(tbangka2);
            Controls.Add(tbangka1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKeluar);
            Controls.Add(btnbatal);
            Name = "Form1";
            Text = "kalkulator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnbatal;
        private Button btnKeluar;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbangka1;
        private TextBox tbangka2;
        private TextBox tbhasil;
        private Button btnTambah;
        private Button btnKurang;
        private Button btnKali;
        private Button btnBagi;
        private Button btnMod;
    }
}
