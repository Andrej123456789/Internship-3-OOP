using Hotel.Objects;
using Hotel.Menus;
using System.Globalization;
using System.Linq;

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
                    GuestSignInMenu.Show(hotelManager);
                }

                else if (user_input == "2")
                {
                    ReservationMenu.Show(hotelManager);
                }

                else if (user_input == "3")
                {
                    RoomMenu.Show(hotelManager);
                }

                else if (user_input == "4")
                {
                    StaffMenu.Show(hotelManager);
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
