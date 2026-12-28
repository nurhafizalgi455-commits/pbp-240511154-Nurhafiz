import BookItem from "./BookItem";

export default function BookList({ books, onEdit, onDelete }) {
  if (books.length === 0) {
    return (
      <p className="empty-state">
        Belum ada data buku. Silakan tambahkan buku pertama melalui form di atas.
      </p>
    );
  }

  return (
    <div className="book-grid">
      {books.map((book) => (
        <BookItem
          key={book._id}
          book={book}
          onEdit={onEdit}
          onDelete={onDelete}
        />
      ))}
    </div>
  );
}
