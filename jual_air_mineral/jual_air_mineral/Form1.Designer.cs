namespace jual_air_mineral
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
            btntotal = new Button();
            btntampil = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tbharga = new TextBox();
            tbjumlah = new TextBox();
            tbtotal = new TextBox();
            cbPilihAir = new ComboBox();
            label5 = new Label();
            tbnama = new TextBox();
            tbhasil = new TextBox();
            SuspendLayout();
            // 
            // btntotal
            // 
            btntotal.Location = new Point(48, 245);
            btntotal.Name = "btntotal";
            btntotal.Size = new Size(75, 23);
            btntotal.TabIndex = 0;
            btntotal.Text = "Total";
            btntotal.UseVisualStyleBackColor = true;
            btntotal.Click += btntotal_Click;
            // 
            // btntampil
            // 
            btntampil.Location = new Point(153, 245);
            btntampil.Name = "btntampil";
            btntampil.Size = new Size(75, 23);
            btntampil.TabIndex = 1;
            btntampil.Text = "Tampil";
            btntampil.UseVisualStyleBackColor = true;
            btntampil.Click += btntampil_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 102);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 2;
            label1.Text = "Pilih air mineral";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 139);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Harga";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 170);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 4;
            label3.Text = "Jumlah beli";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(48, 203);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 5;
            label4.Text = "Total";
            // 
            // tbharga
            // 
            tbharga.Location = new Point(153, 136);
            tbharga.Name = "tbharga";
            tbharga.Size = new Size(121, 23);
            tbharga.TabIndex = 6;
            // 
            // tbjumlah
            // 
            tbjumlah.Location = new Point(153, 167);
            tbjumlah.Name = "tbjumlah";
            tbjumlah.Size = new Size(121, 23);
            tbjumlah.TabIndex = 7;
            // 
            // tbtotal
            // 
            tbtotal.Location = new Point(153, 200);
            tbtotal.Name = "tbtotal";
            tbtotal.Size = new Size(121, 23);
            tbtotal.TabIndex = 8;
            // 
            // cbPilihAir
            // 
            cbPilihAir.FormattingEnabled = true;
            cbPilihAir.Location = new Point(153, 99);
            cbPilihAir.Name = "cbPilihAir";
            cbPilihAir.Size = new Size(121, 23);
            cbPilihAir.TabIndex = 9;
            cbPilihAir.Text = "         ---Pilih---";
            cbPilihAir.SelectedIndexChanged += cbPilihAir_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(48, 66);
            label5.Name = "label5";
            label5.Size = new Size(90, 15);
            label5.TabIndex = 11;
            label5.Text = "Nama pemesan";
            // 
            // tbnama
            // 
            tbnama.Location = new Point(153, 63);
            tbnama.Name = "tbnama";
            tbnama.Size = new Size(121, 23);
            tbnama.TabIndex = 12;
            // 
            // tbhasil
            // 
            tbhasil.Location = new Point(327, 63);
            tbhasil.Multiline = true;
            tbhasil.Name = "tbhasil";
            tbhasil.Size = new Size(217, 96);
            tbhasil.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(tbhasil);
            Controls.Add(tbnama);
            Controls.Add(label5);
            Controls.Add(cbPilihAir);
            Controls.Add(tbtotal);
            Controls.Add(tbjumlah);
            Controls.Add(tbharga);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btntampil);
            Controls.Add(btntotal);
            Name = "Form1";
            Text = "jual air mineral";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btntotal;
        private Button btntampil;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox tbharga;
        private TextBox tbjumlah;
        private TextBox tbtotal;
        private ComboBox cbPilihAir;
        private Label label5;
        private TextBox tbnama;
        private TextBox tbhasil;
    }
}
