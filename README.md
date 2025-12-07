# Program Kasir Sederhana

## 📝 Overview

Program Kasir Sederhana adalah aplikasi desktop berbasis Windows Forms yang dibangun menggunakan Visual Basic .NET (VB.NET) dengan .NET 8.0. Aplikasi ini dirancang untuk membantu proses transaksi kasir dengan antarmuka yang intuitif dan mudah digunakan.

Ini merupakan proyek UTS untuk mata kuliah Pemrograman Visual di UNSIA.

- Nama: Dimar Hanung Prakoso
- NIM: 250401010038
- Kelas: IF103

\*Proyek ini dibantu AI, namun tetap ada campur tangan saya dalam perancangan dan pengembangan aplikasi.

## ✨ Fitur Utama

- **Input Data Barang**: Memasukkan nama barang, harga satuan, dan jumlah barang
- **Perhitungan Otomatis**: Menghitung total harga secara otomatis
- **Manajemen Pembayaran**: Menghitung kembalian berdasarkan uang bayar
- **Struk Pembelian**: Menampilkan struk pembelian yang lengkap dengan tanggal dan waktu transaksi
- **Validasi Input**:
  - Validasi input angka untuk harga dan jumlah
  - Mencegah input data kosong
  - Memastikan nilai harga dan jumlah lebih dari 0
  - Validasi kecukupan uang bayar
- **Format Rupiah**: Menampilkan nilai mata uang dalam format Rupiah (Rp.)
- **Navigasi Keyboard**: Mendukung navigasi dengan tombol Enter antar field
- **Tombol Reset**: Membersihkan semua input untuk transaksi baru
- **Konfirmasi Keluar**: Dialog konfirmasi sebelum keluar dari aplikasi

## 🛠️ Teknologi yang Digunakan

- **Bahasa Pemrograman**: Visual Basic .NET (VB.NET)
- **Framework**: .NET 8.0
- **UI Framework**: Windows Forms
- **IDE**: Visual Studio 2022

## 📋 Prasyarat

Sebelum menjalankan aplikasi ini, pastikan sistem Anda memenuhi persyaratan berikut:

1. **Sistem Operasi**: Windows 10/11 (64-bit)
2. **.NET SDK**: .NET 8.0 SDK atau lebih baru
   - Download dari: https://dotnet.microsoft.com/download/dotnet/8.0
3. **Visual Studio 2022** (opsional, untuk development):
   - Community Edition atau lebih tinggi
   - Workload: .NET desktop development

## 🚀 Cara Instalasi

### Metode 1: Menjalankan dari Source Code

1. **Clone atau Download Repository**

   ```bash
   git clone <repository-url>
   cd uts_pv
   ```

2. **Verifikasi Instalasi .NET**

   ```bash
   dotnet --version
   ```

   Pastikan versi menampilkan 8.0.x atau lebih baru

3. **Restore Dependencies**

   ```bash
   cd uts_pv
   dotnet restore
   ```

4. **Build Aplikasi**

   ```bash
   dotnet build
   ```

5. **Jalankan Aplikasi**
   ```bash
   dotnet run
   ```

### Metode 2: Menggunakan Visual Studio

1. Buka **Visual Studio 2022**
2. Klik **File** -> **Open** -> **Project/Solution**
3. Navigasi ke folder proyek dan pilih file `uts_pv.sln` atau `uts_pv.vbproj`
4. Tunggu hingga Visual Studio memuat proyek
5. Tekan **F5** atau klik tombol **Start** untuk menjalankan aplikasi

## 📖 Cara Penggunaan

<!-- Image to /docs/images/demo.png -->

[![Demo Aplikasi](docs/images/demo.png)](docs/images/demo.png)

### Melakukan Transaksi

1. **Masukkan Data Barang**:

   - Isi **Nama Barang** (contoh: "Buku Tulis")
   - Isi **Harga Satuan** (contoh: 5000)
   - Isi **Jumlah** (contoh: 3)

2. **Masukkan Uang Bayar**:

   - Isi jumlah uang yang dibayarkan pelanggan

3. **Klik Tombol HITUNG**:

   - Atau tekan **Enter** setelah mengisi uang bayar
   - Total harga akan dihitung otomatis
   - Kembalian akan ditampilkan
   - Struk pembelian akan muncul di sebelah kanan

4. **Struk Pembelian**:
   - Menampilkan tanggal dan waktu transaksi
   - Detail barang dan harga
   - Total pembayaran dan kembalian

### Tombol-Tombol Kontrol

- **HITUNG**: Menghitung total harga dan kembalian, serta menampilkan struk
- **ULANG**: Membersihkan semua input untuk memulai transaksi baru
- **KELUAR**: Keluar dari aplikasi (akan muncul konfirmasi)

### Tips Penggunaan

- Gunakan tombol **Tab** atau **Enter** untuk berpindah antar field dengan cepat
- Field harga hanya menerima angka dan titik desimal
- Field jumlah hanya menerima angka bulat
- Total harga dan kembalian akan ditampilkan dalam format Rupiah

## 📁 Struktur Proyek

```
uts_pv/
├── uts_pv/
│   ├── Form1.vb                    # Logic utama aplikasi
│   ├── Form1.Designer.vb           # Design UI form
│   ├── Form1.resx                  # Resources form
│   ├── ApplicationEvents.vb        # Event handler aplikasi
│   ├── My Project/
│   │   ├── Application.myapp       # Konfigurasi aplikasi
│   │   └── Application.Designer.vb # Auto-generated code
│   └── uts_pv.vbproj              # File project
```

## 🖥️ Antarmuka Aplikasi

Aplikasi ini memiliki tampilan yang bersih dan terorganisir dengan:

- **Panel Input** (kiri): Form untuk memasukkan data transaksi
- **Panel Struk** (kanan): Menampilkan struk pembelian
- **Tombol Kontrol** (bawah): Tombol Hitung, Ulang, dan Keluar dengan warna yang berbeda

### Warna Tema

- **Tombol Hitung**: Hijau (untuk aksi utama)
- **Tombol Ulang**: Oranye (untuk reset)
- **Tombol Keluar**: Merah (untuk exit)
- **Total Harga**: Background kuning muda
- **Kembalian**: Background hijau muda

## 🔧 Troubleshooting

### Program Tidak Bisa Dijalankan

**Masalah**: Error saat menjalankan `dotnet run`

- **Solusi**: Pastikan .NET 8.0 SDK sudah terinstal dengan benar
- Jalankan: `dotnet --list-sdks` untuk melihat SDK yang terinstal

### Visual Studio Tidak Bisa Membuka Project

**Masalah**: Project tidak bisa dibuka di Visual Studio

- **Solusi**: Pastikan Visual Studio 2022 sudah diinstal dengan workload ".NET desktop development"
- Update Visual Studio ke versi terbaru

### Aplikasi Crash Saat Dijalankan

**Masalah**: Aplikasi crash atau tidak merespons

- **Solusi**:
  - Rebuild project: `dotnet clean` kemudian `dotnet build`
  - Cek apakah ada update Windows yang pending

---

**Selamat menggunakan Program Kasir Sederhana! 🎉**
