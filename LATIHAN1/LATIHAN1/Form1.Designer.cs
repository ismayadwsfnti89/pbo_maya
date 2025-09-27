namespace LATIHAN1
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
            btnKlik1 = new Button();
            btnKlik2 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 36);
            label1.Name = "label1";
            label1.Size = new Size(135, 15);
            label1.TabIndex = 0;
            label1.Text = "Klik tombol dibawah ini!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(354, 48);
            label2.Name = "label2";
            label2.Size = new Size(130, 15);
            label2.TabIndex = 1;
            label2.Text = "Klik tombol disamping!";
            label2.Click += btnKlikSaya2_Click;
            // 
            // btnKlik1
            // 
            btnKlik1.Location = new Point(490, 40);
            btnKlik1.Name = "btnKlik1";
            btnKlik1.Size = new Size(75, 30);
            btnKlik1.TabIndex = 2;
            btnKlik1.Text = "Klik saya!";
            btnKlik1.UseVisualStyleBackColor = true;
            btnKlik1.Click += btnKlik1_Click;
            // 
            // btnKlik2
            // 
            btnKlik2.Location = new Point(62, 63);
            btnKlik2.Name = "btnKlik2";
            btnKlik2.Size = new Size(75, 27);
            btnKlik2.TabIndex = 3;
            btnKlik2.Text = "Klik saya!";
            btnKlik2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(588, 48);
            label3.Name = "label3";
            label3.Size = new Size(19, 15);
            label3.TabIndex = 4;
            label3.Text = "....";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(btnKlik2);
            Controls.Add(btnKlik1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form Hello";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnKlik1;
        private Button btnKlik2;
        private Label label3;
    }
}
