using Microsoft.Data.Sqlite;

namespace TRIPORA.Database
{
    public class DatabaseHelper
    {
        private readonly string connectionString =
            "Data Source=tripora.db";

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public void InitializeDatabase()
        {
            using var connection = GetConnection();
            connection.Open();

            string sql = @"

                CREATE TABLE IF NOT EXISTS destinasi (
                    id_destinasi INTEGER PRIMARY KEY AUTOINCREMENT,
                    nama_destinasi TEXT NOT NULL,
                    negara TEXT,
                    kota_wilayah TEXT,
                    deskripsi TEXT,
                    gambar_url TEXT,
                    status TEXT
                );

                CREATE TABLE IF NOT EXISTS pengalaman (
                    id_pengalaman INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_destinasi INTEGER NOT NULL,
                    nama_pengalaman TEXT NOT NULL,
                    kategori TEXT,
                    deskripsi TEXT,
                    gambar_url TEXT,
                    FOREIGN KEY(id_destinasi)
                        REFERENCES destinasi(id_destinasi)
                );

                CREATE TABLE IF NOT EXISTS akomodasi (
                    id_akomodasi INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_destinasi INTEGER NOT NULL,
                    nama_akomodasi TEXT NOT NULL,
                    jenis TEXT,
                    alamat TEXT,
                    harga_mulai REAL,
                    rating REAL,
                    FOREIGN KEY(id_destinasi)
                        REFERENCES destinasi(id_destinasi)
                );

                CREATE TABLE IF NOT EXISTS atraksi (
                    id_atraksi INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_destinasi INTEGER NOT NULL,
                    nama_atraksi TEXT NOT NULL,
                    deskripsi TEXT,
                    harga_tiket REAL,
                    gambar_url TEXT,
                    FOREIGN KEY(id_destinasi)
                        REFERENCES destinasi(id_destinasi)
                );

                CREATE TABLE IF NOT EXISTS paket_wisata (
                    id_paket INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_destinasi INTEGER NOT NULL,
                    nama_paket TEXT NOT NULL,
                    durasi TEXT,
                    harga REAL,
                    deskripsi TEXT,
                    status TEXT,
                    FOREIGN KEY(id_destinasi)
                        REFERENCES destinasi(id_destinasi)
                );

                CREATE TABLE IF NOT EXISTS promo (
                    id_promo INTEGER PRIMARY KEY AUTOINCREMENT,
                    judul_promo TEXT NOT NULL,
                    deskripsi TEXT,
                    tanggal_mulai TEXT,
                    tanggal_selesai TEXT,
                    kode_promo TEXT,
                    status TEXT
                );

                CREATE TABLE IF NOT EXISTS subscriber (
                    id_subscriber INTEGER PRIMARY KEY AUTOINCREMENT,
                    email TEXT NOT NULL UNIQUE,
                    tanggal_daftar TEXT,
                    status TEXT
                );

                CREATE TABLE IF NOT EXISTS payment (
                    id_payment INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_paket INTEGER NOT NULL,
                    metode_pembayaran TEXT,
                    jumlah_pembayaran REAL,
                    tanggal_pembayaran TEXT,
                    status_pembayaran TEXT,
                    bukti_pembayaran TEXT,
                    FOREIGN KEY(id_paket)
                        REFERENCES paket_wisata(id_paket)
                );

                CREATE TABLE IF NOT EXISTS peminjaman_kendaraan (
                    id_peminjaman INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_destinasi INTEGER NOT NULL,
                    nama_kendaraan TEXT NOT NULL,
                    jenis_kendaraan TEXT,
                    harga_sewa REAL,
                    durasi_sewa TEXT,
                    tanggal_peminjaman TEXT,
                    status_peminjaman TEXT,
                    FOREIGN KEY(id_destinasi)
                        REFERENCES destinasi(id_destinasi)
                );
            ";

            using var command =
                new SqliteCommand(sql, connection);

            command.ExecuteNonQuery();
        }
    }
}