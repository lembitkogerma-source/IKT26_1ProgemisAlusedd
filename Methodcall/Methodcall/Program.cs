namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

            ForLoop();
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast");
            }
        
        }
        static void WhileLoop()
        {
            int i = 0;
            while (i < 3)
            {
                Console.WriteLine("Tere tulemast while loop");
                i++;
            }
        }

       
        
    }
}
