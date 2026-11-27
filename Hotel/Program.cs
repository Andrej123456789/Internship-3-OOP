using Hotel.Objects;

namespace Hotel
{
    internal class Program
    {
        static void GuestMenu(HotelManager hotelManager, Guid guestId)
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
                    var reservations = hotelManager.reserations
                        .Where(r => r.guestId == guestId)
                        .OrderBy(r => r.firstDay)
                        .ToList();

                    if (reservations.Count == 0)
                    {
                        Console.WriteLine("Nemate rezervacija.");
                        return;
                    }

                    foreach (var reservation in reservations)
                    {
                        var room = hotelManager.rooms
                            .FirstOrDefault(r => r.id == reservation.roomId);

                        if (room == null)
                            continue;

                        string status = reservation.status switch
                        {
                            Status.Confirmed => "Potvrđena",
                            Status.Canceled => "Otkazana",
                            Status.Completed => "Završena",
                            _ => "Nepoznato"
                        };

                        Console.WriteLine(
                            $"[{reservation.id}] Soba {room.number} ({room.category}) | " +
                            $"{reservation.firstDay:yyyy-MM-dd} -> {reservation.lastDay:yyyy-MM-dd} | " +
                            $"{reservation.stays} noći | " +
                            $"{reservation.totalPrice:F2} € | " +
                            $"{status}"
                        );
                    }
                }

                else if (user_input == "2")
                {
                    Console.Write("Unesite datum dolaska: ");
                    string date_string = Console.ReadLine();

                    Console.Write("Unesite datum odlaska: ");
                    string date_string2 = Console.ReadLine();

                    DateOnly firstDay;
                    if (!DateOnly.TryParseExact(date_string, "yyyy-MM-dd", out firstDay))
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    DateOnly lastDay;
                    if (!DateOnly.TryParseExact(date_string, "yyyy-MM-dd", out lastDay))
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    var availableRooms = hotelManager.rooms
                        .Where(room => !hotelManager.reserations.Any(r =>
                            r.roomId == room.id &&
                            firstDay < r.firstDay &&
                            lastDay > r.lastDay
                        ))
                        .ToList();

                    if (availableRooms.Count == 0)
                    {
                        Console.WriteLine("Nema slobodnih soba!\n");
                        continue;
                    }

                    foreach (var room in availableRooms)
                    {
                        int reservationCount = hotelManager.reserations.Count(r => r.roomId == room.id);

                        Console.WriteLine(
                            $"[{room.id}] Soba {room.number} | " +
                            $"{room.floor}. kat | " +
                            $"{room.category} | " +
                            $"{room.capacity} osobe | " +
                            $"{room.pricePerNight:N2} €/noć | " +
                            $"broj rezervacija: {reservationCount}"
                        );
                    }

                    Console.Write("Unesite ID sobe: ");
                    string roomId = Console.ReadLine();

                    if (!Guid.TryParse(roomId, out Guid id))
                    {
                        Console.WriteLine("Netočan oblik ID-a");
                        continue;
                    }

                    var selected_room = hotelManager.rooms.FirstOrDefault(room => room.id == id);
                    if (selected_room == null)
                    {
                        Console.WriteLine("Soba ne postoji!\n");
                        continue;
                    }

                    Console.Write("Potvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    Reservation reservation = new Reservation(guestId, selected_room.id, firstDay, lastDay, selected_room.pricePerNight);
                    hotelManager.reserations.Add(reservation);

                    Console.WriteLine("Rezervacija uspješno stvorena!\n");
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

        static void GuestSignInMenu(HotelManager hotelManager)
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
                    Console.Write("Unesite ime: ");
                    string name = Console.ReadLine();

                    Console.Write("Unesite prezime: ");
                    string surname = Console.ReadLine();

                    Console.Write("Unesite datum rođenja: ");
                    string date_string = Console.ReadLine();

                    Console.Write("Unesite email: ");
                    string email = Console.ReadLine();

                    Console.Write("Unesite lozinku: ");
                    string password = Console.ReadLine();

                    Console.Write("Potvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(name))
                    {
                        Console.WriteLine("Ime ne može biti prazno!\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(surname))
                    {
                        Console.WriteLine("Prezime ne može biti prazno!\n");
                        continue;
                    }

                    DateOnly date = new DateOnly();
                    try
                    {
                        date = DateOnly.ParseExact(date_string, "yyyy-MM-dd");
                    }

                    catch
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(email))
                    {
                        Console.WriteLine("Email ne može biti prazan!\n");
                        continue;
                    }

                    if (hotelManager.guests.Any(a => a.email == email))
                    {
                        Console.WriteLine("Email već postoji!\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(password))
                    {
                        Console.WriteLine("Lozinka ne može biti prazna!\n");
                        continue;
                    }

                    if (password.Length < 6)
                    {
                        Console.WriteLine("Minimalna duljina lozinke je 6 znakova!\n");
                        continue;
                    }

                    Guest guest = new Guest(name, surname, date, email, password);
                    hotelManager.guests.Add(guest);

                    Console.WriteLine("Gost uspješno dodan!\n");
                }

                else if (user_input == "2")
                {
                    Console.Write("Unesite email: ");
                    string email = Console.ReadLine();

                    Console.Write("Unesite lozinku: ");
                    string password = Console.ReadLine();

                    Console.Write("Potvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(email))
                    {
                        Console.WriteLine("Email ne može biti prazan!\n");
                        continue;
                    }

                    if (!hotelManager.guests.Any(a => a.email == email))
                    {
                        Console.WriteLine("Email ne postoji!\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(password))
                    {
                        Console.WriteLine("Lozinka ne može biti prazna!\n");
                        continue;
                    }

                    if (password.Length < 6)
                    {
                        Console.WriteLine("Minimalna duljina lozinke je 6 znakova!\n");
                        continue;
                    }

                    var guest = hotelManager.guests.FirstOrDefault(a => a.password == password);
                    if (guest == null)
                    {
                        Console.WriteLine("Netočna lozinka!\n");
                        continue;
                    }

                    Console.WriteLine("Uspješna prijava!\n");
                    GuestMenu(hotelManager, guest.id);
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
            HotelManager hotelManager = new HotelManager();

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
                    GuestSignInMenu(hotelManager);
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
