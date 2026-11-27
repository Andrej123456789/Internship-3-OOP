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
                    var reservations = hotelManager.GetGuestReservations(guestId);
                    if (reservations.Count == 0)
                    {
                        Console.WriteLine("Nemate rezervacija!\n");
                        return;
                    }

                    foreach (var reservation in reservations)
                    {
                        var room = hotelManager.FindRoom(reservation.roomId);
                        if (room == null)
                        {
                            continue;
                        }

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
                            $"{status}\n"
                        );
                    }
                }

                else if (user_input == "2")
                {
                    Console.Write("Unesite datum dolaska: ");
                    string date_string = Console.ReadLine();

                    Console.Write("Unesite datum odlaska: ");
                    string date_string2 = Console.ReadLine();

                    if (!DateOnly.TryParseExact(date_string, "yyyy-MM-dd", out DateOnly firstDay))
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    if (!DateOnly.TryParseExact(date_string2, "yyyy-MM-dd", out DateOnly lastDay))
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    if (firstDay < DateOnly.FromDateTime(DateTime.Today))
                    {
                        Console.WriteLine("Datum dolaska ne može biti u prošlosti!\n");
                        continue;
                    }

                    if (lastDay <= firstDay)
                    {
                        Console.WriteLine("Datum odlaska mora biti nakon datuma dolaska!\n");
                        continue;
                    }

                    var availableRooms = hotelManager.GetAvailableRooms(firstDay, lastDay);
                    if (availableRooms.Count == 0)
                    {
                        Console.WriteLine("Nema slobodnih soba!\n");
                        continue;
                    }

                    foreach (var room in availableRooms)
                    {
                        int reservationCount = hotelManager.GetRoomReservationCount(room.id);
                        Console.WriteLine(
                            $"[{room.id}] Soba {room.number} | " +
                            $"{room.floor}. kat | " +
                            $"{room.category} | " +
                            $"{room.capacity} osobe | " +
                            $"{room.pricePerNight:N2} €/noć | " +
                            $"broj rezervacija: {reservationCount}\n"
                        );
                    }

                    Console.Write("Unesite ID sobe: ");
                    string id_string = Console.ReadLine();

                    if (!Guid.TryParse(id_string, out Guid id))
                    {
                        Console.WriteLine("Netočan oblik ID-a!\n");
                        continue;
                    }

                    var selected_room = hotelManager.FindRoom(id);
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
                    Console.WriteLine("1. Pretraživanje po broju sobe");
                    Console.WriteLine("2. Pretraživanje po kategoriji");
                    Console.Write("Odaberite opciju: ");

                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            {
                                Console.Write("Unesite broj sobe: ");
                                if (!int.TryParse(Console.ReadLine(), out int number))
                                {
                                    Console.WriteLine("Broj sobe mora biti broj!\n");
                                    break;
                                }

                                var room = hotelManager.FindRoomByNumber(number);
                                if (room != null)
                                {
                                    int reservationCount = hotelManager.GetRoomReservationCount(room.id);
                                    Console.WriteLine(
                                        $"[{room.id}] Soba {room.number} | " +
                                        $"{room.floor}. kat | {room.category} | " +
                                        $"{room.capacity} osobe | " +
                                        $"{room.pricePerNight},00 €/noć | " +
                                        $"broj rezervacija: {reservationCount}\n"
                                    );
                                }

                                else
                                {
                                    Console.WriteLine("Soba nije pronađena!\n");
                                }

                                break;
                            }

                        case "2":
                            {
                                Console.WriteLine("1. Standard");
                                Console.WriteLine("2. Deluxe");
                                Console.WriteLine("3. Suite");
                                Console.Write("Odaberite kategoriju: ");

                                string categoryChoice = Console.ReadLine();
                                Category category = Category.Standard;

                                switch (categoryChoice)
                                {
                                    case "1":
                                        category = Category.Standard;
                                        break;
                                    case "2":
                                        category = Category.Deluxe;
                                        break;
                                    case "3":
                                        category = Category.Suite;
                                        break;
                                    default:
                                        Console.WriteLine("Neispravan odabir!\n");
                                        break;
                                }

                                if (categoryChoice == "1" || categoryChoice == "2" || categoryChoice == "3")
                                {
                                    var filteredRooms = hotelManager.FindRoomsByCategory(category);
                                    if (filteredRooms.Count == 0)
                                    {
                                        Console.WriteLine("Nema soba u odabranoj kategoriji!\n");
                                    }

                                    foreach (var r in filteredRooms)
                                    {
                                        int reservationCount = hotelManager.GetRoomReservationCount(r.id);
                                        Console.WriteLine(
                                            $"[{r.id}] Soba {r.number} | " +
                                            $"{r.floor}. kat | {r.category} | " +
                                            $"{r.capacity} osobe | " +
                                            $"{r.pricePerNight},00 €/noć | " +
                                            $"broj rezervacija: {reservationCount}\n"
                                        );
                                    }
                                }

                                break;
                            }

                        default:
                            Console.WriteLine("Neispravna opcija!\n");
                            break;
                    }
                }

                else if (user_input == "4")
                {
                    var guestReservations = hotelManager.GetGuestReservations(guestId);
                    if (guestReservations.Count == 0)
                    {
                        Console.WriteLine("Nemate rezerviranih soba.");
                    }

                    else
                    {
                        foreach (var r in guestReservations)
                        {
                            var room = hotelManager.FindRoom(r.roomId);
                            Console.WriteLine(
                                $"ID rezervacije: {r.id} | " +
                                $"Soba: {room?.number} | " +
                                $"Dolazak: {r.firstDay} | " +
                                $"Odlazak: {r.lastDay}\n"
                            );
                        }

                        Console.WriteLine("Unesite ID rezervacije:");
                        string reservationIdInput = Console.ReadLine();

                        if (Guid.TryParse(reservationIdInput, out Guid reservationId))
                        {
                            var selectedReservation = guestReservations
                                .FirstOrDefault(r => r.id == reservationId);

                            if (selectedReservation.status != Status.Confirmed)
                            {
                                Console.WriteLine("Ovu rezervaciju nije moguće otkazati!\n");
                            }

                            if (selectedReservation != null)
                            {
                                DateTime arrivalDate = selectedReservation.firstDay.ToDateTime(TimeOnly.MinValue);
                                if (arrivalDate > DateTime.Now.AddHours(48))
                                {
                                    selectedReservation.status = Status.Canceled;
                                    Console.WriteLine("Rezervacija je uspješno otkazana!\n");
                                }

                                else
                                {
                                    Console.WriteLine(
                                        "Rezervaciju nije moguće otkazati. " +
                                        "Do dolaska je preostalo 48 sati ili manje!\n"
                                    );
                                }
                            }

                            else
                            {
                                Console.WriteLine("Rezervacija nije pronađena!\n");
                            }
                        }

                        else
                        {
                            Console.WriteLine("Neispravan ID rezervacije!\n");
                        }
                    }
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

                    if (!DateOnly.TryParseExact(date_string, "yyyy-MM-dd", out DateOnly date))
                    {
                        Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                        continue;
                    }

                    if (date >= DateOnly.FromDateTime(DateTime.Today))
                    {
                        Console.WriteLine("Datum rođenja mora biti u prošlosti!\n");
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

                    if (string.IsNullOrEmpty(password))
                    {
                        Console.WriteLine("Lozinka ne može biti prazna!\n");
                        continue;
                    }

                    var guest = hotelManager.guests.FirstOrDefault(a => a.email == email && a.password == password);
                    if (guest == null)
                    {
                        Console.WriteLine("Netočan email ili lozinka!\n");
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

        static void MainMenu(HotelManager hotelManager)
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
            HotelManager hotelManager = new HotelManager();

            Console.WriteLine("Upravitelj hotela");
            MainMenu(hotelManager);
        }
    }
}
