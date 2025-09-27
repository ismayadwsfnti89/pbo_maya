namespace validasi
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
            tbnama = new TextBox();
            tbemail = new TextBox();
            tbumur = new TextBox();
            tbPass = new TextBox();
            tbKonfirpass = new TextBox();
            btnsimpan = new Button();
            btnreset = new Button();
            btnkeluar = new Button();
            rbjkL = new RadioButton();
            rbjkP = new RadioButton();
            cbKeahlian1 = new CheckBox();
            cbKeahlian2 = new CheckBox();
            cbKeahlian3 = new CheckBox();
            cbKeahlian4 = new CheckBox();
            cbKonfirpass = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 66);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 115);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 168);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 2;
            label3.Text = "Umur";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 218);
            label4.Name = "label4";
            label4.Size = new Size(77, 15);
            label4.TabIndex = 3;
            label4.Text = "Jenis kelamin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(59, 293);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 4;
            label5.Text = "Prog Keahlian";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(59, 354);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 5;
            label6.Text = "Password";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(59, 414);
            label7.Name = "label7";
            label7.Size = new Size(122, 15);
            label7.TabIndex = 6;
            label7.Text = "Konfirmasi passsword";
            // 
            // tbnama
            // 
            tbnama.Location = new Point(208, 63);
            tbnama.Name = "tbnama";
            tbnama.Size = new Size(202, 23);
            tbnama.TabIndex = 7;
            // 
            // tbemail
            // 
            tbemail.Location = new Point(208, 112);
            tbemail.Name = "tbemail";
            tbemail.Size = new Size(202, 23);
            tbemail.TabIndex = 8;
            // 
            // tbumur
            // 
            tbumur.Location = new Point(208, 165);
            tbumur.Name = "tbumur";
            tbumur.Size = new Size(33, 23);
            tbumur.TabIndex = 9;
            // 
            // tbPass
            // 
            tbPass.Location = new Point(208, 351);
            tbPass.Name = "tbPass";
            tbPass.PasswordChar = '*';
            tbPass.Size = new Size(202, 23);
            tbPass.TabIndex = 10;
            // 
            // tbKonfirpass
            // 
            tbKonfirpass.Location = new Point(208, 411);
            tbKonfirpass.Name = "tbKonfirpass";
            tbKonfirpass.PasswordChar = '*';
            tbKonfirpass.Size = new Size(202, 23);
            tbKonfirpass.TabIndex = 11;
            // 
            // btnsimpan
            // 
            btnsimpan.BackColor = Color.MediumTurquoise;
            btnsimpan.Location = new Point(59, 528);
            btnsimpan.Name = "btnsimpan";
            btnsimpan.Size = new Size(122, 23);
            btnsimpan.TabIndex = 12;
            btnsimpan.Text = "simpan";
            btnsimpan.UseVisualStyleBackColor = false;
            btnsimpan.Click += btnsimpan_Click;
            // 
            // btnreset
            // 
            btnreset.BackColor = Color.LightPink;
            btnreset.Location = new Point(214, 528);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(89, 23);
            btnreset.TabIndex = 13;
            btnreset.Text = "reset";
            btnreset.UseVisualStyleBackColor = false;
            btnreset.Click += btnreset_Click;
            // 
            // btnkeluar
            // 
            btnkeluar.BackColor = Color.FromArgb(128, 255, 128);
            btnkeluar.Location = new Point(335, 528);
            btnkeluar.Name = "btnkeluar";
            btnkeluar.Size = new Size(75, 23);
            btnkeluar.TabIndex = 14;
            btnkeluar.Text = "keluar";
            btnkeluar.UseVisualStyleBackColor = false;
            // 
            // rbjkL
            // 
            rbjkL.AutoSize = true;
            rbjkL.Location = new Point(208, 218);
            rbjkL.Name = "rbjkL";
            rbjkL.Size = new Size(67, 19);
            rbjkL.TabIndex = 15;
            rbjkL.TabStop = true;
            rbjkL.Text = "Laki laki";
            rbjkL.UseVisualStyleBackColor = true;
            // 
            // rbjkP
            // 
            rbjkP.AutoSize = true;
            rbjkP.Location = new Point(208, 243);
            rbjkP.Name = "rbjkP";
            rbjkP.Size = new Size(86, 19);
            rbjkP.TabIndex = 16;
            rbjkP.TabStop = true;
            rbjkP.Text = "Perempuan";
            rbjkP.UseVisualStyleBackColor = true;
            // 
            // cbKeahlian1
            // 
            cbKeahlian1.AutoSize = true;
            cbKeahlian1.Location = new Point(208, 289);
            cbKeahlian1.Name = "cbKeahlian1";
            cbKeahlian1.Size = new Size(93, 19);
            cbKeahlian1.TabIndex = 17;
            cbKeahlian1.Text = "Programmer";
            cbKeahlian1.UseVisualStyleBackColor = true;
            // 
            // cbKeahlian2
            // 
            cbKeahlian2.AutoSize = true;
            cbKeahlian2.Location = new Point(302, 289);
            cbKeahlian2.Name = "cbKeahlian2";
            cbKeahlian2.Size = new Size(77, 19);
            cbKeahlian2.TabIndex = 18;
            cbKeahlian2.Text = "Gammers";
            cbKeahlian2.UseVisualStyleBackColor = true;
            // 
            // cbKeahlian3
            // 
            cbKeahlian3.AutoSize = true;
            cbKeahlian3.Location = new Point(395, 289);
            cbKeahlian3.Name = "cbKeahlian3";
            cbKeahlian3.Size = new Size(72, 19);
            cbKeahlian3.TabIndex = 19;
            cbKeahlian3.Text = "Designer";
            cbKeahlian3.UseVisualStyleBackColor = true;
            // 
            // cbKeahlian4
            // 
            cbKeahlian4.AutoSize = true;
            cbKeahlian4.Location = new Point(473, 289);
            cbKeahlian4.Name = "cbKeahlian4";
            cbKeahlian4.Size = new Size(92, 19);
            cbKeahlian4.TabIndex = 20;
            cbKeahlian4.Text = "Data Analyst";
            cbKeahlian4.UseVisualStyleBackColor = true;
            // 
            // cbKonfirpass
            // 
            cbKonfirpass.AutoSize = true;
            cbKonfirpass.Location = new Point(208, 440);
            cbKonfirpass.Name = "cbKonfirpass";
            cbKonfirpass.Size = new Size(133, 19);
            cbKonfirpass.TabIndex = 21;
            cbKonfirpass.Text = "Tampilkan password";
            cbKonfirpass.UseVisualStyleBackColor = true;
            cbKonfirpass.CheckedChanged += cbKonfirpass_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(852, 606);
            Controls.Add(cbKonfirpass);
            Controls.Add(cbKeahlian4);
            Controls.Add(cbKeahlian3);
            Controls.Add(cbKeahlian2);
            Controls.Add(cbKeahlian1);
            Controls.Add(rbjkP);
            Controls.Add(rbjkL);
            Controls.Add(btnkeluar);
            Controls.Add(btnreset);
            Controls.Add(btnsimpan);
            Controls.Add(tbKonfirpass);
            Controls.Add(tbPass);
            Controls.Add(tbumur);
            Controls.Add(tbemail);
            Controls.Add(tbnama);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Validasi";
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
        private TextBox tbnama;
        private TextBox tbemail;
        private TextBox tbumur;
        private TextBox tbPass;
        private TextBox tbKonfirpass;
        private Button btnsimpan;
        private Button btnreset;
        private Button btnkeluar;
        private RadioButton rbjkL;
        private RadioButton rbjkP;
        private CheckBox cbKeahlian1;
        private CheckBox cbKeahlian2;
        private CheckBox cbKeahlian3;
        private CheckBox cbKeahlian4;
        private CheckBox cbKonfirpass;
    }
}
