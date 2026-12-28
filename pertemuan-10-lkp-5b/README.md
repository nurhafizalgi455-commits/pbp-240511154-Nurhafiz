# LKP 5B — Aplikasi Kalkulator Desktop (C# WPF)

Tugas Pertemuan 10 mata kuliah **Pemrograman Berbasis Platform** berupa aplikasi kalkulator desktop berbasis **C# WPF (.NET 8.0)**.

## Identitas Mahasiswa

- **Nama:** Nurhafiz Alghifari
- **NIM:** 240511154
- **Kelas:** TI24F
- **Program Studi:** Teknik Informatika — Universitas Muhammadiyah Cirebon (UMC)

## Fitur Aplikasi

- Operasi aritmatika dasar: penjumlahan (`+`), pengurangan (`−`), perkalian (`×`), dan pembagian (`÷`)
- Operasi tambahan: persen (`%`), pangkat dua (`x²`), akar kuadrat (`√x`), kebalikan (`1/x`), dan ubah tanda (`±`)
- Kontrol input: `C` (hapus semua), `CE` (hapus angka aktif), dan `⌫` (hapus satu digit)
- Operasi berantai (misalnya `5 + 3 × 2 =`) dan pengulangan `=` terakhir
- Panel **Riwayat** perhitungan yang dapat dibuka/ditutup serta dibersihkan
- Validasi error: pembagian dengan nol, akar kuadrat bilangan negatif, dan *overflow*
- Format desimal menggunakan `CultureInfo.InvariantCulture` agar konsisten di semua pengaturan bahasa Windows
- Dukungan penuh pintasan keyboard

## Teknologi

- **Bahasa:** C#
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Runtime:** .NET 8.0 (`net8.0-windows`)
- **Editor:** Visual Studio Code (C# Dev Kit)

## Struktur Folder

```text
pertemuan-10-lkp-5b/
├── App.xaml
├── App.xaml.cs
├── KalkulatorWPF.csproj
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── .gitignore
└── README.md
```

## Cara Menjalankan

Pastikan **.NET 8.0 SDK** sudah terpasang di Windows, lalu jalankan perintah berikut di terminal PowerShell:

```powershell
cd pertemuan-10-lkp-5b
dotnet restore
dotnet run
```

## Pintasan Keyboard

| Tombol | Fungsi |
| :--- | :--- |
| `0`–`9` | Input angka |
| `.` atau `,` | Titik desimal |
| `+`, `-`, `*`, `/` | Operasi aritmatika |
| `%` | Persen |
| `Enter` atau `=` | Hitung hasil |
| `Backspace` | Hapus satu karakter terakhir |
| `Delete` | Clear Entry (`CE`) |
| `Escape` | Clear All (`C`) |
