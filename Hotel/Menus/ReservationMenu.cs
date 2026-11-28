using Hotel;
using Hotel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Menus
{
    public static class ReservationMenu
    {
        public static void Show(HotelManager hotelManager)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Rezervacije izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();
                switch (userInput)
                {
                    case "1":
                        ShowAllReservations(hotelManager);
                        break;

                    case "2":
                        AddReservation(hotelManager);
                        break;

                    case "3":
                        SearchReservation(hotelManager);
                        break;

                    case "4":
                        EditReservation(hotelManager);
                        break;

                    case "5":
                        DeleteReservation(hotelManager);
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("1 - Prikaz svih rezervacija");
            Console.WriteLine("2 - Dodavanje rezervacije");
            Console.WriteLine("3 - Pretraživanje rezervacije");
            Console.WriteLine("4 - Uređivanje rezervacije");
            Console.WriteLine("5 - Brisanje rezervacije");
            Console.WriteLine("6 - Povratak na prethodni izbornik");
        }

        private static void ShowAllReservations(HotelManager hotelManager)
        {
            List<Reservation> reservations =
                hotelManager.GetAllReservations();

            if (reservations.Count == 0)
            {
                Console.WriteLine("Nema evidentiranih rezervacija!\n");
                return;
            }

            foreach (Reservation reservation in reservations)
            {
                DisplayReservation(hotelManager, reservation);
            }

            Console.WriteLine();
        }

        private static void DisplayReservation(HotelManager hotelManager, Reservation reservation)
        {
            Guest guest = hotelManager.FindGuest(reservation.guestId);
            Room room = hotelManager.FindRoom(reservation.roomId);

            string guestName = guest != null
                ? $"{guest.name} {guest.surname}"
                : "Nepoznat gost";

            string roomInfo = room != null
                ? $"Soba {room.number} ({room.category})"
                : "Nepoznata soba";

            string status = GetReservationStatus(reservation.status);

            Console.WriteLine(
                $"[{reservation.id}] {guestName} | " +
                $"{roomInfo} | " +
                $"{reservation.firstDay:yyyy-MM-dd} -> " +
                $"{reservation.lastDay:yyyy-MM-dd} | " +
                $"{reservation.stays} noći | " +
                $"{reservation.totalPrice:N2} € | " +
                $"{status}\n"
            );
        }

        private static string GetReservationStatus(Status status)
        {
            return status switch
            {
                Status.Confirmed => "Potvrđena",
                Status.Canceled => "Otkazana",
                Status.Completed => "Završena",
                _ => "Nepoznat status"
            };
        }

        private static void AddReservation(HotelManager hotelManager)
        {
            Guest selectedGuest = SelectGuest(hotelManager);

            if (selectedGuest == null)
                return;

            if (!TryReadReservationDates(
                out DateOnly firstDay,
                out DateOnly lastDay))
            {
                return;
            }

            List<Room> availableRooms =
                hotelManager.GetAvailableRooms(firstDay, lastDay);

            if (availableRooms.Count == 0)
            {
                Console.WriteLine(
                    "Nema slobodnih soba za odabrano razdoblje!\n");
                return;
            }

            DisplayRooms(hotelManager, availableRooms);

            Console.Write("\nUnesite ID sobe: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid roomId))
            {
                Console.WriteLine("Neispravan ID sobe!\n");
                return;
            }

            Room selectedRoom = hotelManager.FindRoom(roomId);

            if (selectedRoom == null ||
                !availableRooms.Any(r => r.id == selectedRoom.id))
            {
                Console.WriteLine(
                    "Soba ne postoji ili nije slobodna za odabrano razdoblje!\n");
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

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

        private static Guest SelectGuest(HotelManager hotelManager)
        {
            if (hotelManager.guests.Count == 0)
            {
                Console.WriteLine("Nema registriranih gostiju!\n");
                return null;
            }

            foreach (Guest guest in hotelManager.guests)
            {
                Console.WriteLine(
                    $"ID: {guest.id} | " +
                    $"{guest.name} {guest.surname} | " +
                    $"{guest.email}"
                );
            }

            Console.Write("\nUnesite ID gosta: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid guestId))
            {
                Console.WriteLine("Neispravan ID gosta!\n");
                return null;
            }

            Guest selectedGuest = hotelManager.FindGuest(guestId);

            if (selectedGuest == null)
            {
                Console.WriteLine("Gost ne postoji!\n");
                return null;
            }

            return selectedGuest;
        }

        private static bool TryReadReservationDates(out DateOnly firstDay, out DateOnly lastDay)
        {
            firstDay = default;
            lastDay = default;

            Console.Write("\nDatum dolaska (YYYY-MM-DD): ");

            if (!DateOnly.TryParseExact(
                Console.ReadLine(),
                "yyyy-MM-dd",
                out firstDay))
            {
                Console.WriteLine("Neispravan datum dolaska!\n");
                return false;
            }

            Console.Write("\nDatum odlaska (YYYY-MM-DD): ");

            if (!DateOnly.TryParseExact(
                Console.ReadLine(),
                "yyyy-MM-dd",
                out lastDay))
            {
                Console.WriteLine("Neispravan datum odlaska!\n");
                return false;
            }

            if (firstDay >= lastDay)
            {
                Console.WriteLine(
                    "Datum odlaska mora biti nakon datuma dolaska!\n");
                return false;
            }

            return true;
        }

        private static void SearchReservation(HotelManager hotelManager)
        {
            Console.WriteLine("1. Pretraživanje po ID-u rezervacije");
            Console.WriteLine("2. Pretraživanje po prezimenu gosta");

            Console.Write("Odaberite opciju: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchReservationById(hotelManager);
                    break;

                case "2":
                    SearchReservationsByGuestSurname(hotelManager);
                    break;

                default:
                    Console.WriteLine("Neispravna opcija!\n");
                    break;
            }
        }

        private static void SearchReservationById(HotelManager hotelManager)
        {
            Console.Write("Unesite ID rezervacije: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid reservationId))
            {
                Console.WriteLine("Neispravan ID rezervacije!\n");
                return;
            }

            Reservation reservation =
                hotelManager.FindReservation(reservationId);

            if (reservation == null)
            {
                Console.WriteLine("Rezervacija nije pronađena!\n");
                return;
            }

            Guest guest = hotelManager.FindGuest(reservation.guestId);
            Room room = hotelManager.FindRoom(reservation.roomId);

            if (guest == null || room == null)
            {
                Console.WriteLine(
                    "Podaci o gostu ili sobi nisu pronađeni!\n");
                return;
            }

            DisplayReservation(hotelManager, reservation);
        }

        private static void SearchReservationsByGuestSurname(HotelManager hotelManager)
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
                Console.WriteLine(
                    "Gost s unesenim prezimenom nije pronađen!\n");
                return;
            }

            foreach (Guest guest in matchingGuests)
            {
                var reservations =
                    hotelManager.GetGuestReservations(guest.id);

                if (reservations.Count == 0)
                {
                    Console.WriteLine(
                        $"Gost {guest.name} {guest.surname} " +
                        "nema rezervacija!\n");
                    continue;
                }

                foreach (Reservation reservation in reservations)
                {
                    Room room = hotelManager.FindRoom(reservation.roomId);

                    if (room == null)
                    {
                        Console.WriteLine(
                            $"Soba za rezervaciju {reservation.id} " +
                            "nije pronađena!\n");
                        continue;
                    }

                    DisplayReservation(hotelManager, reservation);
                }
            }
        }

        private static void EditReservation(HotelManager hotelManager)
        {
            Reservation reservation = SelectReservation(hotelManager);

            if (reservation == null)
                return;

            if (reservation.status != Status.Confirmed)
            {
                Console.WriteLine(
                    "Moguće je uređivati samo potvrđene rezervacije!\n");
                return;
            }

            Room room = hotelManager.FindRoom(reservation.roomId);
            Guest guest = hotelManager.FindGuest(reservation.guestId);

            if (room == null || guest == null)
            {
                Console.WriteLine(
                    "Podaci o sobi ili gostu nisu pronađeni!\n");
                return;
            }

            if (!TryReadUpdatedDates(reservation, out DateOnly newFirstDay, out DateOnly newLastDay))
            {
                return;
            }

            if (!IsRoomAvailable(hotelManager, reservation, newFirstDay, newLastDay))
            {
                Console.WriteLine(
                    "Soba nije slobodna u odabranom terminu!\n");
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            reservation.firstDay = newFirstDay;
            reservation.lastDay = newLastDay;
            reservation.updateTime = DateTime.Now;
            reservation.stays = newLastDay.DayNumber - newFirstDay.DayNumber;

            reservation.totalPrice = room.pricePerNight * reservation.stays;
            Console.WriteLine("Rezervacija uspješno ažurirana!\n");
        }

        private static Reservation SelectReservation(HotelManager hotelManager)
        {
            Console.Write("Unesite ID rezervacije: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid reservationId))
            {
                Console.WriteLine("Neispravan ID rezervacije!\n");
                return null;
            }

            Reservation reservation =
                hotelManager.FindReservation(reservationId);

            if (reservation == null)
            {
                Console.WriteLine("Rezervacija nije pronađena!\n");
                return null;
            }

            return reservation;
        }

        private static bool TryReadUpdatedDates(Reservation reservation, out DateOnly newFirstDay, out DateOnly newLastDay)
        {
            newFirstDay = reservation.firstDay;
            newLastDay = reservation.lastDay;

            Console.Write(
                "Unesite novi datum dolaska " +
                "(YYYY-MM-DD) (0 za staru vrijednost): ");

            string firstDayInput = Console.ReadLine();

            if (firstDayInput != "0" &&
                !DateOnly.TryParseExact(
                    firstDayInput,
                    "yyyy-MM-dd",
                    out newFirstDay))
            {
                Console.WriteLine("Neispravan datum dolaska!\n");
                return false;
            }

            Console.Write(
                "Unesite novi datum odlaska " +
                "(YYYY-MM-DD) (0 za staru vrijednost): ");

            string lastDayInput = Console.ReadLine();

            if (lastDayInput != "0" &&
                !DateOnly.TryParseExact(
                    lastDayInput,
                    "yyyy-MM-dd",
                    out newLastDay))
            {
                Console.WriteLine("Neispravan datum odlaska!\n");
                return false;
            }

            if (newLastDay <= newFirstDay)
            {
                Console.WriteLine(
                    "Datum odlaska mora biti nakon datuma dolaska!\n");
                return false;
            }

            return true;
        }

        private static bool IsRoomAvailable(HotelManager hotelManager, Reservation reservation, DateOnly firstDay, DateOnly lastDay)
        {
            return !hotelManager.reserations.Any(r =>
                r.id != reservation.id &&
                r.roomId == reservation.roomId &&
                r.status == Status.Confirmed &&
                firstDay < r.lastDay &&
                lastDay > r.firstDay
            );
        }

        private static void DeleteReservation(HotelManager hotelManager)
        {
            Reservation reservation = SelectReservation(hotelManager);

            if (reservation == null)
                return;

            Guest guest = hotelManager.FindGuest(reservation.guestId);
            Room room = hotelManager.FindRoom(reservation.roomId);

            if (guest == null || room == null)
            {
                Console.WriteLine(
                    "Podaci o gostu ili sobi nisu pronađeni!\n");
                return;
            }

            if (reservation.status == Status.Completed)
            {
                Console.WriteLine(
                    "Nije moguće obrisati završenu rezervaciju!\n");
                return;
            }

            DateTime arrivalDate =
                reservation.firstDay.ToDateTime(TimeOnly.MinValue);

            TimeSpan timeUntilArrival =
                arrivalDate - DateTime.Now;

            if (timeUntilArrival.TotalHours <= 48)
            {
                Console.WriteLine(
                    "Rezervaciju nije moguće obrisati jer je " +
                    "do dolaska ostalo 48 sati ili manje!\n");
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            reservation.updateTime = DateTime.Now;
            hotelManager.reserations.Remove(reservation);

            Console.WriteLine("Rezervacija uspješno obrisana!\n");
        }

        private static void DisplayRooms(HotelManager hotelManager, IEnumerable<Room> rooms)
        {
            foreach (Room room in rooms)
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
                $"broj rezervacija: {reservationCount}"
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
