```markdown
# PROJE RAPORU

**Projenin Amacı:** WinForms teknolojisine bağımlı kalmadan, C# diliyle modern web standartlarında (HTML/CSS) çalışabilen, hafif ve tek dosyalık form tabanlı bir uygulama geliştirmek.

**Nasıl Çalışıyor? (Teknik Detay):**
1. **Veri Depolama:** Uygulama çalıştığı sürece veriler arka planda bir C# `List` yapısında (In-Memory) saklanır.
2. **Arayüz Sunumu (GET):** Kullanıcı siteye girdiğinde C# kodu dinamik bir HTML metni üretir ve bunu tarayıcıya gönderir.
3. **Veri Girişi (POST):** Form doldurulup gönderildiğinde, backend form verilerini yakalar, listeye ekler ve sayfayı günceller.