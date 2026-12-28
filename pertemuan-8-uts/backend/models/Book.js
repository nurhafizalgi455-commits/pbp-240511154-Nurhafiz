const mongoose = require("mongoose");

const bookSchema = new mongoose.Schema(
  {
    judul: {
      type: String,
      required: [true, "Judul buku wajib diisi"],
      trim: true,
    },
    penulis: {
      type: String,
      required: [true, "Penulis wajib diisi"],
      trim: true,
    },
    tahun: {
      type: Number,
      required: [true, "Tahun terbit wajib diisi"],
      min: [1900, "Tahun minimal 1900"],
      max: [2100, "Tahun maksimal 2100"],
    },
    kategori: {
      type: String,
      default: "Umum",
      trim: true,
    },
  },
  { timestamps: true }
);

module.exports = mongoose.model("Book", bookSchema);
