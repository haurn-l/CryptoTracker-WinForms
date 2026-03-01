using CryptoProject.Models;
using CryptoProject.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CryptoProject
{
    public partial class Form2 : Form
    {
     
        private Form _anaMenu;
        private string _coin;
        private readonly CryptoService _cryptoService = new CryptoService();

        
        public Form2(Form anaMenu, string coinAdi)
        {
            InitializeComponent();
            _anaMenu = anaMenu;
            _coin = coinAdi;
        }

        
        private async void Form2_Load(object sender, EventArgs e)
        {
            
            lblBaslik.Text = "Yükleniyor...";
            lblFiyat.Text = "...";
            lblDegisim.Text = "...";

            CryptoDetail veri = await _cryptoService.GetCryptoDataAsync(_coin);

            if (veri != null)
            {
                
                lblBaslik.Text = _coin.ToUpper(); // Başlığı büyültüp yaz
                lblFiyat.Text = $"${veri.Fiyat:N2}"; // Dolar işareti ve 2 küsuratlı
                lblDegisim.Text = $"%{veri.Degisim24Saat:N2}";

               
                if (veri.Degisim24Saat >= 0)
                {
                    lblDegisim.ForeColor = Color.LimeGreen;
                }
                else
                {
                    lblDegisim.ForeColor = Color.Red;
                }
            }
            else
            {
                MessageBox.Show("Coin bulunamadı veya ağ hatası! Lütfen ismi doğru yazdığınızdan emin olun (Örn: ethereum).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGeri_Click(this, EventArgs.Empty); // Geri butonuna programatik olarak bas
            }
        }

       
        private void btnGeri_Click(object sender, EventArgs e)
        {
            _anaMenu.Show(); // Form1'i tekrar göster
            this.Close();    // Bu ekranı tamamen kapat
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            _anaMenu.Show(); // Kullanıcı çarpıdan kapatsa bile ana menü geri gelsin (Hayalet program olmasın)
        }
    }
}
