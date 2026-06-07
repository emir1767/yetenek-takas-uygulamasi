
using System.Net;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. BACKEND: Verileri geçici olarak tutacağımız hafıza (List)
var veriListesi = new List<YetenekTalebi>
{
    new ("Ahmet Yılmaz", "C# Programlama", "İngilizce Konuşma"),
    new ("Zeynep Kaya", "Gitar Çalmak", "Python ile Yapay Zeka")
};

// 2. FRONTEND + BACKEND: Tarayıcı ilk açıldığında çalışacak kısım (GET İsteği)
app.MapGet("/", () =>
{
    // Listemizdeki verileri tek tek HTML tablosunun satırlarına (<tr><td>) çeviriyoruz
    // Güvenlik için HtmlEncode kullanarak XSS saldırılarını engelliyoruz
    var tabloSatirlari = string.Join("", veriListesi.Select(eleman => 
        $"<tr>" +
        $"<td>{WebUtility.HtmlEncode(eleman.Isim)}</td>" +
        $"<td>{WebUtility.HtmlEncode(eleman.Verilecek)}</td>" +
        $"<td>{WebUtility.HtmlEncode(eleman.Alinacak)}</td>" +
        $"</tr>"));

    // Tarayıcıya göndereceğimiz HTML ve CSS kodlarımız
    var htmlKodlari = $@"
    <!DOCTYPE html>
    <html lang='tr'>
    <head>
        <meta charset='UTF-8'>
        <title>Yetenek Takas Platformu</title>
        <style>
            body {{ font-family: sans-serif; background-color: #f0f2f5; padding: 40px; }}
            .kutu {{ max-width: 500px; background: white; padding: 20px; border-radius: 8px; margin: 0 auto; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
            h2 {{ text-align: center; color: #333; }}
            input {{ width: 95%; padding: 10px; margin-bottom: 15px; border: 1px solid #ccc; border-radius: 4px; }}
            button {{ width: 100%; padding: 12px; background: #2b78e4; color: white; border: none; border-radius: 4px; cursor: pointer; font-size: 16px; }}
            button:hover {{ background: #1a5ab5; }}
            table {{ width: 100%; margin-top: 30px; border-collapse: collapse; }}
            th, td {{ border: 1px solid #ddd; padding: 10px; text-align: left; }}
            th {{ background: #2b78e4; color: white; }}
        </style>
    </head>
    <body>
        <div class='kutu'>
            <h2>🔄 Yetenek Takas Formu</h2>
            
            <!-- Form Gönderme Alanı -->
            <form action='/veriyi-kaydet' method='POST'>
                <label>Adınız Soyadınız:</label>
                <input type='text' name='formIsim' required>

                <label>Öğretebileceğiniz Yetenek:</label>
                <input type='text' name='formVerilecek' required>

                <label>Öğrenmek İstediğiniz Yetenek:</label>
                <input type='text' name='formAlinacak' required>

                <button type='submit'>Listeye Ekle</button>
            </form>

            <!-- Verilerin Listelendiği Tablo -->
            <table>
                <thead>
                    <tr>
                        <th>İsim</th>
                        <th>Verilecek</th>
                        <th>Aranan</th>
                    </tr>
                </thead>
                <tbody>
                    {tabloSatirlari}
                </tbody>
            </table>
        </div>
    </body>
    </html>";

    // Oluşturduğumuz HTML'i tarayıcıya "text/html" formatında gönderiyoruz
    return Results.Content(htmlKodlari, "text/html", System.Text.Encoding.UTF8);
});

// 3. BACKEND: Formdaki "Listeye Ekle" butonuna basılınca çalışacak kısım (POST İsteği)
app.MapPost("/veriyi-kaydet", async (HttpContext context) =>
{
    // Formun içine yazılan yazıları text kutularının "name" özelliklerinden yakalıyoruz
    var formVerileri = await context.Request.ReadFormAsync();
    string gelenIsim = formVerileri["formIsim"];
    string gelenVerilecek = formVerileri["formVerilecek"];
    string gelenAlinacak = formVerileri["formAlinacak"];

    // Eğer kutular boş değilse, yukarıdaki listenin içine yeni bir kayıt olarak ekliyoruz
    if (!string.IsNullOrWhiteSpace(gelenIsim))
    {
        veriListesi.Add(new YetenekTalebi(gelenIsim, gelenVerilecek, gelenAlinacak));
    }

    // Ekleme bittikten sonra sayfayı otomatik olarak yenileyip ana sayfaya yönlendiriyoruz
    context.Response.Redirect("/");
});

app.Run();

// Verilerin şablonunu belirleyen minik C# yapısı (Model)
public record YetenekTalebi(string Isim, string Verilecek, string Alinacak);