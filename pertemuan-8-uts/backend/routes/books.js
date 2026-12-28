const express = require("express");
const router = express.Router();
const Book = require("../models/Book");

// READ ALL
router.get("/", async (req, res) => {
  try {
    const books = await Book.find().sort({ createdAt: -1 });
    res.json({ sukses: true, jumlah: books.length, data: books });
  } catch (err) {
    res.status(500).json({ sukses: false, pesan: err.message });
  }
});

// READ BY ID
router.get("/:id", async (req, res) => {
  try {
    const book = await Book.findById(req.params.id);
    if (!book) {
      return res.status(404).json({ sukses: false, pesan: "Buku tidak ditemukan" });
    }
    res.json({ sukses: true, data: book });
  } catch (err) {
    res.status(400).json({ sukses: false, pesan: "ID buku tidak valid" });
  }
});

// CREATE
router.post("/", async (req, res) => {
  try {
    const { judul, penulis, tahun, kategori } = req.body;
    const book = await Book.create({
      judul,
      penulis,
      tahun,
      kategori: kategori && kategori.trim() ? kategori.trim() : "Umum",
    });
    res.status(201).json({ sukses: true, data: book });
  } catch (err) {
    res.status(400).json({ sukses: false, pesan: err.message });
  }
});

// UPDATE
router.put("/:id", async (req, res) => {
  try {
    const { judul, penulis, tahun, kategori } = req.body;
    const payload = {};
    if (judul !== undefined) payload.judul = judul;
    if (penulis !== undefined) payload.penulis = penulis;
    if (tahun !== undefined) payload.tahun = tahun;
    if (kategori !== undefined) {
      payload.kategori = kategori.trim() ? kategori.trim() : "Umum";
    }

    const book = await Book.findByIdAndUpdate(req.params.id, payload, {
      new: true,
      runValidators: true,
    });
    if (!book) {
      return res.status(404).json({ sukses: false, pesan: "Buku tidak ditemukan" });
    }
    res.json({ sukses: true, data: book });
  } catch (err) {
    res.status(400).json({ sukses: false, pesan: err.message });
  }
});

// DELETE
router.delete("/:id", async (req, res) => {
  try {
    const book = await Book.findByIdAndDelete(req.params.id);
    if (!book) {
      return res.status(404).json({ sukses: false, pesan: "Buku tidak ditemukan" });
    }
    res.json({ sukses: true, pesan: "Buku berhasil dihapus" });
  } catch (err) {
    res.status(400).json({ sukses: false, pesan: "ID buku tidak valid" });
  }
});

module.exports = router;
