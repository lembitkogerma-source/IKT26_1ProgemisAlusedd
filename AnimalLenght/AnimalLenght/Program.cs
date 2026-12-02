using System;

namespace AnimalLength
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // >>>>>>>>>>>
            // Koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema,
            // kellel on kõige pikem nimetus. Koosta programm, kus on antud loomanimede järjend.
            // Loo meetod, mis saab argumendina ette looma nime ja tagastab(mitte ei trüki!)
            // selle pikkuse. Lase programmil kutsuda meetod välja
            // iga loomanimede järjendi elemendiga ja trükib ekraanile nime pikkuse.
            // Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime
            // (võrdsete pikkuste puhul võib esitada vaid ühe pikimatest).
          
            string[] loomaNimed = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            string pikimNimi = "";
            int maxPikkus = 0;

            
            for (int i = 0; i < loomaNimed.Length; i++)
            {
                string nimi = loomaNimed[i];

                int pikkus = SaaNimePikkus(nimi);
                Console.WriteLine($"{nimi} pikkus on {pikkus} tähemärki.");

                if (pikkus > maxPikkus)
                {
                    maxPikkus = pikkus;
                    pikimNimi = nimi;
                }
            }

            Console.WriteLine($"\nKõige pikem loomanimi on: {pikimNimi}");
        }
        
        static int SaaNimePikkus(string nimi)
        {
            return nimi.Length;
        }
    }
}
