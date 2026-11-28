using System;
using Microsoft.Data.Sqlite;
using TRIPORA.Database;

namespace TRIPORA.Menus
{
    public class PenggunaMenu
    {
        private readonly DatabaseHelper db;

        public PenggunaMenu()
        {
            db = new DatabaseHelper();
        }

        public void TampilkanMenu()
        {
            bool logout = false;

            while (!logout)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("           MENU PENGGUNA");
                Console.WriteLine("======================================");
                Console.WriteLine();
                Console.WriteLine("1. Lihat Destinasi");
                Console.WriteLine("2. Lihat Pengalaman");
                Console.WriteLine("3. Lihat Akomodasi");
                Console.WriteLine("4. Lihat Atraksi");
                Console.WriteLine("5. Lihat Paket Wisata");
                Console.WriteLine("6. Lihat Promo");
                Console.WriteLine("7. Peminjaman Kendaraan");
                Console.WriteLine("8. Payment");
                Console.WriteLine("9. Logout");
                Console.WriteLine();

                Console.Write("Pilih menu: ");

                string pilihan = Console.ReadLine();

                switch (pilihan)
                {
                    case "1":
                        LihatData(
                            "DESTINASI",
                            "SELECT * FROM destinasi");
                        break;

                    case "2":
                        LihatData(
                            "PENGALAMAN",
                            "SELECT * FROM pengalaman");
                        break;

                    case "3":
                        LihatData(
                            "AKOMODASI",
                            "SELECT * FROM akomodasi");
                        break;

                    case "4":
                        LihatData(
                            "ATRAKSI",
                            "SELECT * FROM atraksi");
                        break;

                    case "5":
                        LihatData(
                            "PAKET WISATA",
                            "SELECT * FROM paket_wisata");
                        break;

                    case "6":
                        LihatData(
                            "PROMO",
                            "SELECT * FROM promo");
                        break;

                    case "7":
                        PeminjamanKendaraan();
                        break;

                    case "8":
                        Payment();
                        break;

                    case "9":
                        logout = true;
                        Console.WriteLine();
                        Console.WriteLine("Logout berhasil.");
                        Jeda();
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Pilihan tidak valid!");
                        Jeda();
                        break;
                }
            }
        }

        private void LihatData(string judul, string sql)
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("          " + judul);
            Console.WriteLine("======================================");

            using var connection = db.GetConnection();
            connection.Open();

            using var command =
                new SqliteCommand(sql, connection);

            using var reader =
                command.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine();
                Console.WriteLine("Belum ada data.");
                Jeda();
                return;
            }

            while (reader.Read())
            {
                Console.WriteLine();
                Console.WriteLine("--------------------------------------");

                for (int i = 0;
                     i < reader.FieldCount;
                     i++)
                {
                    Console.WriteLine(
                        reader.GetName(i)
                        + " : "
                        + reader.GetValue(i));
                }
            }

            Console.WriteLine();
            Jeda();
        }

        private void PeminjamanKendaraan()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("       PEMINJAMAN KENDARAAN");
            Console.WriteLine("======================================");
            Console.WriteLine();

            Console.Write("ID Destinasi       : ");
            string idDestinasi = Console.ReadLine();

            Console.Write("Nama Kendaraan     : ");
            string namaKendaraan = Console.ReadLine();

            Console.Write("Jenis Kendaraan    : ");
            string jenisKendaraan = Console.ReadLine();

            Console.Write("Harga Sewa         : ");
            string hargaSewa = Console.ReadLine();

            Console.Write("Durasi Sewa        : ");
            string durasiSewa = Console.ReadLine();

            Console.Write("Tanggal Peminjaman : ");
            string tanggal = Console.ReadLine();

            string sql = @"
                INSERT INTO peminjaman_kendaraan
                (
                    id_destinasi,
                    nama_kendaraan,
                    jenis_kendaraan,
                    harga_sewa,
                    durasi_sewa,
                    tanggal_peminjaman,
                    status_peminjaman
                )
                VALUES
                (
                    @id_destinasi,
                    @nama_kendaraan,
                    @jenis_kendaraan,
                    @harga_sewa,
                    @durasi_sewa,
                    @tanggal,
                    'Menunggu'
                )";

            using var connection = db.GetConnection();
            connection.Open();

            using var command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@id_destinasi",
                idDestinasi);

            command.Parameters.AddWithValue(
                "@nama_kendaraan",
                namaKendaraan);

            command.Parameters.AddWithValue(
                "@jenis_kendaraan",
                jenisKendaraan);

            command.Parameters.AddWithValue(
                "@harga_sewa",
                hargaSewa);

            command.Parameters.AddWithValue(
                "@durasi_sewa",
                durasiSewa);

            command.Parameters.AddWithValue(
                "@tanggal",
                tanggal);

            command.ExecuteNonQuery();

            Console.WriteLine();
            Console.WriteLine(
                "Peminjaman kendaraan berhasil dibuat!");

            Console.WriteLine(
                "Status: Menunggu");

            Jeda();
        }

        private void Payment()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("              PAYMENT");
            Console.WriteLine("======================================");
            Console.WriteLine();

            Console.Write("ID Paket            : ");
            string idPaket = Console.ReadLine();

            Console.Write("Metode Pembayaran   : ");
            string metode = Console.ReadLine();

            Console.Write("Jumlah Pembayaran   : ");
            string jumlah = Console.ReadLine();

            Console.Write("Tanggal Pembayaran  : ");
            string tanggal = Console.ReadLine();

            Console.Write("Bukti Pembayaran    : ");
            string bukti = Console.ReadLine();

            string sql = @"
                INSERT INTO payment
                (
                    id_paket,
                    metode_pembayaran,
                    jumlah_pembayaran,
                    tanggal_pembayaran,
                    status_pembayaran,
                    bukti_pembayaran
                )
                VALUES
                (
                    @id_paket,
                    @metode,
                    @jumlah,
                    @tanggal,
                    'Menunggu',
                    @bukti
                )";

            using var connection = db.GetConnection();
            connection.Open();

            using var command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@id_paket",
                idPaket);

            command.Parameters.AddWithValue(
                "@metode",
                metode);

            command.Parameters.AddWithValue(
                "@jumlah",
                jumlah);

            command.Parameters.AddWithValue(
                "@tanggal",
                tanggal);

            command.Parameters.AddWithValue(
                "@bukti",
                bukti);

            command.ExecuteNonQuery();

            Console.WriteLine();
            Console.WriteLine(
                "Payment berhasil dibuat!");

            Console.WriteLine(
                "Status pembayaran: Menunggu");

            Jeda();
        }

        private void Jeda()
        {
            Console.WriteLine();
            Console.WriteLine("Tekan Enter untuk melanjutkan...");
            Console.ReadLine();
        }
    }
}