## Informasi Pribadi

| **Atribut**      | **Detail**               |
|------------------|--------------------------|
| **Nama**         | Ihsan Rangga MMahendra   |
| **NIM**          | 312310494                |
| **Kelas**        | TI.23.A5                 |
| **Mata Kuliah**  | Pemrograman Visual       |

## Deskripsi

Halo! Saya Ihsan Rangga Mahendra, mahasiswa di program studi Teknik Informatika, kelas TI.23.A5. Saya sedang mengikuti mata kuliah **Pemrograman Visual**, yang berfokus pada pengembangan aplikasi menggunakan prinsip-prinsip desain visual untuk menciptakan antarmuka pengguna yang menarik dan fungsional.

Sebagai bagian dari mata kuliah ini, saya mengembangkan beberapa proyek yang memanfaatkan konsep-konsep desain antarmuka visual, serta pengembangan aplikasi berbasis grafis dan multimedia.

## Tujuan dan Fokus Proyek

Dalam mata kuliah **Pemrograman Visual**, saya fokus pada:
- **Desain Antarmuka Pengguna (UI)**: Mempelajari bagaimana merancang antarmuka yang intuitif dan user-friendly.
- **Pemrograman Aplikasi Grafis**: Menggunakan berbagai framework dan alat untuk membuat aplikasi dengan elemen grafis interaktif.
- **Pengembangan Multimedia**: Menyusun elemen-elemen visual dan multimedia yang menyatu dalam aplikasi untuk meningkatkan pengalaman pengguna.

## Keterampilan

| **Keahlian**           | **Detail**                      |
|------------------------|---------------------------------|
| **Bahasa Pemrograman** | JSon, JavaScript, HTML, CSS     |
| **Framework**          | React, Bootstrap, Tkinter       |
| **Alat Desain**        | balsamic                        |
| **Database**           | MongoDB, MySQL                  |

## Kontak

Jika kamu ingin berdiskusi atau memiliki pertanyaan terkait proyek atau mata kuliah ini, jangan ragu untuk menghubungi saya melalui:
- **Email**: [ihsanranggamah@gmail.com]

---

# CoffeShopDb

CoffeShopDb adalah platform layanan manajemen kedai kopi berbasis web yang dirancang untuk membantu pengelola dan pelanggan dalam mengelola aktivitas operasional coffeeshop secara efisien. Sistem ini menyediakan fitur pemesanan menu, pengelolaan stok bahan baku, transaksi penjualan, hingga laporan keuangan secara terintegrasi.

## 1. Setting Web Service dan Configuration Web

Untuk memulai penggunaan CoffeShopDb, pastikan kamu telah melakukan konfigurasi web service dan pengaturan aplikasi dengan benar. Berikut adalah langkah-langkah konfigurasi yang perlu dilakukan:

### 1.1 **Install Dependencies (Untuk Backend dan Frontend)**

- **Backend (ASP.NET)**:
   - Pastikan kamu sudah menginstall **.NET SDK** dan **Runtime** pada mesin kamu.
   - Gunakan perintah berikut untuk menginstall dependensi di sisi backend:
     ```bash
     dotnet restore
     ```
   - Untuk menjalankan server backend, gunakan perintah berikut:
     ```bash
     dotnet run
     ```
   - Pastikan bahwa server ASP.NET berjalan pada `http://localhost:5113` (atau sesuai dengan pengaturan port yang telah dikonfigurasi).

- **Frontend (Bootstrap)**:
   - Proyek ini menggunakan **Bootstrap** untuk desain responsif dan antarmuka pengguna yang ramah.
   - Untuk menjalankan frontend secara lokal, cukup buka file `index.html` di browser atau gunakan server lokal jika ingin lebih interaktif.
   - Untuk menginstall dependensi frontend jika diperlukan:
     ```bash
     npm install
     ```

### 1.2 **Konfigurasi Database dengan MongoDB Compass**

- **Instalasi MongoDB Compass**:
   - Pastikan **MongoDB Compass** sudah terpasang di mesin kamu untuk memanage database.
   - Jika belum, kamu bisa mengunduhnya [di sini](https://www.mongodb.com/products/compass).

- **Pengaturan Database**:
   - Buka file konfigurasi di `config/database.js` dan pastikan untuk mengonfigurasi URI MongoDB kamu.
   - Contoh konfigurasi:
     ```javascript
     const mongoose = require('mongoose');
     mongoose.connect('mongodb://localhost:27017/CoffeShopdb', { useNewUrlParser: true, useUnifiedTopology: true });
     ```

- **Jalankan MongoDB**:
   - Jika menggunakan MongoDB secara lokal, pastikan server MongoDB kamu berjalan dengan perintah:
     ```bash
     mongod
     ```
   - Jika menggunakan MongoDB Atlas, pastikan kamu mendapatkan connection string dan menggantinya di `database.js`.

### 1.3 **Menjalankan Server**

- Setelah konfigurasi di atas selesai, kamu dapat menjalankan server menggunakan perintah:
   ```bash
   dotnet run


2. Nama Project dan Penjelasan Penggunaannya

Nama Project: CoffeShopDB

Penjelasan:

CoffeShopDB adalah aplikasi web yang dirancang untuk membantu pengelola kedai kopi dalam menjalankan operasional secara lebih efisien dan terorganisir. Platform ini memungkinkan pelanggan untuk melakukan pemesanan menu secara online, melihat daftar produk, serta melakukan pembayaran dengan mudah.

Bagi pihak admin atau pengelola, sistem ini menyediakan fitur untuk mengelola data menu, stok bahan, pesanan pelanggan, dan laporan penjualan secara otomatis. Dengan antarmuka yang sederhana dan sistem yang terintegrasi, CoffeShopDB membantu meningkatkan produktivitas karyawan, meminimalkan kesalahan pencatatan, serta memberikan pengalaman terbaik bagi pelanggan dalam menikmati layanan kedai kopi.

Alasan Menggunakan CoffeShopDb:

☕ Otomatisasi Operasional:
Membantu pengelola kedai kopi dalam mengelola pesanan, stok bahan baku, dan transaksi penjualan secara otomatis sehingga mengurangi kesalahan manual dan meningkatkan efisiensi kerja.

📱 Pengalaman Pengguna yang Lebih Baik:
Dengan antarmuka web yang responsif dan mudah digunakan, pelanggan dapat dengan cepat memesan menu, memilih metode pembayaran, dan menikmati layanan yang lebih praktis.

3. Bisnis Proses

Proses bisnis dalam CoffeShopDB meliputi beberapa tahapan penting sebagai berikut:

3.1 Pelanggan Membuat Pesanan

Pelanggan dapat memesan menu kopi atau makanan melalui antarmuka web yang mudah digunakan. Mereka dapat memilih menu, menentukan jumlah pesanan, menambahkan atau menghapus pesanan sebelum checkout catatan khusus (seperti tingkat kemanisan atau jenis susu).

3.2 Konfirmasi dan Pengelolaan Pesanan oleh Admin 

Admin menerima pesanan yang masuk dan melakukan konfirmasi. Sistem secara otomatis mencatat detail pesanan, menghitung total harga,dan alamat pembeli menginformasikan barista untuk mulai menyiapkan pesanan.

3.3 Pembayaran dan Penyelesaian Pesanan

Pelanggan dapat melakukan pembayaran menggunakan berbagai metode yang telah disediakan (misalnya: kartu kredit, transfer bank, pembayaran tunai).


3.4 Pencatatan dan Pelaporan Penjualan

Setiap transaksi yang terjadi akan tersimpan dalam basis data dan dapat diakses oleh admin untuk keperluan pelaporan harian, mingguan, atau bulanan. Laporan ini membantu pengelola menganalisis penjualan dan menentukan strategi bisnis ke depan.

4. Model Data

Model data dalam CoffeShopDB dirancang untuk menyimpan seluruh informasi yang diperlukan dalam pengelolaan pesanan, menu, dan transaksi di kedai kopi. Berikut adalah beberapa model data utama yang digunakan::

4.1 User Model

Menyimpan data pengguna seperti pelanggan, kasir, dan admin.
Berisi informasi seperti nama, email, nomor telepon, dan peran pengguna (role).

Model ini digunakan untuk mengelola autentikasi, hak akses, serta aktivitas pengguna dalam sistem.

4.2 Menu Model

Menyimpan data terkait menu kopi dan makanan yang dijual di kedai.

Berisi informasi seperti nama menu, kategori (kopi, makanan ringan, non-kopi), harga, deskripsi, dan stok bahan.
Model ini digunakan untuk menampilkan daftar menu kepada pelanggan dan membantu admin mengelola produk yang tersedia.

4.3 Order Model

Menyimpan informasi setiap pesanan pelanggan, termasuk item yang dipesan, jumlah, total harga, waktu pemesanan, dan status pesanan (misalnya: Menunggu, Diproses, Selesai).
Model ini digunakan untuk memantau proses pemesanan dari awal hingga selesai.

4.3 Payment Model

Menyimpan informasi terkait pembayaran untuk setiap pesanan, termasuk jumlah yang dibayar, metode pembayaran, dan status pembayaran.

Digunakan untuk memproses pembayaran dan memverifikasi transaksi.

4.4 Payment Model

Menyimpan data pembayaran untuk setiap pesanan, seperti jumlah pembayaran, metode pembayaran (tunai, kartu, atau dompet digital), dan status pembayaran.
Model ini digunakan untuk mencatat dan memverifikasi transaksi pelanggan secara otomatis.

5. Schema Tim dalam Mengelola Project

Proyek CoffeShopDB dikelola oleh tim pengembang yang terdiri dari beberapa peran utama yang saling berkolaborasi untuk memastikan sistem berjalan optimal dan sesuai dengan kebutuhan pengguna.

5.1 Frontend Developer

Bertanggung jawab dalam pengembangan antarmuka pengguna menggunakan Bootstrap dan JavaScript.
Mereka memastikan tampilan aplikasi web CoffeShopDB responsif, menarik, dan mudah digunakan oleh pelanggan maupun admin.

5.2 Backend Developer

Bertanggung jawab dalam pengembangan API dan logika server menggunakan ASP.NET.
Mereka memastikan sistem backend mampu menangani proses pemesanan, transaksi, dan manajemen data dengan cepat, aman, serta terintegrasi dengan baik ke database.

5.3 Database Administrator (DBA)

Mengelola MongoDB Compass sebagai sistem basis data utama.
Mereka bertugas merancang skema database, menjaga integritas dan keamanan data, serta melakukan backup dan pemeliharaan rutin agar data penjualan, menu, dan pelanggan tersimpan dengan baik.

5.4 Project Manager

Memimpin dan mengawasi keseluruhan proses pengembangan proyek CoffeShopDB.
Mereka bertanggung jawab dalam perencanaan timeline, pembagian tugas, serta memastikan setiap tahap pengembangan berjalan sesuai target dan standar kualitas yang telah ditentukan.

6. MOCK UP

Home


