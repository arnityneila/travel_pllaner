using System;
using TRIPORA.Database;

namespace TRIPORA.Menus
{
    public class AdminMenu
    {
        private readonly DatabaseHelper db;

        public AdminMenu()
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
                Console.WriteLine("             MENU ADMIN");
                Console.WriteLine("======================================");
                Console.WriteLine();
                Console.WriteLine("1. Kelola Destinasi");
                Console.WriteLine("2. Kelola Pengalaman");
                Console.WriteLine("3. Kelola Akomodasi");
                Console.WriteLine("4. Kelola Atraksi");
                Console.WriteLine("5. Kelola Paket Wisata");
                Console.WriteLine("6. Kelola Promo");
                Console.WriteLine("7. Kelola Subscriber");
                Console.WriteLine("8. Kelola Payment");
                Console.WriteLine("9. Kelola Peminjaman Kendaraan");
                Console.WriteLine("10. Logout");
                Console.WriteLine();

                Console.Write("Pilih menu: ");

                string pilihan = Console.ReadLine();

                MenuDasar menu = null;

                switch (pilihan)
                {
                    case "1":
                        menu = new CrudMenu(
                            db,
                            "Destinasi",
                            "destinasi",
                            "id_destinasi",
                            new[]
                            {
                                "nama_destinasi",
                                "negara",
                                "kota_wilayah",
                                "deskripsi",
                                "gambar_url",
                                "status"
                            },
                            new[]
                            {
                                "Nama destinasi",
                                "Negara",
                                "Kota/Wilayah",
                                "Deskripsi",
                                "Gambar URL",
                                "Status"
                            });
                        break;

                    case "2":
                        menu = new CrudMenu(
                            db,
                            "Pengalaman",
                            "pengalaman",
                            "id_pengalaman",
                            new[]
                            {
                                "id_destinasi",
                                "nama_pengalaman",
                                "kategori",
                                "deskripsi",
                                "gambar_url"
                            },
                            new[]
                            {
                                "ID destinasi",
                                "Nama pengalaman",
                                "Kategori",
                                "Deskripsi",
                                "Gambar URL"
                            });
                        break;

                    case "3":
                        menu = new CrudMenu(
                            db,
                            "Akomodasi",
                            "akomodasi",
                            "id_akomodasi",
                            new[]
                            {
                                "id_destinasi",
                                "nama_akomodasi",
                                "jenis",
                                "alamat",
                                "harga_mulai",
                                "rating"
                            },
                            new[]
                            {
                                "ID destinasi",
                                "Nama akomodasi",
                                "Jenis",
                                "Alamat",
                                "Harga mulai",
                                "Rating"
                            });
                        break;

                    case "4":
                        menu = new CrudMenu(
                            db,
                            "Atraksi",
                            "atraksi",
                            "id_atraksi",
                            new[]
                            {
                                "id_destinasi",
                                "nama_atraksi",
                                "deskripsi",
                                "harga_tiket",
                                "gambar_url"
                            },
                            new[]
                            {
                                "ID destinasi",
                                "Nama atraksi",
                                "Deskripsi",
                                "Harga tiket",
                                "Gambar URL"
                            });
                        break;

                    case "5":
                        menu = new CrudMenu(
                            db,
                            "Paket Wisata",
                            "paket_wisata",
                            "id_paket",
                            new[]
                            {
                                "id_destinasi",
                                "nama_paket",
                                "durasi",
                                "harga",
                                "deskripsi",
                                "status"
                            },
                            new[]
                            {
                                "ID destinasi",
                                "Nama paket",
                                "Durasi",
                                "Harga",
                                "Deskripsi",
                                "Status"
                            });
                        break;

                    case "6":
                        menu = new CrudMenu(
                            db,
                            "Promo",
                            "promo",
                            "id_promo",
                            new[]
                            {
                                "judul_promo",
                                "deskripsi",
                                "tanggal_mulai",
                                "tanggal_selesai",
                                "kode_promo",
                                "status"
                            },
                            new[]
                            {
                                "Judul promo",
                                "Deskripsi",
                                "Tanggal mulai",
                                "Tanggal selesai",
                                "Kode promo",
                                "Status"
                            });
                        break;

                    case "7":
                        menu = new CrudMenu(
                            db,
                            "Subscriber",
                            "subscriber",
                            "id_subscriber",
                            new[]
                            {
                                "email",
                                "tanggal_daftar",
                                "status"
                            },
                            new[]
                            {
                                "Email",
                                "Tanggal daftar",
                                "Status"
                            });
                        break;

                    case "8":
                        menu = new CrudMenu(
                            db,
                            "Payment",
                            "payment",
                            "id_payment",
                            new[]
                            {
                                "id_paket",
                                "metode_pembayaran",
                                "jumlah_pembayaran",
                                "tanggal_pembayaran",
                                "status_pembayaran",
                                "bukti_pembayaran"
                            },
                            new[]
                            {
                                "ID paket",
                                "Metode pembayaran",
                                "Jumlah pembayaran",
                                "Tanggal pembayaran",
                                "Status pembayaran",
                                "Bukti pembayaran"
                            });
                        break;

                    case "9":
                        menu = new CrudMenu(
                            db,
                            "Peminjaman Kendaraan",
                            "peminjaman_kendaraan",
                            "id_peminjaman",
                            new[]
                            {
                                "id_destinasi",
                                "nama_kendaraan",
                                "jenis_kendaraan",
                                "harga_sewa",
                                "durasi_sewa",
                                "tanggal_peminjaman",
                                "status_peminjaman"
                            },
                            new[]
                            {
                                "ID destinasi",
                                "Nama kendaraan",
                                "Jenis kendaraan",
                                "Harga sewa",
                                "Durasi sewa",
                                "Tanggal peminjaman",
                                "Status peminjaman"
                            });
                        break;

                    case "10":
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

                if (menu != null)
                {
                    menu.TampilkanMenu();
                }
            }
        }

        private void Jeda()
        {
            Console.WriteLine();
            Console.WriteLine("Tekan Enter untuk melanjutkan...");
            Console.ReadLine();
        }
    }
}