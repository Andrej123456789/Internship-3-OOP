using Hotel;
using Hotel.Objects;
using System;
using System.Collections.Generic;

namespace Hotel.Menus
{
    public static class RoomMenu
    {
        public static void Show(HotelManager hotelManager)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Sobe izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ShowAllRooms(hotelManager);
                        break;

                    case "2":
                        AddRoom(hotelManager);
                        break;

                    case "3":
                        SearchRooms(hotelManager);
                        break;

                    case "4":
                        DeleteRoom(hotelManager);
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
            Console.WriteLine("1 - Prikaz svih soba");
            Console.WriteLine("2 - Dodavanje nove sobe");
            Console.WriteLine("3 - Pretraživanje soba");
            Console.WriteLine("4 - Brisanje sobe");
            Console.WriteLine("5 - Povratak na prethodni izbornik");
        }

        private static void ShowAllRooms(HotelManager hotelManager)
        {
            if (hotelManager.rooms.Count == 0)
            {
                Console.WriteLine("Nema dostupnih soba!\n");
                return;
            }

            DisplayRooms(hotelManager, hotelManager.rooms);
            Console.WriteLine();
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
                $"broj rezervacija: {reservationCount}\n"
            );
        }

        private static void AddRoom(HotelManager hotelManager)
        {
            if (!TryReadRoomData(
                hotelManager,
                out int number,
                out int floor,
                out Category category,
                out int capacity,
                out int pricePerNight))
            {
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            Room newRoom = new Room(
                number,
                floor,
                category,
                capacity,
                pricePerNight
            );

            hotelManager.rooms.Add(newRoom);
            Console.WriteLine("\nSoba je uspješno dodana!\n");
        }

        private static bool TryReadRoomData(
            HotelManager hotelManager,
            out int number,
            out int floor,
            out Category category,
            out int capacity,
            out int pricePerNight)
        {
            number = 0;
            floor = 0;
            category = Category.Standard;
            capacity = 0;
            pricePerNight = 0;

            Console.Write("Unesite broj sobe: ");

            if (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.WriteLine("Neispravan unos broja sobe!\n");
                return false;
            }

            if (hotelManager.FindRoomByNumber(number) != null)
            {
                Console.WriteLine("Soba s tim brojem već postoji!\n");
                return false;
            }

            Console.Write("Unesite kat: ");

            if (!int.TryParse(Console.ReadLine(), out floor))
            {
                Console.WriteLine("Neispravan unos kata!\n");
                return false;
            }

            Console.WriteLine("\nOdaberite kategoriju:");
            Console.WriteLine("1. Standard");
            Console.WriteLine("2. Deluxe");
            Console.WriteLine("3. Suite");
            Console.Write("Odabir: ");

            if (!TryReadCategory(out category))
            {
                Console.WriteLine("Neispravna kategorija!\n");
                return false;
            }

            Console.Write("\nUnesite kapacitet (broj osoba): ");

            if (!int.TryParse(Console.ReadLine(), out capacity) ||
                capacity <= 0)
            {
                Console.WriteLine("Kapacitet mora biti pozitivan broj!\n");
                return false;
            }

            Console.Write("Unesite cijenu noćenja (€): ");

            if (!int.TryParse(Console.ReadLine(), out pricePerNight) || pricePerNight <= 0)
            {
                Console.WriteLine("Cijena mora biti pozitivan broj!\n");
                return false;
            }

            return true;
        }

        private static bool TryReadCategory(out Category category)
        {
            category = Category.Standard;

            switch (Console.ReadLine())
            {
                case "1":
                    category = Category.Standard;
                    return true;

                case "2":
                    category = Category.Deluxe;
                    return true;

                case "3":
                    category = Category.Suite;
                    return true;

                default:
                    return false;
            }
        }

        private static void SearchRooms(HotelManager hotelManager)
        {
            Console.WriteLine("1. Pretraživanje po broju sobe");
            Console.WriteLine("2. Pretraživanje po kategoriji");

            Console.Write("\nOdaberite način pretraživanja: ");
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
                    Console.WriteLine("Neispravan odabir!\n");
                    break;
            }
        }

        private static void SearchRoomByNumber(HotelManager hotelManager)
        {
            Console.Write("\nUnesite broj sobe: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Neispravan unos!\n");
                return;
            }

            Room room = hotelManager.FindRoomByNumber(number);

            if (room == null)
            {
                Console.WriteLine("Soba nije pronađena!\n");
                return;
            }

            DisplayRoom(hotelManager, room);
        }

        private static void SearchRoomsByCategory(HotelManager hotelManager)
        {
            Console.WriteLine("\nOdaberite kategoriju:");
            Console.WriteLine("1. Standard");
            Console.WriteLine("2. Deluxe");
            Console.WriteLine("3. Suite");
            Console.Write("\nOdabir: ");

            if (!TryReadCategory(out Category category))
            {
                Console.WriteLine("Neispravna kategorija!\n");
                return;
            }

            List<Room> foundRooms = hotelManager.FindRoomsByCategory(category);

            if (foundRooms.Count == 0)
            {
                Console.WriteLine(
                    "\nNema soba u odabranoj kategoriji!\n");
                return;
            }

            DisplayRooms(hotelManager, foundRooms);
        }

        private static void DeleteRoom(HotelManager hotelManager)
        {
            Room room = SelectRoomForDeletion(hotelManager);

            if (room == null)
                return;

            int confirmedReservations = hotelManager.GetConfirmedRoomReservationCount(room.id);

            if (confirmedReservations > 0)
            {
                Console.WriteLine("\nNije moguće obrisati sobu!");
                Console.WriteLine(
                    $"Soba ima {confirmedReservations} " +
                    "potvrđenih rezervacija.\n");

                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            room.updateTime = DateTime.Now;
            hotelManager.rooms.Remove(room);

            Console.WriteLine("Soba je uspješno obrisana!\n");
        }

        private static Room SelectRoomForDeletion(HotelManager hotelManager)
        {
            Console.WriteLine("1. Brisanje po ID-u");
            Console.WriteLine("2. Brisanje po broju sobe");

            Console.Write("\nOdaberite način brisanja: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return SelectRoomById(hotelManager);

                case "2":
                    return SelectRoomByNumber(hotelManager);

                default:
                    Console.WriteLine("Neispravan odabir!\n");
                    return null;
            }
        }

        private static Room SelectRoomById(HotelManager hotelManager)
        {
            Console.Write("\nUnesite ID sobe: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid roomId))
            {
                Console.WriteLine("Neispravan ID!\n");
                return null;
            }

            return hotelManager.FindRoom(roomId);
        }

        private static Room SelectRoomByNumber(HotelManager hotelManager)
        {
            Console.Write("\nUnesite broj sobe: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Neispravan broj sobe!\n");
                return null;
            }

            return hotelManager.FindRoomByNumber(number);
        }

        private static bool ConfirmAction()
        {
            Console.Write("\nPotvrdite radnju (y ili n): ");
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
