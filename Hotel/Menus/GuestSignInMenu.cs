using Hotel;
using Hotel.Objects;
using System;
using System.Linq;

namespace Hotel.Menus
{
    public static class GuestSignInMenu
    {
        public static void Show(HotelManager hotelManager)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Gosti prijava izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();
                switch (userInput)
                {
                    case "1":
                        RegisterGuest(hotelManager);
                        break;

                    case "2":
                        SignInGuest(hotelManager);
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("1 - Registracija");
            Console.WriteLine("2 - Prijava");
            Console.WriteLine("3 - Povratak na prethodni izbornik");
        }

        private static void RegisterGuest(HotelManager hotelManager)
        {
            Console.Write("Unesite ime: ");
            string name = Console.ReadLine();

            Console.Write("Unesite prezime: ");
            string surname = Console.ReadLine();

            Console.Write("Unesite datum rođenja: ");
            string dateInput = Console.ReadLine();

            Console.Write("Unesite email: ");
            string email = Console.ReadLine();

            Console.Write("Unesite lozinku: ");
            string password = Console.ReadLine();

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            if (!ValidateGuestData(
                hotelManager,
                name,
                surname,
                dateInput,
                email,
                password,
                out DateOnly birthDate))
            {
                return;
            }

            Guest guest = new Guest(
                name,
                surname,
                birthDate,
                email,
                password
            );

            hotelManager.guests.Add(guest);

            Console.WriteLine("Gost uspješno dodan!\n");
        }

        private static bool ValidateGuestData(
            HotelManager hotelManager,
            string name,
            string surname,
            string dateInput,
            string email,
            string password,
            out DateOnly birthDate)
        {
            birthDate = default;

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ime ne može biti prazno!\n");
                return false;
            }

            if (string.IsNullOrWhiteSpace(surname))
            {
                Console.WriteLine("Prezime ne može biti prazno!\n");
                return false;
            }

            if (!DateOnly.TryParseExact(
                dateInput,
                "yyyy-MM-dd",
                out birthDate))
            {
                Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                return false;
            }

            if (birthDate >= DateOnly.FromDateTime(DateTime.Today))
            {
                Console.WriteLine("Datum rođenja mora biti u prošlosti!\n");
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email ne može biti prazan!\n");
                return false;
            }

            if (hotelManager.guests.Any(
                guest => string.Equals(
                    guest.email,
                    email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Email već postoji!\n");
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Lozinka ne može biti prazna!\n");
                return false;
            }

            if (password.Length < 6)
            {
                Console.WriteLine("Minimalna duljina lozinke je 6 znakova!\n");
                return false;
            }

            return true;
        }

        private static void SignInGuest(HotelManager hotelManager)
        {
            Console.Write("Unesite email: ");
            string email = Console.ReadLine();

            Console.Write("Unesite lozinku: ");
            string password = Console.ReadLine();

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            if (!ValidateLoginData(email, password))
                return;

            Guest guest = hotelManager.guests.FirstOrDefault(
                guest =>
                    string.Equals(
                        guest.email,
                        email,
                        StringComparison.OrdinalIgnoreCase)
                    && guest.password == password
            );

            if (guest == null)
            {
                Console.WriteLine("Netočan email ili lozinka!\n");
                return;
            }

            Console.WriteLine("Uspješna prijava!\n");

            GuestMenu.Show(hotelManager, guest.id);
        }

        private static bool ValidateLoginData(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email ne može biti prazan!\n");
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Lozinka ne može biti prazna!\n");
                return false;
            }

            return true;
        }

        private static bool ConfirmAction()
        {
            Console.Write("Potvrdite radnju (y ili n): ");
            string confirmation = Console.ReadLine();

            return string.Equals(
                confirmation,
                "y",
                StringComparison.OrdinalIgnoreCase
            ) ||
            string.Equals(
                confirmation,
                "yes",
                StringComparison.OrdinalIgnoreCase
            );
        }
    }
}
