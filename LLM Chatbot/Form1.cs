using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LLM_Chatbot
{
    public partial class Form1 : Form
    {
        private const string apiKey = "kredi kartı sorunundan dolayı API bos simdilik";
        private const string apiUrl = "https://api.openai.com/v1/chat/completions";
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string soru = txtMesaj.Text;
            if (string.IsNullOrWhiteSpace(soru)) return;

            // 1. Kullanıcının sorusunu ekrana yaz
            rtbChatGecmisi.AppendText("Sen: " + soru + "\n");
            txtMesaj.Clear();

            // 2. Bekliyor mesajı ver (Donmasın diye)
            rtbChatGecmisi.AppendText("Bot yazıyor...\n");

            // 3. API'ye soruyu gönder ve cevabı bekle
            string cevap = await CevapGetir(soru);

            // 4. "Bot yazıyor..." kısmını silmek yerine direkt cevabı ekleyelim
            rtbChatGecmisi.AppendText("Bot: " + cevap + "\n----------------\n");

            // Kutuyu en aşağı kaydır
            rtbChatGecmisi.ScrollToCaret();
        }
        private async Task<string> CevapGetir(string mesaj)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Kimlik kartımızı (Token) gösteriyoruz
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                    // Gönderilecek paket (Model ve Mesaj)
                    var requestData = new
                    {
                        model = "gpt-3.5-turbo", // Hızlı ve ucuz model
                        messages = new[]
                        {
                        new { role = "user", content = mesaj }
                    }
                    };

                    // Paketi JSON'a çevir
                    string jsonBody = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Postacıya ver (POST isteği)
                    var response = await client.PostAsync(apiUrl, content);

                    // Cevabı oku
                    string responseString = await response.Content.ReadAsStringAsync();

                    // Eğer hata varsa (Örn: API key yanlışsa)
                    if (!response.IsSuccessStatusCode) return "Hata: " + response.StatusCode;

                    // Gelen karmaşık JSON içinden sadece cevabı ayıkla
                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseString);
                    string gelenCevap = jsonResponse.choices[0].message.content;

                    return gelenCevap;
                }
            }
            catch (Exception ex)
            {
                return "Bağlantı Hatası: " + ex.Message;
            }
        }
    }
}
