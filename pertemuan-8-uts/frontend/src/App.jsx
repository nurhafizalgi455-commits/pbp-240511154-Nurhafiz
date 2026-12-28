import { useState, useEffect } from "react";
import BookForm from "./components/BookForm";
import BookStats from "./components/BookStats";
import BookList from "./components/BookList";
import "./App.css";

const API_URL = "http://localhost:3000/api/books";

export default function App() {
  const [books, setBooks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [editingBook, setEditingBook] = useState(null);

  const fetchBooks = async () => {
    setLoading(true);
    setError("");
    try {
      const res = await fetch(API_URL);
      const result = await res.json();
      if (!res.ok || !result.sukses) {
        throw new Error(result.pesan || "Gagal mengambil data buku");
      }
      setBooks(result.data);
    } catch (err) {
      setError(`Koneksi ke server gagal: ${err.message}`);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchBooks();
  }, []);

  const handleSave = async (bookData) => {
    setError("");
    try {
      const isEdit = Boolean(editingBook);
      const url = isEdit ? `${API_URL}/${editingBook._id}` : API_URL;
      const method = isEdit ? "PUT" : "POST";

      const res = await fetch(url, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(bookData),
      });
      const result = await res.json();

      if (!res.ok || !result.sukses) {
        throw new Error(result.pesan || "Gagal menyimpan buku");
      }

      setEditingBook(null);
      await fetchBooks();
      return true;
    } catch (err) {
      setError(err.message);
      return false;
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Yakin ingin menghapus buku ini?")) return;
    setError("");
    try {
      const res = await fetch(`${API_URL}/${id}`, { method: "DELETE" });
      const result = await res.json();
      if (!res.ok || !result.sukses) {
        throw new Error(result.pesan || "Gagal menghapus buku");
      }
      if (editingBook?._id === id) setEditingBook(null);
      await fetchBooks();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="container">
      <header className="hero">
        <h1>Katalog Buku</h1>
        <p>UTS Pemrograman Berbasis Platform — Full-Stack React, Express &amp; MongoDB</p>
      </header>

      <main>
        <BookForm
          onSave={handleSave}
          editingBook={editingBook}
          onCancelEdit={() => setEditingBook(null)}
        />

        <BookStats books={books} />

        {error && <div className="alert error">{error}</div>}

        {loading ? (
          <p className="empty-state">Memuat data buku...</p>
        ) : (
          <BookList
            books={books}
            onEdit={setEditingBook}
            onDelete={handleDelete}
          />
        )}
      </main>

      <footer className="footer">
        <p>Nurhafiz Alghifari — 240511154 (TI24F) &bull; Teknik Informatika UMC</p>
      </footer>
    </div>
  );
}
