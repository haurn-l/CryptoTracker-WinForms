using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CryptoProject.Models
{
    internal class CryptoDetail
    {
        // Fiyat verisini alıyoruz (CoinGecko ondalıklı sayılar gönderdiği için decimal veya double kullanırız)
        [JsonPropertyName("usd")]
        public decimal Fiyat { get; set; }

        // 24 saatlik değişim yüzdesini alıyoruz
        [JsonPropertyName("usd_24h_change")]
        public double Degisim24Saat { get; set; }
    }
}
