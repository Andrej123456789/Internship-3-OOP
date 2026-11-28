using Hotel;
using Hotel.Objects;
using System;
using System.Linq;

namespace Hotel.Menus
{
    public static class GuestMenu
    {
        public static void Show(HotelManager hotelManager, Guid guestId)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Gosti izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ShowGuestReservations(hotelManager, guestId);
                        break;

                    case "2":
                        CreateReservation(hotelManager, guestId);
                        break;

                    case "3":
                        SearchRooms(hotelManager);
                        break;

                    case "4":
                        CancelReservation(hotelManager, guestId);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("1 - Moje rezervacije");
            Console.WriteLine("2 - Nova rezervacija");
            Console.WriteLine("3 - Pretraživanje soba");
            Console.WriteLine("4 - Otkazivanje rezervacije");
            Console.WriteLine("5 - Povratak na prethodni izbornik");
        }

        private static void ShowGuestReservations(HotelManager hotelManager, Guid guestId)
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
                    continue;

                string status = GetReservationStatus(reservation.status);

                Console.WriteLine(
                    $"[{reservation.id}] Soba {room.number} ({room.category}) | " +
                    $"{reservation.firstDay:yyyy-MM-dd} -> {reservation.lastDay:yyyy-MM-dd} | " +
                    $"{reservation.stays} noći | " +
                    $"{reservation.totalPrice:F2} € | " +
                    $"{status}\n"
                );
            }
        }

        private static string GetReservationStatus(Status status)
        {
            return status switch
            {
                Status.Confirmed => "Potvrđena",
                Status.Canceled => "Otkazana",
                Status.Completed => "Završena",
                _ => "Nepoznato"
            };
        }
        private static void CreateReservation(HotelManager hotelManager, Guid guestId)
        {
            if (!TryReadReservationDates(out DateOnly firstDay, out DateOnly lastDay))
                return;

            var availableRooms = hotelManager.GetAvailableRooms(firstDay, lastDay);

            if (availableRooms.Count == 0)
            {
                Console.WriteLine("Nema slobodnih soba!\n");
                return;
            }

            DisplayRooms(hotelManager, availableRooms);

            Console.Write("Unesite ID sobe: ");
            string idInput = Console.ReadLine();

            if (!Guid.TryParse(idInput, out Guid roomId))
            {
                Console.WriteLine("Netočan oblik ID-a!\n");
                return;
            }

            var selectedRoom = hotelManager.FindRoom(roomId);

            if (selectedRoom == null)
            {
                Console.WriteLine("Soba ne postoji!\n");
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            Reservation reservation = new Reservation(
                guestId,
                selectedRoom.id,
                firstDay,
                lastDay,
                selectedRoom.pricePerNight
            );

            hotelManager.reserations.Add(reservation);
            Console.WriteLine("Rezervacija uspješno stvorena!\n");
        }

        private static bool TryReadReservationDates(out DateOnly firstDay, out DateOnly lastDay)
        {
            firstDay = default;
            lastDay = default;

            Console.Write("Unesite datum dolaska: ");
            string firstDateInput = Console.ReadLine();

            Console.Write("Unesite datum odlaska: ");
            string lastDateInput = Console.ReadLine();

            if (!DateOnly.TryParseExact(
                firstDateInput,
                "yyyy-MM-dd",
                out firstDay))
            {
                Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                return false;
            }

            if (!DateOnly.TryParseExact(
                lastDateInput,
                "yyyy-MM-dd",
                out lastDay))
            {
                Console.WriteLine("Točan oblik datuma je YYYY-MM-DD!\n");
                return false;
            }

            if (firstDay < DateOnly.FromDateTime(DateTime.Today))
            {
                Console.WriteLine("Datum dolaska ne može biti u prošlosti!\n");
                return false;
            }

            if (lastDay <= firstDay)
            {
                Console.WriteLine("Datum odlaska mora biti nakon datuma dolaska!\n");
                return false;
            }

            return true;
        }

        private static void SearchRooms(HotelManager hotelManager)
        {
            Console.WriteLine("1. Pretraživanje po broju sobe");
            Console.WriteLine("2. Pretraživanje po kategoriji");

            Console.Write("Odaberite opciju: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchRoomByNumber(hotelManager);
                    break;

                case "2":
                    SearchRoomsByCategory(hotelManager);
                    break;

                default:
                    Console.WriteLine("Neispravna opcija!\n");
                    break;
            }
        }

        private static void SearchRoomByNumber(HotelManager hotelManager)
        {
            Console.Write("Unesite broj sobe: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Broj sobe mora biti broj!\n");
                return;
            }

            var room = hotelManager.FindRoomByNumber(number);

            if (room == null)
            {
                Console.WriteLine("Soba nije pronađena!\n");
                return;
            }

            DisplayRoom(hotelManager, room);
        }

        private static void SearchRoomsByCategory(HotelManager hotelManager)
        {
            Console.WriteLine("1. Standard");
            Console.WriteLine("2. Deluxe");
            Console.WriteLine("3. Suite");

            Console.Write("Odaberite kategoriju: ");
            string choice = Console.ReadLine();

            Category? category = choice switch
            {
                "1" => Category.Standard,
                "2" => Category.Deluxe,
                "3" => Category.Suite,
                _ => null
            };

            if (category == null)
            {
                Console.WriteLine("Neispravan odabir!\n");
                return;
            }

            var rooms = hotelManager.FindRoomsByCategory(category.Value);

            if (rooms.Count == 0)
            {
                Console.WriteLine("Nema soba u odabranoj kategoriji!\n");
                return;
            }

            DisplayRooms(hotelManager, rooms);
        }

        private static void CancelReservation(HotelManager hotelManager, Guid guestId)
        {
            var reservations = hotelManager.GetGuestReservations(guestId);

            if (reservations.Count == 0)
            {
                Console.WriteLine("Nemate rezerviranih soba!\n");
                return;
            }

            foreach (var reservation in reservations)
            {
                var room = hotelManager.FindRoom(reservation.roomId);

                Console.WriteLine(
                    $"ID rezervacije: {reservation.id} | " +
                    $"Soba: {room?.number} | " +
                    $"Dolazak: {reservation.firstDay} | " +
                    $"Odlazak: {reservation.lastDay}\n"
                );
            }

            Console.Write("Unesite ID rezervacije: ");
            string reservationIdInput = Console.ReadLine();

            if (!Guid.TryParse(reservationIdInput, out Guid reservationId))
            {
                Console.WriteLine("Neispravan ID rezervacije!\n");
                return;
            }

            var selectedReservation = reservations
                .FirstOrDefault(r => r.id == reservationId);

            if (selectedReservation == null)
            {
                Console.WriteLine("Rezervacija nije pronađena!\n");
                return;
            }

            if (selectedReservation.status != Status.Confirmed)
            {
                Console.WriteLine("Ovu rezervaciju nije moguće otkazati!\n");
                return;
            }

            DateTime arrivalDate = selectedReservation.firstDay
                .ToDateTime(TimeOnly.MinValue);

            if (arrivalDate <= DateTime.Now.AddHours(48))
            {
                Console.WriteLine(
                    "Rezervaciju nije moguće otkazati. " +
                    "Do dolaska je preostalo 48 sati ili manje!\n"
                );
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            selectedReservation.status = Status.Canceled;
            selectedReservation.updateTime = DateTime.Now;

            Console.WriteLine("Rezervacija je uspješno otkazana!\n");
        }

        private static void DisplayRooms(HotelManager hotelManager, System.Collections.Generic.IEnumerable<Room> rooms)
        {
            foreach (var room in rooms)
            {
                DisplayRoom(hotelManager, room);
            }
        }

        private static void DisplayRoom(HotelManager hotelManager, Room room)
        {
            int reservationCount =
                hotelManager.GetRoomReservationCount(room.id);

            Console.WriteLine(
                $"[{room.id}] Soba {room.number} | " +
                $"{room.floor}. kat | " +
                $"{room.category} | " +
                $"{room.capacity} osobe | " +
                $"{room.pricePerNight:N2} €/noć | " +
                $"broj rezervacija: {reservationCount}\n"
            );
        }

        private static bool ConfirmAction()
        {
            Console.Write("Potvrdite radnju (y ili n): ");
            string confirmation = Console.ReadLine();

            return confirmation.Equals(
                "y",
                StringComparison.OrdinalIgnoreCase
            ) ||
            confirmation.Equals(
                "yes",
                StringComparison.OrdinalIgnoreCase
            );
        }
    }
}
