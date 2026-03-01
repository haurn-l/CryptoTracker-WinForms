namespace CryptoProject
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtArama = new TextBox();
            btnAra = new Button();
            dgvKriptoListe = new DataGridView();
            tmrYenile = new System.Windows.Forms.Timer(components);
            cmbPopuler = new ComboBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKriptoListe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 35F, FontStyle.Bold);
            label1.Location = new Point(202, 9);
            label1.Name = "label1";
            label1.Size = new Size(582, 62);
            label1.TabIndex = 0;
            label1.Text = "KRİPTO TAKİP MERKEZİ";
            label1.Click += label1_Click;
            // 
            // txtArama
            // 
            txtArama.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            txtArama.Location = new Point(567, 115);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(378, 34);
            txtArama.TabIndex = 1;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.Lime;
            btnAra.ForeColor = Color.Black;
            btnAra.Location = new Point(783, 155);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(162, 34);
            btnAra.TabIndex = 2;
            btnAra.Text = "PİYASAYA BAĞLAN";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click;
            // 
            // dgvKriptoListe
            // 
            dgvKriptoListe.AllowUserToAddRows = false;
            dgvKriptoListe.AllowUserToDeleteRows = false;
            dgvKriptoListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKriptoListe.BackgroundColor = SystemColors.ControlDarkDark;
            dgvKriptoListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKriptoListe.Location = new Point(135, 224);
            dgvKriptoListe.Name = "dgvKriptoListe";
            dgvKriptoListe.ReadOnly = true;
            dgvKriptoListe.Size = new Size(717, 154);
            dgvKriptoListe.TabIndex = 3;
            // 
            // tmrYenile
            // 
            tmrYenile.Interval = 30000;
            tmrYenile.Tick += tmrYenile_Tick;
            // 
            // cmbPopuler
            // 
            cmbPopuler.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            cmbPopuler.FormattingEnabled = true;
            cmbPopuler.Location = new Point(25, 113);
            cmbPopuler.Name = "cmbPopuler";
            cmbPopuler.Size = new Size(276, 36);
            cmbPopuler.TabIndex = 4;
            cmbPopuler.SelectedIndexChanged += cmbPopuler_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold);
            label2.ForeColor = Color.Cornsilk;
            label2.Location = new Point(42, 73);
            label2.Name = "label2";
            label2.Size = new Size(243, 37);
            label2.TabIndex = 5;
            label2.Text = "TOP 100 CRYPTO";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(994, 545);
            Controls.Add(label2);
            Controls.Add(cmbPopuler);
            Controls.Add(dgvKriptoListe);
            Controls.Add(btnAra);
            Controls.Add(txtArama);
            Controls.Add(label1);
            Font = new Font("Segoe UI Black", 10F, FontStyle.Bold);
            ForeColor = Color.Yellow;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKriptoListe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtArama;
        private Button btnAra;
        private DataGridView dgvKriptoListe;
        private System.Windows.Forms.Timer tmrYenile;
        private ComboBox cmbPopuler;
        private Label label2;
    }
}
