# Yaz Okulu Ders Kayıt Sistemi

Öğrencilerin yaz okulu derslerine kontenjana göre kaydolduğu, öğretmenlerin ders, not ve duyuruları yönettiği web uygulaması. Üniversitedeki Proje-1 dersi için hazırladım.

Projenin temeli [Enes-ets34/OgrenciBilgiSistemiWEB](https://github.com/Enes-ets34/OgrenciBilgiSistemiWEB) adlı öğrenci bilgi sistemidir. Ben bunu yaz okulu ders kayıt sistemine uyarladım. Bu depoda benim eklediğim sayfaların kodu ve uygulamanın ekran görüntüleri var, temel projenin kodu kendi deposundadır.

## Eklediğim sayfalar

| Sayfa | Ne yapar? |
|---|---|
| `OgrenciDersKaydı.aspx` | Dersleri kontenjanlarıyla listeler ve öğrenciyi seçtiği derse kaydeder. Her kayıtta kontenjan bir azalır. Dolu derse kayıt yapılmaz, aynı ders iki kez seçilemez. |
| `OgrenciDersler.aspx` | Öğrencinin kayıtlı olduğu dersleri gösterir. |
| `OgrenciBul.aspx` | Öğretmenin öğrenciyi adıyla veya numarasıyla aramasını sağlar. |

Kodlar `sayfalar/` klasöründedir.

## Ekran görüntüleri

### Ders kaydı

![Ders kaydı](docs/ders-kaydi.png)

### Kayıtlı dersler

![Kayıtlı dersler](docs/kayitli-dersler.png)

### Öğrenci bul

![Öğrenci bul](docs/ogrenci-bul.png)

### Öğretmen paneli: ders listesi

![Ders listesi](docs/ders-listesi.png)

### Giriş

![Giriş](docs/giris.png)

## Kullanılan teknolojiler

C#, ASP.NET Web Forms, SQL Server, ADO.NET, Bootstrap, HTML, CSS
