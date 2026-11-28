# Rüzgâr Postası

Dağlar arasında geçen özgün bir uçuş oyunu. Kuşu engellerin arasından geçir ve her geçişte bir puan kazan.

## Teknolojiler

C# ve .NET 10. Windows Forms, GDI+ ve WinForms Timer.

## Kurulum ve çalıştırma

Windows'ta .NET 10 SDK ve Git kurulu olmalı. PowerShell'de şu komutları çalıştır.

```powershell
git clone https://github.com/nedim512/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet restore
dotnet run --project FlappyBird.csproj
```

Visual Studio'da çalıştırmak için .NET masaüstü geliştirme iş yüküyle `FlappyBird.csproj` dosyasını aç ve F5'e bas.

## Temel özellikler

- **Boşluk** ile uç. Tuşu bırakıp tekrar basarak yeni bir kanat vuruşu yap.
- **R** veya **Yeni oyun** ile skoru ve sahneyi sıfırla.
- Oyun alanı pencere oranına göre ölçeklenir. Engel, zemin ve üst kenar çarpışmaları oyunu bitirir.
- `Flight` hareketi, çarpışmayı ve skoru yönetir. `MainForm` çizim ve klavye olaylarını işler.

## Ekran görüntüleri

![Başlangıç ekranı](docs/01.png)

![Küçültülmüş pencerede skor ve oyun sonu](docs/02.png)

## Bilinen sınırlamalar ve geliştirme notları

Skor her engel için bir kez artar. En yüksek skor diske yazılmaz. Yerel testte kalkış, iki engel, skor, engel ve zemin çarpışmaları, yeniden başlatma ve küçültülen pencerede görüntü doğrulandı.

## Öğrenci

Nedim İSA · 250541621

