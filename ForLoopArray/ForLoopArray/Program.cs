namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        
        {
            Console.WriteLine("Hello, World!");
            // vaja teha string array H, e, l, l, o
            string[] tahed = { "H", "e", "l", "l", "o" };

            // kasuta for loopi iga tähe välja printimisel
            for (int i = 0; i < tahed.Length; i++)
            {
                Console.WriteLine(tahed[i]);
            }

            Console.WriteLine("-----------------------");
            //kasutage forreachi, et saada sama tulemus

            foreach (string täht in tahed)
            {
                Console.WriteLine(täht);
            }
        }
    }
}
