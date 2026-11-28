using Hotel.Objects;
using System.Globalization;

namespace Hotel
{
    internal class Program
    {
        static void GenerateTestData(HotelManager hotelManager)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var guest1 = new Guest("Ivan", "Horvat",
                new DateOnly(1995, 5, 12), "ivan@gmail.com", "ivan123");

            var guest2 = new Guest("Ana", "Kovac",
                new DateOnly(1998, 8, 20), "ana@gmail.com", "ana123");

            var guest3 = new Guest("Marko", "Novak",
                new DateOnly(1990, 3, 15), "marko@gmail.com", "marko123");

            hotelManager.guests.AddRange(new[] { guest1, guest2, guest3 });

            /* ---------------------------------- */

            var room1 = new Room(
                101,
                1,
                Category.Standard,
                2,
                80
            );

            var room2 = new Room(
                102,
                1,
                Category.Standard,
                2,
                90
            );

            var room3 = new Room(
                201,
                2,
                Category.Deluxe,
                3,
                150
            );

            var room4 = new Room(
                202,
                2,
                Category.Deluxe,
                4,
                180
            );

            var room5 = new Room(
                301,
                3,
                Category.Suite,
                5,
                300
            );

            hotelManager.rooms.AddRange(new[]
            {
                room1, room2, room3, room4, room5
            });

            /* ---------------------------------- */

            var reservation1 = new Reservation(
                guest1.id, room1.id,
                today.AddDays(2), today.AddDays(5),
                room1.pricePerNight);

            var reservation2 = new Reservation(
                guest2.id, room2.id,
                today.AddDays(3), today.AddDays(7),
                room2.pricePerNight);

            var reservation3 = new Reservation(
                guest3.id, room3.id,
                today.AddDays(10), today.AddDays(13),
                room3.pricePerNight);

            var reservation4 = new Reservation(
                guest1.id, room4.id,
                today.AddDays(15), today.AddDays(20),
                room4.pricePerNight);

            var reservation5 = new Reservation(
                guest2.id, room5.id,
                today.AddDays(25), today.AddDays(30),
                room5.pricePerNight);

            reservation2.status = Status.Canceled;
            reservation4.status = Status.Completed;

            hotelManager.reserations.AddRange(new[]
            {
                reservation1, reservation2, reservation3,
                reservation4, reservation5
            });

            /* ---------------------------------- */

            var morningShift = new Shift(
                ShiftType.Morning,
                today
            );

            var afternoonShift = new Shift(
                ShiftType.Afternoon,
                today
            );

            hotelManager.shifts.AddRange(new[]
            {
                morningShift,
                afternoonShift
            });

            /* ---------------------------------- */

            var employee1 = new Employee(
                "Petar",
                "Peric",
                new DateOnly(1985, 4, 10),
                morningShift.id,
                Sex.Male,
                Position.Receptionist
            );

            var employee2 = new Employee(
                "Luka",
                "Basic",
                new DateOnly(1990, 2, 5),
                morningShift.id,
                Sex.Male,
                Position.Valet
            );

            var employee3 = new Employee(
                "Ante",
                "Knez",
                new DateOnly(1980, 6, 14),
                morningShift.id,
                Sex.Male,
                Position.Chef
            );

            var employee4 = new Employee(
                "Marija",
                "Maric",
                new DateOnly(1992, 7, 18),
                afternoonShift.id,
                Sex.Female,
                Position.Receptionist
            );

            var employee5 = new Employee(
                "Ivana",
                "Jukic",
                new DateOnly(1988, 11, 22),
                afternoonShift.id,
                Sex.Female,
                Position.Valet
            );

            var employee6 = new Employee(
                "Josip",
                "Kovacevic",
                new DateOnly(1982, 9, 3),
                afternoonShift.id,
                Sex.Male,
                Position.Chef
            );

            hotelManager.employees.AddRange(new[]
            {
                employee1, employee2, employee3,
                employee4, employee5, employee6
            });
        }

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
                    if (choice == "1")
                    {
                        Console.Write("Unesite broj sobe: ");
                        if (!int.TryParse(Console.ReadLine(), out int number))
                        {
                            Console.WriteLine("Broj sobe mora biti broj!\n");
                            continue;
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
                    }

                    else if (choice == "2")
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
                                continue;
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
                    }

                    else
                    {
                        Console.WriteLine("Neispravna opcija!\n");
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

        static void ReservationMenu(HotelManager hotelManager)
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
                    List<Reservation> reservations = hotelManager.GetAllReservations();

                    if (reservations.Count == 0)
                    {
                        Console.WriteLine("Nema evidentiranih rezervacija!\n");
                        return;
                    }

                    foreach (Reservation reservation in reservations)
                    {
                        Guest? guest = hotelManager.FindGuest(reservation.guestId);
                        Room? room = hotelManager.FindRoom(reservation.roomId);

                        string guestName = guest != null
                            ? $"{guest.name} {guest.surname}"
                            : "Nepoznat gost";

                        string roomInfo = room != null
                            ? $"Soba {room.number} ({room.category})"
                            : "Nepoznata soba";

                        string status = reservation.status switch
                        {
                            Status.Confirmed => "Potvrđena",
                            Status.Canceled => "Otkazana",
                            Status.Completed => "Završena",
                            _ => "Nepoznat status"
                        };

                        Console.WriteLine(
                            $"[{reservation.id}] {guestName} | " +
                            $"{roomInfo} | " +
                            $"{reservation.firstDay:yyyy-MM-dd} -> {reservation.lastDay:yyyy-MM-dd} | " +
                            $"{reservation.stays} noći | " +
                            $"{reservation.totalPrice:N2} € | " +
                            $"{status}\n"
                        );
                    }
                }

                else if (user_input == "2")
                {
                    if (hotelManager.guests.Count == 0)
                    {
                        Console.WriteLine("Nema registriranih gostiju.");
                        return;
                    }

                    Console.WriteLine("\n===== POPIS GOSTIJU =====");

                    foreach (Guest guest in hotelManager.guests)
                    {
                        Console.WriteLine(
                            $"ID: {guest.id} | {guest.name} {guest.surname} | {guest.email}"
                        );
                    }

                    Console.Write("\nUnesite ID gosta: ");
                    if (!Guid.TryParse(Console.ReadLine(), out Guid guestId))
                    {
                        Console.WriteLine("Neispravan ID gosta!\n");
                        return;
                    }

                    Guest? selectedGuest = hotelManager.FindGuest(guestId);
                    if (selectedGuest == null)
                    {
                        Console.WriteLine("Gost ne postoji!\n");
                        return;
                    }

                    Console.Write("\nDatum dolaska (YYYY-MM-DD): ");
                    if (!DateOnly.TryParseExact(Console.ReadLine(), "YYYY-MM-DD", out DateOnly firstDay))
                    {
                        Console.WriteLine("Neispravan datum dolaska!\n");
                        return;
                    }

                    Console.Write("\nDatum odlaska (YYYY-MM-DD): ");
                    if (!DateOnly.TryParseExact(Console.ReadLine(), "YYYY-MM-DD", out DateOnly lastDay))
                    {
                        Console.WriteLine("Neispravan datum odlaska!\n");
                        return;
                    }

                    if (firstDay >= lastDay)
                    {
                        Console.WriteLine("Datum odlaska mora biti nakon datuma dolaska!\n");
                        return;
                    }

                    List<Room> availableRooms = hotelManager.GetAvailableRooms(firstDay, lastDay);
                    if (availableRooms.Count == 0)
                    {
                        Console.WriteLine("Nema slobodnih soba za odabrano razdoblje!\n");
                        return;
                    }

                    Console.WriteLine("\n===== SLOBODNE SOBE =====");

                    foreach (Room room in availableRooms)
                    {
                        int reservationCount = hotelManager.GetRoomReservationCount(room.id);

                        Console.WriteLine(
                            $"[{room.id}] Soba {room.number} | " +
                            $"{room.floor}. kat | " +
                            $"{room.category} | " +
                            $"{room.capacity} osobe | " +
                            $"{room.pricePerNight:N2} €/noć | " +
                            $"broj rezervacija: {reservationCount}"
                        );
                    }

                    Console.Write("\nUnesite ID sobe: ");
                    if (!Guid.TryParse(Console.ReadLine(), out Guid roomId))
                    {
                        Console.WriteLine("Neispravan ID sobe!\n");
                        return;
                    }

                    Room? selectedRoom = hotelManager.FindRoom(roomId);
                    if (selectedRoom == null || !availableRooms.Any(r => r.id == selectedRoom.id))
                    {
                        Console.WriteLine("Soba ne postoji ili nije slobodna za odabrano razdoblje!\n");
                        return;
                    }

                    // Kreiranje rezervacije
                    Reservation reservation = new Reservation(
                        selectedGuest.id,
                        selectedRoom.id,
                        firstDay,
                        lastDay,
                        selectedRoom.pricePerNight
                    );

                    hotelManager.reserations.Add(reservation);
                    Console.WriteLine("\nRezervacija uspješno dodana!\n");
                }

                else if (user_input == "3")
                {
                    Console.WriteLine("1. Pretraživanje po ID-u rezervacije");
                    Console.WriteLine("2. Pretraživanje po prezimenu gosta");
                    Console.Write("Odaberite opciju: ");

                    string choice = Console.ReadLine();
                    if (choice == "1")
                    {
                        Console.Write("Unesite ID rezervacije: ");
                        if (!Guid.TryParse(Console.ReadLine(), out Guid reservationId))
                        {
                            Console.WriteLine("Neispravan ID rezervacije!\n");
                            break;
                        }

                        var reservation = hotelManager.FindReservation(reservationId);
                        if (reservation != null)
                        {
                            var guest = hotelManager.FindGuest(reservation.guestId);
                            var room = hotelManager.FindRoom(reservation.roomId);

                            if (guest != null && room != null)
                            {
                                string status = reservation.status switch
                                {
                                    Status.Confirmed => "Potvrđena",
                                    Status.Canceled => "Otkazana",
                                    Status.Completed => "Završena",
                                    _ => "Nepoznat status"
                                };

                                Console.WriteLine(
                                    $"[{reservation.id}] " +
                                    $"{guest.name} {guest.surname} | " +
                                    $"Soba {room.number} ({room.category}) | " +
                                    $"{reservation.firstDay:yyyy-MM-dd} -> {reservation.lastDay:yyyy-MM-dd} | " +
                                    $"{reservation.stays} noći | " +
                                    $"{reservation.totalPrice},00 € | " +
                                    $"{status}\n"
                                );
                            }

                            else
                            {
                                Console.WriteLine("Podaci o gostu ili sobi nisu pronađeni!\n");
                            }
                        }

                        else
                        {
                            Console.WriteLine("Rezervacija nije pronađena!\n");
                        }
                    }

                    else if (choice == "2")
                    {
                        Console.Write("Unesite prezime gosta: ");
                        string lastName = Console.ReadLine();

                        var matchingGuests = hotelManager.guests
                            .Where(g => g.surname.Equals(
                                lastName,
                                StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        if (matchingGuests.Count == 0)
                        {
                            Console.WriteLine("Gost s unesenim prezimenom nije pronađen!\n");
                            break;
                        }

                        foreach (var guest in matchingGuests)
                        {
                            var guestReservations = hotelManager.GetGuestReservations(guest.id);
                            if (guestReservations.Count == 0)
                            {
                                Console.WriteLine(
                                    $"\nGost {guest.name} {guest.surname} nema rezervacija!\n"
                                );

                                continue;
                            }

                            foreach (var reservation in guestReservations)
                            {
                                var room = hotelManager.FindRoom(reservation.roomId);
                                if (room != null)
                                {
                                    string status = reservation.status switch
                                    {
                                        Status.Confirmed => "Potvrđena",
                                        Status.Canceled => "Otkazana",
                                        Status.Completed => "Završena",
                                        _ => "Nepoznat status"
                                    };

                                    Console.WriteLine(
                                        $"[{reservation.id}] " +
                                        $"{guest.name} {guest.surname} | " +
                                        $"Soba {room.number} ({room.category}) | " +
                                        $"{reservation.firstDay:yyyy-MM-dd} -> {reservation.lastDay:yyyy-MM-dd} | " +
                                        $"{reservation.stays} noći | " +
                                        $"{reservation.totalPrice},00 € | " +
                                        $"{status}"
                                    );

                                    Console.WriteLine();
                                }

                                else
                                {
                                    Console.WriteLine($"Soba za rezervaciju {reservation.id} nije pronađena!\n");
                                }
                            }
                        }

                        break;
                    }

                    else
                    {
                        Console.WriteLine("Neispravna opcija!\n");
                    }
                }

                else if (user_input == "4")
                {
                    Console.Write("Unesite ID rezervacije: ");
                    if (!Guid.TryParse(Console.ReadLine(), out Guid reservationId))
                    {
                        Console.WriteLine("Neispravan ID rezervacije!\n");
                        break;
                    }

                    var reservation = hotelManager.FindReservation(reservationId);
                    if (reservation == null)
                    {
                        Console.WriteLine("Rezervacija nije pronađena!\n");
                        break;
                    }

                    if (reservation.status != Status.Confirmed)
                    {
                        Console.WriteLine("Moguće je uređivati samo potvrđene rezervacije!\n");
                        break;
                    }

                    var room = hotelManager.FindRoom(reservation.roomId);
                    var guest = hotelManager.FindGuest(reservation.guestId);

                    if (room == null || guest == null)
                    {
                        Console.WriteLine("Podaci o sobi ili gostu nisu pronađeni!\n");
                        break;
                    }

                    Console.Write("Unesite novi datum dolaska (YYYY-MM-DD) (0 za staru vrijednost): ");
                    string new_first_day_string = Console.ReadLine();

                    DateOnly newFirstDay = reservation.firstDay;
                    if (new_first_day_string != "0" && !DateOnly.TryParse(new_first_day_string, out newFirstDay))
                    {
                        Console.WriteLine("Neispravan datum dolaska!\n");
                        break;
                    }

                    Console.Write("Unesite novi datum odlaska (YYYY-MM-DD) (0 za staru vrijednost): ");
                    string new_last_day_string = Console.ReadLine();

                    DateOnly newLastDay = reservation.lastDay;
                    if (new_last_day_string != "0" && !DateOnly.TryParse(new_last_day_string, out newLastDay))
                    {
                        Console.WriteLine("Neispravan datum odlaska!\n");
                        break;
                    }

                    if (newLastDay <= newFirstDay)
                    {
                        Console.WriteLine("Datum odlaska mora biti nakon datuma dolaska!\n");
                        break;
                    }

                    bool roomAvailable = !hotelManager.reserations.Any(r =>
                        r.id != reservation.id &&
                        r.roomId == reservation.roomId &&
                        r.status == Status.Confirmed &&
                        newFirstDay < r.lastDay &&
                        newLastDay > r.firstDay
                    );

                    if (!roomAvailable)
                    {
                        Console.WriteLine("Soba nije slobodna u odabranom terminu!\n");
                        break;
                    }

                    Console.Write("Potvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    reservation.firstDay = newFirstDay;
                    reservation.lastDay = newLastDay;
                    reservation.updateTime = DateTime.Now;
                    reservation.stays = newLastDay.DayNumber - newFirstDay.DayNumber;
                    reservation.totalPrice = room.pricePerNight * reservation.stays;

                    Console.WriteLine("Rezervacija uspješno ažurirana!\n");
                }

                else if (user_input == "5")
                {
                    Console.Write("Unesite ID rezervacije: ");
                    if (!Guid.TryParse(Console.ReadLine(), out Guid reservationId))
                    {
                        Console.WriteLine("Neispravan ID rezervacije!\n");
                        break;
                    }

                    var reservation = hotelManager.FindReservation(reservationId);
                    if (reservation == null)
                    {
                        Console.WriteLine("Rezervacija nije pronađena!\n");
                        break;
                    }

                    var guest = hotelManager.FindGuest(reservation.guestId);
                    var room = hotelManager.FindRoom(reservation.roomId);

                    if (guest == null || room == null)
                    {
                        Console.WriteLine("Podaci o gostu ili sobi nisu pronađeni!\n");
                        break;
                    }

                    if (reservation.status == Status.Completed)
                    {
                        Console.WriteLine("\nNije moguće obrisati završenu rezervaciju!\n");
                        break;
                    }

                    DateTime arrivalDate = reservation.firstDay.ToDateTime(TimeOnly.MinValue);
                    TimeSpan timeUntilArrival = arrivalDate - DateTime.Now;

                    if (timeUntilArrival.TotalHours <= 48)
                    {
                        Console.WriteLine(
                            "\nRezervaciju nije moguće obrisati jer je do dolaska ostalo 48 sati ili manje!\n"
                        );
                        break;
                    }

                    Console.Write("Potvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    hotelManager.reserations.Remove(reservation);
                    Console.WriteLine("Rezervacija uspješno obrisana!\n");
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

        static void RoomMenu(HotelManager hotelManager)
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
                    if (hotelManager.rooms.Count == 0)
                    {
                        Console.WriteLine("Nema dostupnih soba!\n");
                        continue;
                    }

                    foreach (Room room in hotelManager.rooms)
                    {
                        int reservationCount = hotelManager.GetRoomReservationCount(room.id);

                        Console.WriteLine(
                            $"[{room.id}] Soba {room.number} | " +
                            $"{room.floor}. kat | " +
                            $"{room.category} | " +
                            $"{room.capacity} osobe | " +
                            $"{room.pricePerNight},00 €/noć | " +
                            $"broj rezervacija: {reservationCount}"
                        );
                    }
                }

                else if (user_input == "2")
                {
                    Console.Write("Unesite broj sobe: ");
                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("Neispravan unos broja sobe!\n");
                        continue;
                    }

                    if (hotelManager.FindRoomByNumber(number) != null)
                    {
                        Console.WriteLine("Soba s tim brojem već postoji!\n");
                        continue;
                    }

                    Console.Write("Unesite kat: ");
                    if (!int.TryParse(Console.ReadLine(), out int floor))
                    {
                        Console.WriteLine("Neispravan unos kata!\n");
                        continue;
                    }

                    Console.WriteLine("\nOdaberite kategoriju:");
                    Console.WriteLine("1. Standard");
                    Console.WriteLine("2. Deluxe");
                    Console.WriteLine("3. Suite");
                    Console.Write("Odabir: ");

                    Category category;

                    switch (Console.ReadLine())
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
                            Console.WriteLine("Neispravna kategorija!\n");
                            continue;
                    }

                    Console.Write("\nUnesite kapacitet (broj osoba): ");
                    int capacity = int.Parse(Console.ReadLine());

                    Console.Write("Unesite cijenu noćenja (€): ");
                    int pricePerNight = int.Parse(Console.ReadLine());

                    Console.Write("\nPotvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    Room newRoom = new Room(number, floor, category, capacity, pricePerNight);

                    hotelManager.rooms.Add(newRoom);
                    Console.WriteLine("\nSoba je uspješno dodana!");
                }

                else if (user_input == "3")
                {
                    Console.WriteLine("1. Pretraživanje po broju sobe");
                    Console.WriteLine("2. Pretraživanje po kategoriji");
                    Console.Write("\nOdaberite način pretraživanja: ");

                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("\nUnesite broj sobe: ");
                        if (!int.TryParse(Console.ReadLine(), out int number))
                        {
                            Console.WriteLine("Neispravan unos!\n");
                            continue;
                        }

                        Room? room = hotelManager.FindRoomByNumber(number);
                        if (room == null)
                        {
                            Console.WriteLine("Soba nije pronađena!\n");
                            continue;
                        }

                        int reservationCount = hotelManager.GetRoomReservationCount(room.id);

                        Console.WriteLine(
                            $"[{room.id}] Soba {room.number} | " +
                            $"{room.floor}. kat | " +
                            $"{room.category} | " +
                            $"{room.capacity} osobe | " +
                            $"{room.pricePerNight},00 €/noć | " +
                            $"broj rezervacija: {reservationCount}"
                        );
                    }

                    else if (choice == "2")
                    {
                        Console.WriteLine("\nOdaberite kategoriju:");
                        Console.WriteLine("1. Standard");
                        Console.WriteLine("2. Deluxe");
                        Console.WriteLine("3. Suite");
                        Console.Write("\nOdabir: ");

                        Category category;

                        switch (Console.ReadLine())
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
                                Console.WriteLine("Neispravna kategorija!\n");
                                continue;
                        }

                        List<Room> foundRooms = hotelManager.FindRoomsByCategory(category);
                        if (foundRooms.Count == 0)
                        {
                            Console.WriteLine("\nNema soba u odabranoj kategoriji!\n");
                            break;
                        }

                        foreach (Room foundRoom in foundRooms)
                        {
                            int count = hotelManager.GetRoomReservationCount(foundRoom.id);

                            Console.WriteLine(
                                $"[{foundRoom.id}] Soba {foundRoom.number} | " +
                                $"{foundRoom.floor}. kat | " +
                                $"{foundRoom.category} | " +
                                $"{foundRoom.capacity} osobe | " +
                                $"{foundRoom.pricePerNight},00 €/noć | " +
                                $"broj rezervacija: {count}"
                            );
                        }
                    }

                    else
                    {
                        Console.WriteLine("Neispravan odabir!\n");
                    }
                }

                else if (user_input == "4")
                {
                    Console.WriteLine("1. Brisanje po ID-u");
                    Console.WriteLine("2. Brisanje po broju sobe");
                    Console.Write("\nOdaberite način brisanja: ");

                    Room? room = null;

                    string choice = Console.ReadLine();
                    if (choice == "1")
                    {
                        Console.Write("\nUnesite ID sobe: ");

                        if (!Guid.TryParse(Console.ReadLine(), out Guid roomId))
                        {
                            Console.WriteLine("Neispravan ID!\n");
                            continue;
                        }

                        room = hotelManager.FindRoom(roomId);
                    }

                    else if (choice == "2")
                    {
                        Console.Write("\nUnesite broj sobe: ");

                        if (!int.TryParse(Console.ReadLine(), out int number))
                        {
                            Console.WriteLine("Neispravan broj sobe!\n");
                            continue;
                        }

                        room = hotelManager.FindRoomByNumber(number);
                    }

                    else
                    {
                        Console.WriteLine("Neispravan odabir!\n");
                    }

                    if (room == null)
                    {
                        Console.WriteLine("\nSoba nije pronađena!\n");
                        continue;
                    }

                    int confirmedReservations = hotelManager.GetConfirmedRoomReservationCount(room.id);
                    if (confirmedReservations > 0)
                    {
                        Console.WriteLine("\nNije moguće obrisati sobu!");
                        Console.WriteLine($"Soba ima {confirmedReservations} potvrđenih rezervacija.\n");

                        continue;
                    }

                    Console.Write("\nPotvrdite radnju (y ili n): ");
                    string confirmation = Console.ReadLine();

                    if (confirmation != "y" && confirmation != "yes")
                    {
                        Console.WriteLine("Odustajem...\n");
                        continue;
                    }

                    hotelManager.rooms.Remove(room);
                    Console.WriteLine("Soba je uspješno obrisana!\n");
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

        static void StaffMenu(HotelManager hotelManager)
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
                    if (hotelManager.shifts.Count == 0)
                    {
                        Console.WriteLine("Nema evidentiranih smjena!\n");
                        continue;
                    }

                    foreach (var shift in hotelManager.shifts.OrderBy(s => s.date))
                    {
                        string shiftName = shift.type switch
                        {
                            ShiftType.Morning => "Jutarnja",
                            ShiftType.Afternoon => "Popodnevna",
                            _ => "Nepoznata"
                        };

                        Console.WriteLine($"\nSmjena: {shiftName} {shift.date}");
                        var employeesInShift = hotelManager.employees
                            .Where(e => e.shiftId == shift.id)
                            .ToList();

                        if (employeesInShift.Count == 0)
                        {
                            Console.WriteLine("Nema zaposlenika u ovoj smjeni!\n");
                            continue;
                        }

                        foreach (var employee in employeesInShift)
                        {
                            string positionName = employee.position switch
                            {
                                Position.Receptionist => employee.sex == Sex.Male ? "Recepcionar" : "Recepcionarka",
                                Position.Valet => employee.sex == Sex.Male ? "Sobar" : "Sobarica",
                                Position.Chef => employee.sex == Sex.Male ? "Kuhar" : "Kuharica",
                                _ => "Nepoznata pozicija"
                            };

                            Console.WriteLine(
                                $"\t{positionName}: {employee.name} {employee.surname} ({employee.birthDay.Year})"
                            );
                        }
                    }

                    Console.Write("\n");
                }

                else if (user_input == "2")
                {
                    Console.Write("Unesite datum smjene (YYYY-MM-DD): ");
                    if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly shiftDate))
                    {
                        Console.WriteLine("Neispravan datum!\n");
                        continue;
                    }

                    Console.WriteLine("\nOdaberite tip smjene:");
                    Console.WriteLine("1. Jutarnja");
                    Console.WriteLine("2. Popodnevna");

                    Console.Write("Odabir: ");

                    if (!int.TryParse(Console.ReadLine(), out int shiftChoice) ||
                        shiftChoice < 1 || shiftChoice > 2)
                    {
                        Console.WriteLine("Neispravan odabir!\n");
                        continue;
                    }

                    ShiftType shiftType = shiftChoice == 1
                        ? ShiftType.Morning
                        : ShiftType.Afternoon;

                    List<Employee> selectedEmployees = new();

                    var positions = new[]
                    {
                        (Position.Receptionist, 1, "recepcionara"),
                        (Position.Valet, 2, "sobara/sobarice"),
                        (Position.Chef, 1, "kuhara")
                    };

                    foreach (var (position, count, name) in positions)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            var availableEmployees = hotelManager.employees
                                .Where(e =>
                                    e.position == position &&
                                    e.shiftId == Guid.Empty &&
                                    !selectedEmployees.Contains(e))
                                .ToList();

                            if (availableEmployees.Count == 0)
                            {
                                Console.WriteLine($"Nema dovoljno dostupnih zaposlenika za poziciju: {name}!\n");
                                continue;
                            }

                            for (int j = 0; j < availableEmployees.Count; j++)
                            {
                                var employee = availableEmployees[j];

                                string positionName = employee.position switch
                                {
                                    Position.Receptionist => employee.sex == Sex.Male ? "Recepcionar" : "Recepcionarka",
                                    Position.Valet => employee.sex == Sex.Male ? "Sobar" : "Sobarica",
                                    Position.Chef => employee.sex == Sex.Male ? "Kuhar" : "Kuharica",
                                    _ => "Nepoznato"
                                };

                                Console.WriteLine(
                                    $"{j + 1}. {positionName}: {employee.name} {employee.surname} ({employee.birthDay.Year})");
                            }

                            Console.Write("Odaberite zaposlenika: ");
                            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                                choice < 1 || choice > availableEmployees.Count)
                            {
                                Console.WriteLine("Neispravan odabir!\n");
                                return;
                            }

                            selectedEmployees.Add(availableEmployees[choice - 1]);
                        }
                    }

                    Shift newShift = new Shift(shiftType, shiftDate);
                    hotelManager.shifts.Add(newShift);

                    foreach (var employee in selectedEmployees)
                    {
                        employee.shiftId = newShift.id;
                        employee.updateTime = DateTime.Now;
                    }

                    Console.WriteLine("\nSmjena je uspješno kreirana!\n");
                }

                else if (user_input == "3")
                {
                    Console.Write("Unesite ime: ");
                    string name = Console.ReadLine();

                    Console.Write("Unesite prezime: ");
                    string surname = Console.ReadLine();

                    Console.Write("Unesite datum rođenja: ");
                    string date_string = Console.ReadLine();

                    Console.Write("Unesite spol: ");
                    string sex_string = Console.ReadLine();

                    Console.Write("Unesite position: ");
                    string position_string = Console.ReadLine();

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

                    if (string.IsNullOrEmpty(sex_string))
                    {
                        Console.WriteLine("Email ne može biti prazan!\n");
                        continue;
                    }

                    if (sex_string != "m".ToLower() && sex_string != "z".ToLower() && sex_string != "ž".ToLower())
                    {
                        Console.WriteLine("Krivi spol!\n");
                        continue;
                    }

                    if (string.IsNullOrEmpty(position_string))
                    {
                        Console.WriteLine("Pozicija ne može biti prazna!\n");
                        continue;
                    }

                    if (!new[] {"recepcionar", "recepcionarka", "sobar", "sobarica", "kuhar", "kuharica"}.Contains(position_string.ToLower()))
                    {
                        Console.WriteLine("Pozicija ne postoji!\n");
                        continue;
                    }

                    Sex sex = sex_string switch
                    {
                        "m" => Sex.Male,
                        "z" or "ž" => Sex.Female,
                        _ => Sex.Female
                    };

                    Position position = position_string switch
                    {
                        "recepcionar" or "recepcionarka" => Position.Receptionist,
                        "sobar" or "sobarka" => Position.Valet,
                        "kuhar" or "kuharica" => Position.Chef,
                        _ => Position.Receptionist
                    };

                    Employee employee = new Employee(name, surname, date, Guid.Empty, sex, position);
                    hotelManager.employees.Add(employee);

                    Console.WriteLine("Zaposlenik uspješno dodan!\n");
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
                    ReservationMenu(hotelManager);
                }

                else if (user_input == "3")
                {
                    RoomMenu(hotelManager);
                }

                else if (user_input == "4")
                {
                    StaffMenu(hotelManager);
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
            GenerateTestData(hotelManager);

            hotelManager.UpdateExpiredReservations();

            Console.WriteLine("Upravitelj hotela");
            MainMenu(hotelManager);
        }
    }
}
