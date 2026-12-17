namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //meil on vaja, et meetod Intro kutsutakse välja
            //ja kuvab andmeid name on Mari ja age on 18

            Intro("Mari", 18);
        }
        
        //tuleb kirjutada meetod nimega Intro, milles on parameetrid name ja age

        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }
    }
}
