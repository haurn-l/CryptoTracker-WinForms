using System;
using System.Drawing;
using System.Windows.Forms;
using CryptoProject.Services;

namespace CryptoProject
{
    public partial class Form1 : Form
    {
        private readonly CryptoService _cryptoService = new CryptoService();

        public Form1()
        {
            InitializeComponent();
        }

        // 1. FORM AÇILDIĞINDA (Tasarım ekranında boş bir yere çift tıklayarak bu metodu oluşturabilirsin)
        private async void Form1_Load(object sender, EventArgs e)
        {
            // Tablonun sütunlarını manuel oluşturuyoruz
            dgvKriptoListe.ColumnCount = 3;
            dgvKriptoListe.Columns[0].Name = "Kripto Adı";
            dgvKriptoListe.Columns[1].Name = "Anlık Değer";
            dgvKriptoListe.Columns[2].Name = "Değişim (24S)";

            // Tablo tasarım ayarları (Hacker teması)
            dgvKriptoListe.ForeColor = Color.White;
            dgvKriptoListe.DefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
            dgvKriptoListe.RowHeadersVisible = false; // Soldaki gereksiz ok işaretini gizler
            var top100Coin = await _cryptoService.GetTop100CoinsAsync();
            if (top100Coin != null)
            {
                cmbPopuler.DataSource = top100Coin;
                cmbPopuler.DisplayMember = "Ad";
                cmbPopuler.ValueMember = "Id";
                cmbPopuler.SelectedIndex = -1;       // Başlangıçta boş bırak

                cmbPopuler.Text = "⭐ Popüler 100 Coin...";
            }

            txtArama.PlaceholderText = "🔍 Coin adı arayın (Örn: dogecoin)...";

            // Verileri çek ve zamanlayıcıyı başlat
            TabloyuGuncelle();
            tmrYenile.Start();
        }

        // 2. VERİLERİ ÇEKİP TABLOYA DOLDURAN ASENKRON METOT
        private async void TabloyuGuncelle()
        {
            var veriler = await _cryptoService.GetPopulerCryptosAsync();

            if (veriler != null)
            {
                dgvKriptoListe.Rows.Clear(); // Tabloyu temizle

                foreach (var item in veriler)
                {
                    string isim = item.Key.ToUpper();
                    string fiyat = $"${item.Value.Fiyat:N2}";

                    // Artıysa başına + koy, eksiyse zaten kendi - işaretiyle gelir
                    string degisim = item.Value.Degisim24Saat > 0
                        ? $"+%{item.Value.Degisim24Saat:N2}"
                        : $"%{item.Value.Degisim24Saat:N2}";

                    // Satırı ekle ve indeksini al
                    int satirIndex = dgvKriptoListe.Rows.Add(isim, fiyat, degisim);

                    // İŞİN SİHRİ: Sadece 'Değişim' sütununu yeşil veya kırmızı yap!
                    if (item.Value.Degisim24Saat >= 0)
                    {
                        dgvKriptoListe.Rows[satirIndex].Cells[2].Style.ForeColor = Color.LimeGreen;
                        dgvKriptoListe.Rows[satirIndex].Cells[2].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else
                    {
                        dgvKriptoListe.Rows[satirIndex].Cells[2].Style.ForeColor = Color.Red;
                        dgvKriptoListe.Rows[satirIndex].Cells[2].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                }
            }
        }

        // 3. TİMER HER 30 SANİYEDE BİR ÇALIŞTIĞINDA (Tasarım ekranındaki Timer'a çift tıklayarak oluştur)
        private void tmrYenile_Tick(object sender, EventArgs e)
        {
            TabloyuGuncelle();
        }

        // Senin arama butonun (Burası aynı kalıyor, dokunmana gerek yok)
        private void btnAra_Click(object sender, EventArgs e)
        {
            string arananCoin = txtArama.Text.Trim();

            if (string.IsNullOrWhiteSpace(arananCoin))
            {
                MessageBox.Show("Lütfen bir coin adı giriniz! (Örn: bitcoin)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form2 detaySayfasi = new Form2(this, arananCoin);
            detaySayfasi.Show();

            // --- UX TEMİZLİĞİ: Geri döndüğümüzde buralar pırıl pırıl olsun! ---
            txtArama.Clear();
            cmbPopuler.SelectedIndex = -1;
            cmbPopuler.Text = "⭐ Popüler 100 Coin...";

            this.Hide();
        }

        private void cmbPopuler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPopuler.SelectedValue is string secilenId)
            {
                txtArama.Text = secilenId;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}