# UTS Pemrograman Berbasis Platform — Katalog Buku (Full-Stack)

- **Nama:** Nurhafiz Alghifari
- **NIM:** 240511154
- **Kelas:** TI24F
- **Program Studi:** S1 Teknik Informatika, Universitas Muhammadiyah Cirebon

## Deskripsi
Aplikasi web full-stack **Katalog Buku** dengan operasi CRUD lengkap (Create, Read, Update, Delete) menggunakan **React (Vite)** di sisi front-end, **Express.js** di sisi back-end, dan **MongoDB Atlas** sebagai database.

## Teknologi
- **Front-End:** React 18, Vite, CSS3 (Grid, Flexbox, Media Queries)
- **Back-End:** Node.js, Express.js, Mongoose, CORS, Dotenv
- **Database:** MongoDB Atlas

## Struktur Folder
```text
pertemuan-8-uts/
├── backend/
│   ├── models/Book.js
│   ├── routes/books.js
│   ├── .env.example
│   ├── .gitignore
│   ├── package.json
│   └── server.js
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   │   ├── BookForm.jsx
│   │   │   ├── BookItem.jsx
│   │   │   ├── BookList.jsx
│   │   │   └── BookStats.jsx
│   │   ├── App.css
│   │   ├── App.jsx
│   │   ├── index.css
│   │   └── main.jsx
│   ├── .gitignore
│   ├── index.html
│   ├── package.json
│   └── vite.config.js
├── .gitignore
└── README.md
```

## Fitur
- **Create:** Tambah buku baru dengan validasi form
- **Read:** Tampilkan daftar buku dari MongoDB beserta statistik jumlah buku & kategori
- **Update:** Edit data buku langsung lewat form yang sama
- **Delete:** Hapus buku dengan dialog konfirmasi
- **Responsif:** Mendukung tampilan mobile (1 kolom), tablet (2 kolom), dan desktop (3 kolom)

## Cara Install & Menjalankan

### 1. Back-End (Express + MongoDB)
```powershell
cd backend
npm install
Copy-Item .env.example .env
```
Buka file `backend/.env` dan isi `MONGODB_URI` dengan connection string MongoDB Atlas kamu:
```env
MONGODB_URI=mongodb+srv://<user>:<password>@<cluster>.mongodb.net/uts_pbp_db?retryWrites=true&w=majority
PORT=3000
```
Jalankan server:
```powershell
npm run dev
```
Server berjalan di `http://localhost:3000` (endpoint utama: `http://localhost:3000/api/books`).

### 2. Front-End (React + Vite)
Buka terminal PowerShell baru, lalu jalankan:
```powershell
cd frontend
npm install
npm run dev
```
Buka `http://localhost:5173` di browser.

## Daftar Endpoint API
| Method | Endpoint | Deskripsi |
| :--- | :--- | :--- |
| GET | `/` | Cek status API |
| GET | `/api/books` | Mengambil semua data buku |
| GET | `/api/books/:id` | Mengambil 1 buku berdasarkan ID |
| POST | `/api/books` | Menambahkan buku baru |
| PUT | `/api/books/:id` | Memperbarui data buku |
| DELETE | `/api/books/:id` | Menghapus buku |

## Contoh Payload JSON (`POST` / `PUT`)
```json
{
  "judul": "Clean Code",
  "penulis": "Robert C. Martin",
  "tahun": 2008,
  "kategori": "Teknologi"
}
```
