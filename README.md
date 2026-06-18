# PındıkOS 2 🖥️

Windows 11 tasarımı ve özelliklerine sahip masaüstü uygulaması. Tek bir EXE dosyası olarak çalışan, tam işlevli bir OS simülasyonu!

## Özellikler ✨

- 🎨 Windows 11 tasarımı ve teması
- 📂 Dosya yöneticisi (Klasörler, Dosyalar)
- ⭐ Başlat menüsü (Pinlenmiş uygulamalar)
- 🎯 Görev çubuğu (Taskbar)
- 📝 Uygulamalar:
  - Not Defteri
  - Hesap Makinesi
  - Resim Görüntüleyicisi
  - Ayarlar Paneli
- 🎪 Masaüstü Widget'ları
- ⏰ Saat ve Tarih
- 🔊 Bildirim Sistemi
- 🎨 Tema Ayarları
- 📦 Tek EXE dosyası olarak çalışıyor

## Teknoloji 🛠️

- **Dil:** C# (.NET)
- **Framework:** WPF (Windows Presentation Foundation)
- **.NET Version:** .NET 6.0+

## Nasıl Çalıştırılır ▶️

1. Projeyi derle:
```bash
dotnet build
```

2. Uygulamayı çalıştır:
```bash
dotnet run
```

3. Release build oluştur (EXE):
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

## Gereksinimler 📋

- .NET 6.0 SDK veya üstü
- Windows 10/11 (WPF uyumlu sistem)

## Proje Yapısı 📁

```
pindikos2/
├── PindikOS2.csproj
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Models/
│   ├── Application.cs
│   └── Widget.cs
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── FileManagerViewModel.cs
│   └── NotebookViewModel.cs
├── Views/
│   ├── Taskbar.xaml
│   ├── StartMenu.xaml
│   ├── FileManager.xaml
│   ├── Notepad.xaml
│   ├── Calculator.xaml
│   └── Settings.xaml
└── Resources/
    └── Styles.xaml
```

## Geliştirici 👨‍💻

Limon202223

## Lisans 📄

MIT License