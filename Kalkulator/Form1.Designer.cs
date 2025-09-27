namespace Kalkulator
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
            tbngka1 = new TextBox();
            tbangka2 = new TextBox();
            tbhasil = new TextBox();
            btnBatal = new Button();
            btnKeluar = new Button();
            btntambah = new Button();
            btnkurang = new Button();
            btnkali = new Button();
            btnbagi = new Button();
            btnmod = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 58);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "angka 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 94);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 1;
            label2.Text = "angka 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 136);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 2;
            label3.Text = "hasil";
            // 
            // tbngka1
            // 
            tbngka1.Location = new Point(144, 50);
            tbngka1.Name = "tbngka1";
            tbngka1.Size = new Size(45, 23);
            tbngka1.TabIndex = 3;
            // 
            // tbangka2
            // 
            tbangka2.Location = new Point(144, 86);
            tbangka2.Name = "tbangka2";
            tbangka2.Size = new Size(45, 23);
            tbangka2.TabIndex = 4;
            // 
            // tbhasil
            // 
            tbhasil.Location = new Point(144, 133);
            tbhasil.Name = "tbhasil";
            tbhasil.Size = new Size(100, 23);
            tbhasil.TabIndex = 5;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(67, 183);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(75, 23);
            btnBatal.TabIndex = 6;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            // 
            // btnKeluar
            // 
            btnKeluar.Location = new Point(159, 183);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(75, 23);
            btnKeluar.TabIndex = 7;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = true;
            // 
            // btntambah
            // 
            btntambah.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btntambah.Location = new Point(311, 31);
            btntambah.Name = "btntambah";
            btntambah.Size = new Size(36, 42);
            btntambah.TabIndex = 8;
            btntambah.Text = "+";
            btntambah.UseVisualStyleBackColor = true;
            btntambah.Click += btntambah_Click;
            // 
            // btnkurang
            // 
            btnkurang.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnkurang.Location = new Point(353, 31);
            btnkurang.Name = "btnkurang";
            btnkurang.Size = new Size(36, 42);
            btnkurang.TabIndex = 9;
            btnkurang.Text = "-";
            btnkurang.UseVisualStyleBackColor = true;
            btnkurang.Click += btnkurang_Click;
            // 
            // btnkali
            // 
            btnkali.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnkali.Location = new Point(311, 78);
            btnkali.Name = "btnkali";
            btnkali.Size = new Size(36, 42);
            btnkali.TabIndex = 10;
            btnkali.Text = "x";
            btnkali.UseVisualStyleBackColor = true;
            btnkali.Click += btnkali_Click;
            // 
            // btnbagi
            // 
            btnbagi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnbagi.Location = new Point(353, 79);
            btnbagi.Name = "btnbagi";
            btnbagi.Size = new Size(36, 41);
            btnbagi.TabIndex = 11;
            btnbagi.Text = "/";
            btnbagi.UseVisualStyleBackColor = true;
            btnbagi.Click += btnbagi_Click;
            // 
            // btnmod
            // 
            btnmod.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmod.Location = new Point(311, 126);
            btnmod.Name = "btnmod";
            btnmod.Size = new Size(78, 30);
            btnmod.TabIndex = 12;
            btnmod.Text = "%";
            btnmod.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 247);
            Controls.Add(btnmod);
            Controls.Add(btnbagi);
            Controls.Add(btnkali);
            Controls.Add(btnkurang);
            Controls.Add(btntambah);
            Controls.Add(btnKeluar);
            Controls.Add(btnBatal);
            Controls.Add(tbhasil);
            Controls.Add(tbangka2);
            Controls.Add(tbngka1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Kalkulator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbngka1;
        private TextBox tbangka2;
        private TextBox tbhasil;
        private Button btnBatal;
        private Button btnKeluar;
        private Button btntambah;
        private Button btnkurang;
        private Button btnkali;
        private Button btnbagi;
        private Button btnmod;
    }
}
