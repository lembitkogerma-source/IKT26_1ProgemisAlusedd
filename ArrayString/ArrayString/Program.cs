namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //massiiv e array on muutuja, kus on mitu väärtust sees

            //Tuple all on viis erinevat väärtust ja sellepärast saab antud 
            //juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("----------------------------------------");


            //näide 2
            string[] city = { "Tallinn", "Pariis" , "Rooma" , "London" , "Helsingi"};
            //panna muutuja city for loopi sisse ja peab kuvama kõiki väärtusi massiiviks
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine(city[i]);
            }


            //näide 3
            Console.WriteLine("Euroopa linn:" + city[2]);
            Console.WriteLine("---------------------------");


            //näide 4
            //kasutada randomit ja kuvada konsoolis linna nimi
            Random rnd = new Random();
            int indeks = rnd.Next(0, city.Length);
            Console.WriteLine("Juhuslik linn: " + city[indeks]);
        }
    }
}
