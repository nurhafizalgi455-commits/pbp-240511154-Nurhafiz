import { useState, useEffect } from "react";

export default function BookForm({ onSave, editingBook, onCancelEdit }) {
  const [judul, setJudul] = useState("");
  const [penulis, setPenulis] = useState("");
  const [tahun, setTahun] = useState("");
  const [kategori, setKategori] = useState("Teknologi");
  const [formError, setFormError] = useState("");

  useEffect(() => {
    if (editingBook) {
      setJudul(editingBook.judul);
      setPenulis(editingBook.penulis);
      setTahun(String(editingBook.tahun));
      setKategori(editingBook.kategori || "Umum");
      setFormError("");
    } else {
      setJudul("");
      setPenulis("");
      setTahun("");
      setKategori("Teknologi");
      setFormError("");
    }
  }, [editingBook]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setFormError("");

    const tahunNum = Number(tahun);
    if (!judul.trim() || !penulis.trim() || !tahun) {
      setFormError("Judul, penulis, dan tahun terbit wajib diisi.");
      return;
    }
    if (Number.isNaN(tahunNum) || tahunNum < 1900 || tahunNum > 2100) {
      setFormError("Tahun terbit harus antara 1900 dan 2100.");
      return;
    }

    const berhasil = await onSave({
      judul: judul.trim(),
      penulis: penulis.trim(),
      tahun: tahunNum,
      kategori: kategori.trim() || "Umum",
    });

    if (berhasil && !editingBook) {
      setJudul("");
      setPenulis("");
      setTahun("");
      setKategori("Teknologi");
    }
  };

  return (
    <form className="card form-card" onSubmit={handleSubmit} noValidate>
      <h2>{editingBook ? "Edit Buku" : "Tambah Buku Baru"}</h2>
      {formError && <p className="alert error">{formError}</p>}

      <div className="form-grid">
        <div className="field">
          <label htmlFor="judul">Judul Buku</label>
          <input
            id="judul"
            type="text"
            value={judul}
            onChange={(e) => setJudul(e.target.value)}
            placeholder="Misal: Clean Code"
          />
        </div>

        <div className="field">
          <label htmlFor="penulis">Penulis</label>
          <input
            id="penulis"
            type="text"
            value={penulis}
            onChange={(e) => setPenulis(e.target.value)}
            placeholder="Misal: Robert C. Martin"
          />
        </div>

        <div className="field">
          <label htmlFor="tahun">Tahun Terbit</label>
          <input
            id="tahun"
            type="number"
            value={tahun}
            onChange={(e) => setTahun(e.target.value)}
            placeholder="2008"
          />
        </div>

        <div className="field">
          <label htmlFor="kategori">Kategori</label>
          <select
            id="kategori"
            value={kategori}
            onChange={(e) => setKategori(e.target.value)}
          >
            <option value="Teknologi">Teknologi</option>
            <option value="Fiksi">Fiksi</option>
            <option value="Bisnis">Bisnis</option>
            <option value="Pendidikan">Pendidikan</option>
            <option value="Umum">Umum</option>
          </select>
        </div>
      </div>

      <div className="form-actions">
        <button type="submit" className="btn primary">
          {editingBook ? "Simpan Perubahan" : "Tambah Buku"}
        </button>
        {editingBook && (
          <button type="button" className="btn secondary" onClick={onCancelEdit}>
            Batal
          </button>
        )}
      </div>
    </form>
  );
}
