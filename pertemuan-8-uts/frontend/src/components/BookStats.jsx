export default function BookStats({ books }) {
  const totalKategori = new Set(books.map((b) => b.kategori || "Umum")).size;

  return (
    <div className="stats-bar">
      <div className="stat-box">
        <span className="stat-label">Total Buku</span>
        <strong className="stat-value">{books.length}</strong>
      </div>
      <div className="stat-box">
        <span className="stat-label">Jumlah Kategori</span>
        <strong className="stat-value">{totalKategori}</strong>
      </div>
    </div>
  );
}
