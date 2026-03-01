using CryptoProject.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CryptoProject.Services
{
    internal class CryptoService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

    
        private readonly string _apiKey = "YOUR_API_KEY";

        public async Task<Dictionary<string, CryptoDetail>> GetPopulerCryptosAsync()
        {
            string popCoinler = "bitcoin,ethereum,solana,ripple,cardano";

            string url = $"https://api.coingecko.com/api/v3/simple/price?ids={popCoinler}&vs_currencies=usd&include_24hr_change=true&x_cg_demo_api_key={_apiKey}";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<Dictionary<string, CryptoDetail>>(jsonResponse);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<System.Collections.Generic.List<CoinListesi>> GetTop100CoinsAsync()
        {
            string url = $"https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=100&page=1&x_cg_demo_api_key={_apiKey}";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<System.Collections.Generic.List<CoinListesi>>(jsonResponse);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CryptoDetail> GetCryptoDataAsync(string coinAdi)
        {
            string arananCoin = coinAdi.ToLower();

            
            string url = $"https://api.coingecko.com/api/v3/simple/price?ids={arananCoin}&vs_currencies=usd&include_24hr_change=true&x_cg_demo_api_key={_apiKey}";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var ayrilmisVeri = JsonSerializer.Deserialize<Dictionary<string, CryptoDetail>>(jsonResponse);

                if (ayrilmisVeri != null && ayrilmisVeri.ContainsKey(arananCoin))
                {
                    return ayrilmisVeri[arananCoin];
                }

                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
