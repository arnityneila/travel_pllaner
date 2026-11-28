using System;

namespace TRIPORA.Menus
{
    public class LoginMenu
    {
        // =========================
        // PASSWORD KHUSUS ADMIN
        // =========================
        private const string ADMIN_PASSWORD = "Admin004Tripora";

        // =========================
        // MENU LOGIN
        // =========================
        public void Tampilkan()
        {
            bool jalan = true;

            while (jalan)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("          WELCOME TO TRIPORA");
                Console.WriteLine("      Explore. Experience. Together.");
                Console.WriteLine("======================================");
                Console.WriteLine();
                Console.WriteLine("1. Login sebagai Pengguna");
                Console.WriteLine("2. Login sebagai Admin");
                Console.WriteLine("3. Keluar");
                Console.WriteLine();
                Console.Write("Pilih akses: ");

                string pilihan = Console.ReadLine();

                switch (pilihan)
                {
                    case "1":
                        LoginPengguna();
                        break;

                    case "2":
                        LoginAdmin();
                        break;

                    case "3":
                        jalan = false;

                        Console.WriteLine();
                        Console.WriteLine(
                            "Terima kasih telah menggunakan TRIPORA!");

                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Pilihan tidak valid!");

                        Jeda();
                        break;
                }
            }
        }

        // =========================
        // LOGIN PENGGUNA
        // =========================
        private void LoginPengguna()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("           LOGIN PENGGUNA");
            Console.WriteLine("======================================");
            Console.WriteLine();

            Console.Write("Nama Pengguna : ");
            string namaPengguna = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(namaPengguna))
            {
                Console.WriteLine();
                Console.WriteLine(
                    "Selamat datang, " + namaPengguna + "!");

                Console.WriteLine("Login pengguna berhasil!");

                Jeda();

                PenggunaMenu menu = new PenggunaMenu();

                menu.TampilkanMenu();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Nama pengguna tidak boleh kosong!");

                Jeda();
            }
        }

        // =========================
        // LOGIN ADMIN
        // =========================
        private void LoginAdmin()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("             LOGIN ADMIN");
            Console.WriteLine("======================================");
            Console.WriteLine();

            Console.Write("Nama Admin : ");
            string namaAdmin = Console.ReadLine();

            Console.Write("Password   : ");
            string password = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(namaAdmin) &&
                password == ADMIN_PASSWORD)
            {
                Console.WriteLine();
                Console.WriteLine(
                    "Selamat datang, " + namaAdmin + "!");

                Console.WriteLine("Login admin berhasil!");

                Jeda();

                AdminMenu menu = new AdminMenu();

                menu.TampilkanMenu();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine(
                    "Nama admin atau password salah!");

                Jeda();
            }
        }

        // =========================
        // JEDA
        // =========================
        private void Jeda()
        {
            Console.WriteLine();
            Console.WriteLine(
                "Tekan Enter untuk melanjutkan...");

            Console.ReadLine();
        }
    }
}