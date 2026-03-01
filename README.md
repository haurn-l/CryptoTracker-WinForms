\# 🚀 Kripto Takip Merkezi (Crypto Tracker WFA)



Bu proje, C# Windows Forms (WFA) kullanılarak geliştirilmiş, gerçek zamanlı kripto para piyasası verilerini takip etmeyi sağlayan modern bir masaüstü uygulamasıdır. 



Uygulama, \*\*CoinGecko API\*\* altyapısını kullanarak anlık fiyat ve 24 saatlik değişim oranlarını çeker. Arka planda `async/await` mimarisi kullanıldığı için veri çekilirken arayüzde (UI) donma veya takılma yaşanmaz. Kod mimarisi `Models` (DTO) ve `Services` katmanlarına ayrılarak "Clean Code" prensiplerine uygun olarak tasarlanmıştır.



\## 🌟 Öne Çıkan Özellikler



\* \*\*Canlı Dashboard:\*\* Popüler kripto paraların anlık değerlerini ve 24 saatlik değişimlerini gösteren, her 30 saniyede bir otomatik güncellenen DataGridView tablosu.

\* \*\*Dinamik Renklendirme:\*\* Değer artışlarında yeşil, düşüşlerinde kırmızı yanan akıllı borsa ekranı tasarımı.

\* \*\*Akıllı Arama ve Filtreleme:\*\* İster arama çubuğuna (TextBox) özgürce coin adı yazın, isterseniz de API'den anlık çekilen "En Popüler 100 Coin" (Top 100) açılır menüsünden (ComboBox) hızlı seçim yapın.

\* \*\*Gelişmiş UX (Kullanıcı Deneyimi):\*\* Google tarzı silik yönlendirme yazıları (Placeholder), otomatik tamamlama ve sayfalar arası pürüzsüz geçiş (Routing) özellikleri.



\## 🛠️ Kullanılan Teknolojiler



\* \*\*C# / .NET (Windows Forms App)\*\*

\* \*\*Asenkron Programlama (`HttpClient`, `Task`)\*\*

\* \*\*JSON Serileştirme (`System.Text.Json`)\*\*

\* \*\*CoinGecko REST API\*\*



\## ⚙️ Kurulum ve API Key Kullanımı



Bu projeyi yerel bilgisayarınızda (Local) çalıştırmak için bir \*\*CoinGecko API Anahtarına\*\* ihtiyacınız vardır. Kurulumu şu adımlarla yapabilirsiniz:



1\. Bu depoyu bilgisayarınıza klonlayın.

2\. \[CoinGecko API](https://www.coingecko.com/en/api) adresine gidin ve ücretsiz bir hesap oluşturun.

3\. Geliştirici panelinden kendinize ücretsiz bir \*\*Demo API Key\*\* oluşturun.

4\. Visual Studio'da projeyi açın ve `Services/CryptoService.cs` dosyasının içine girin.

5\. Sınıfın en üstünde bulunan `\_apiKey` değişkeninin içine kendi anahtarınızı yapıştırın:

&nbsp;  ```csharp

&nbsp;  private readonly string \_apiKey = "BURAYA\_KENDI\_API\_ANAHTARINIZI\_YAZIN";

