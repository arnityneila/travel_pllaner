
namespace TRIPORA
{
    public static class InputHelper
    {
        public static string Baca(string label)
        {
            Console.Write(label + ": ");
            return Console.ReadLine() ?? "";
        }

        public static int BacaAngka(string label)
        {
            while (true)
            {
                Console.Write(label);

                if (int.TryParse(Console.ReadLine(), out int angka)
                    && angka > 0)
                {
                    return angka;
                }

                Console.WriteLine("Masukkan angka yang valid!");
            }
        }
    }
}
