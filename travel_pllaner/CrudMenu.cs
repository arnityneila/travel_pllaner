
using Microsoft.Data.Sqlite;
using TRIPORA.Database;

namespace TRIPORA.Menus
{
    public class CrudMenu : MenuDasar
    {
        private readonly DatabaseHelper db;
        private readonly string judul;
        private readonly string tabel;
        private readonly string idKolom;
        private readonly string[] kolom;
        private readonly string[] label;

        public CrudMenu(
            DatabaseHelper db,
            string judul,
            string tabel,
            string idKolom,
            string[] kolom,
            string[] label)
        {
            this.db = db;
            this.judul = judul;
            this.tabel = tabel;
            this.idKolom = idKolom;
            this.kolom = kolom;
            this.label = label;
        }

        public override void TampilkanMenu()
        {
            bool kembali = false;

            while (!kembali)
            {
                Console.Clear();

                Console.WriteLine("==============================");
                Console.WriteLine("       KELOLA " + judul.ToUpper());
                Console.WriteLine("==============================");
                Console.WriteLine("1. Tambah Data");
                Console.WriteLine("2. Lihat Data");
                Console.WriteLine("3. Edit Data");
                Console.WriteLine("4. Hapus Data");
                Console.WriteLine("5. Kembali");
                Console.Write("\nPilih menu: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Tambah();
                        Jeda();
                        break;

                    case "2":
                        Lihat();
                        Jeda();
                        break;

                    case "3":
                        Edit();
                        Jeda();
                        break;

                    case "4":
                        Hapus();
                        Jeda();
                        break;

                    case "5":
                        kembali = true;
                        break;

                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        Jeda();
                        break;
                }
            }
        }

        private void Tambah()
        {
            Console.WriteLine("\n=== TAMBAH " + judul.ToUpper() + " ===");

            string[] nilai = new string[kolom.Length];

            for (int i = 0; i < kolom.Length; i++)
            {
                nilai[i] = InputHelper.Baca(label[i]);
            }

            string daftarKolom = string.Join(", ", kolom);
            string parameter = string.Join(", ",
                kolom.Select((c, i) => "@v" + i));

            string sql = "INSERT INTO " + tabel +
                " (" + daftarKolom + ") VALUES (" + parameter + ")";

            using var connection = db.GetConnection();
            connection.Open();

            using var command = new SqliteCommand(sql, connection);

            for (int i = 0; i < nilai.Length; i++)
            {
                command.Parameters.AddWithValue("@v" + i, nilai[i]);
            }

            command.ExecuteNonQuery();

            Console.WriteLine("Data berhasil ditambahkan!");
        }

        private void Lihat()
        {
            Console.WriteLine("\n=== DAFTAR " + judul.ToUpper() + " ===");

            using var connection = db.GetConnection();
            connection.Open();

            string sql = "SELECT * FROM " + tabel;

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("Belum ada data.");
                return;
            }

            while (reader.Read())
            {
                Console.WriteLine("------------------------------");

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    Console.WriteLine(
                        reader.GetName(i) + ": " + reader.GetValue(i));
                }
            }
        }

        private void Edit()
        {
            Console.WriteLine("\n=== EDIT " + judul.ToUpper() + " ===");

            int id = InputHelper.BacaAngka("Masukkan ID: ");

            string[] nilai = new string[kolom.Length];

            for (int i = 0; i < kolom.Length; i++)
            {
                nilai[i] = InputHelper.Baca(label[i] + " baru");
            }

            string setKolom = string.Join(", ",
                kolom.Select((c, i) => c + " = @v" + i));

            string sql = "UPDATE " + tabel +
                " SET " + setKolom +
                " WHERE " + idKolom + " = @id";

            using var connection = db.GetConnection();
            connection.Open();

            using var command = new SqliteCommand(sql, connection);

            for (int i = 0; i < nilai.Length; i++)
            {
                command.Parameters.AddWithValue("@v" + i, nilai[i]);
            }

            command.Parameters.AddWithValue("@id", id);

            int hasil = command.ExecuteNonQuery();

            Console.WriteLine(hasil > 0
                ? "Data berhasil diperbarui!"
                : "ID tidak ditemukan!");
        }

        private void Hapus()
        {
            Console.WriteLine("\n=== HAPUS " + judul.ToUpper() + " ===");

            int id = InputHelper.BacaAngka("Masukkan ID: ");

            Console.Write("Yakin hapus data ini? (y/n): ");

            if (Console.ReadLine()?.ToLower() != "y")
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            string sql = "DELETE FROM " + tabel +
                " WHERE " + idKolom + " = @id";

            using var connection = db.GetConnection();
            connection.Open();

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            int hasil = command.ExecuteNonQuery();

            Console.WriteLine(hasil > 0
                ? "Data berhasil dihapus!"
                : "ID tidak ditemukan!");
        }

        private void Jeda()
        {
            Console.WriteLine("\nTekan Enter untuk melanjutkan...");
            Console.ReadLine();
        }
    }
}
