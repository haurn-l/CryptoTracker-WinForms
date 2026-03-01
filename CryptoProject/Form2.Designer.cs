namespace CryptoProject
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGeri = new Button();
            lblBaslik = new Label();
            lblFiyat = new Label();
            lblDegisim = new Label();
            SuspendLayout();
            // 
            // btnGeri
            // 
            btnGeri.BackColor = SystemColors.ActiveCaption;
            btnGeri.FlatStyle = FlatStyle.Popup;
            btnGeri.Location = new Point(34, 36);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(50, 50);
            btnGeri.TabIndex = 0;
            btnGeri.Text = "< GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.FromArgb(0, 0, 64);
            lblBaslik.Font = new Font("Segoe UI", 50F);
            lblBaslik.ForeColor = Color.Yellow;
            lblBaslik.Location = new Point(284, 71);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(322, 89);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "COIN ADI";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.BackColor = Color.FromArgb(0, 0, 64);
            lblFiyat.Font = new Font("Segoe UI", 25F);
            lblFiyat.ForeColor = Color.Cyan;
            lblFiyat.Location = new Point(507, 173);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(99, 46);
            lblFiyat.TabIndex = 2;
            lblFiyat.Text = "$0.00";
            // 
            // lblDegisim
            // 
            lblDegisim.AutoSize = true;
            lblDegisim.BackColor = Color.FromArgb(0, 0, 64);
            lblDegisim.Font = new Font("Segoe UI", 25F);
            lblDegisim.ForeColor = Color.Lime;
            lblDegisim.Location = new Point(284, 173);
            lblDegisim.Name = "lblDegisim";
            lblDegisim.Size = new Size(109, 46);
            lblDegisim.TabIndex = 3;
            lblDegisim.Text = "%0.00";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(994, 545);
            Controls.Add(lblDegisim);
            Controls.Add(lblFiyat);
            Controls.Add(lblBaslik);
            Controls.Add(btnGeri);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            FormClosed += Form2_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGeri;
        private Label lblBaslik;
        private Label lblFiyat;
        private Label lblDegisim;
    }
}