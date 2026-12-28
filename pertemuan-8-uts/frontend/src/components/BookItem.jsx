export default function BookItem({ book, onEdit, onDelete }) {
  return (
    <article className="card book-card">
      <div className="book-header">
        <span className="badge">{book.kategori || "Umum"}</span>
        <span className="year">{book.tahun}</span>
      </div>
      <h3>{book.judul}</h3>
      <p className="author">Oleh: {book.penulis}</p>
      <div className="card-actions">
        <button className="btn warning" onClick={() => onEdit(book)}>
          Edit
        </button>
        <button className="btn danger" onClick={() => onDelete(book._id)}>
          Hapus
        </button>
      </div>
    </article>
  );
}
