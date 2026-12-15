namespace PersonalRegisterDemo
{
    internal class Program
    {


        static void Main(string[] args)
        {
            String userSelection;

            do {
            Console.WriteLine("Välkommen till Fast Food AB personalregister!");
            Console.WriteLine("Vänligen välj en av följande alternativ genom att knappa in valets nummer:");
            Console.WriteLine("1. Lägg till ny personal");
            Console.WriteLine("2. Visa alla anställda");
            Console.WriteLine("3. Avsluta programmet");
            Console.Write("Ditt val: ");

            userSelection = Console.ReadLine();
           
            

            
            switch (userSelection)
            {
                    case "1":
                        Console.WriteLine("Du har valt att lägga till ny personal.");
                        break;

                    case "2":
                        Console.WriteLine("Du har valt att visa alla anställda.");
                        break;

                    case "3": 


                }
        }

    }
}