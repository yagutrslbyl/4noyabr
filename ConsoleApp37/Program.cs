namespace ConsoleApp37
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Ad, yas, email yaz");
                string name = Console.ReadLine();
                int age = Convert.ToInt32(Console.ReadLine());
                string email = Console.ReadLine();

            }
            catch (InvalidDataException)
            {
                Console.WriteLine("Duzgun deyer daxil et");
            }
            finally { Console.WriteLine("Proses tamamlandı"); }

        }
    }
}
