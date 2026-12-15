namespace PersonalRegisterDemo
{
    internal class Program
    {


        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Fast Food AB personalregister!");
            Console.WriteLine("Vänligen välj en av följande alternativ genom att knappa in valets nummer:");
            Console.WriteLine("1. Lägg till ny personal");
            Console.WriteLine("2. Visa alla anställda");
            Console.WriteLine("3. Avsluta programmet");
            Console.ReadLine();
            switch(Console.ReadLine()){

                1 => AddPersonel();
                2 => GetAllPersonel();
                3 => Environment.Exit(0);
                4 => Console.WriteLine("Ogiltigt val, vänligen försök igen."); Environment.Exit(0);

            }
        }

    }
}