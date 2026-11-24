namespace Hotel
{
    internal class Program
    {
        static void GuestMenu()
        {
            Console.WriteLine("1 - Moje rezervacije");
            Console.WriteLine("2 - Nova rezervacija");
            Console.WriteLine("3 - Pretraživanje soba");
            Console.WriteLine("4 - Otkazivanje rezervacije");
            Console.WriteLine("5 - Povratak na prethodni izbornik");

            while (true)
            {
                Console.Write("[Gosti izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {

                }

                else if (user_input == "2")
                {

                }

                else if (user_input == "3")
                {
                    
                }

                else if (user_input == "4")
                {
                    
                }

                else if (user_input == "5")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void GuestSignInMenu()
        {
            Console.WriteLine("1 - Registracija");
            Console.WriteLine("2 - Prijava");
            Console.WriteLine("3 - Povratak na prethodni izbornik");

            while (true)
            {
                Console.Write("[Gosti prijava izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {

                }

                else if (user_input == "2")
                {
                    GuestMenu();
                }

                else if (user_input == "3")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void ReservationMenu()
        {
            Console.WriteLine("1 - Prikaz svih rezevracija");
            Console.WriteLine("2 - Dodavanje rezervacije");
            Console.WriteLine("3 - Pretraživanje rezervacije");
            Console.WriteLine("4 - Uređivanje rezervacije");
            Console.WriteLine("5 - Brisanje rezervacije");
            Console.WriteLine("6 - Povratak na prethodni izbornik");

            while (true)
            {
                Console.Write("[Rezervacije izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {

                }

                else if (user_input == "2")
                {

                }

                else if (user_input == "3")
                {
                    
                }

                else if (user_input == "4")
                {
                    
                }

                else if (user_input == "5")
                {

                }

                else if (user_input == "6")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void RoomMenu()
        {
            Console.WriteLine("1 - Prikaz svih soba");
            Console.WriteLine("2 - Dodavanje nove sobe");
            Console.WriteLine("3 - Pretraživanje soba");
            Console.WriteLine("4 - Brisanje sobe");
            Console.WriteLine("5 - Povratak na prethodni izbornik");

            while (true)
            {
                Console.Write("[Sobe izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {

                }

                else if (user_input == "2")
                {

                }

                else if (user_input == "3")
                {
                    
                }

                else if (user_input == "4")
                {

                }

                else if (user_input == "5")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void StaffMenu()
        {
            Console.WriteLine("1 - Prikaz svih smjena");
            Console.WriteLine("2 - Kreiranje nove smjene");
            Console.WriteLine("3 - Dodavanje zaposlenika");
            Console.WriteLine("4 - Povratak na prethodni izbornik");

            while (true)
            {
                Console.Write("[Osoblje izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {

                }

                else if (user_input == "2")
                {

                }

                else if (user_input == "3")
                {

                }

                else if (user_input == "4")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void MainMenu()
        {
            Console.WriteLine("1 - Gosti");
            Console.WriteLine("2 - Rezervacije");
            Console.WriteLine("3 - Sobe");
            Console.WriteLine("4 - Osoblje");
            Console.WriteLine("5 - Izlaz iz programa");

            while (true)
            {
                Console.Write("[Glavni izbornik] Odabir: ");
                string user_input = Console.ReadLine();

                Console.Write("\n");
                if (user_input == "1")
                {
                    GuestSignInMenu();
                }

                else if (user_input == "2")
                {
                    ReservationMenu();
                }

                else if (user_input == "3")
                {
                    RoomMenu();
                }

                else if (user_input == "4")
                {
                    StaffMenu();
                }

                else if (user_input == "5")
                {
                    System.Environment.Exit(0);
                }

                else
                {
                    Console.WriteLine("Krivi unos!\n");
                }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Upravitelj hotela");
            MainMenu();
        }
    }
}
