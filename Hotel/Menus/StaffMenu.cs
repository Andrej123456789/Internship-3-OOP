using Hotel;
using Hotel.Objects;

namespace Hotel.Menus
{
    public static class StaffMenu
    {
        public static void Show(HotelManager hotelManager)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Osoblje izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ShowAllShifts(hotelManager);
                        break;

                    case "2":
                        CreateShift(hotelManager);
                        break;

                    case "3":
                        AddEmployee(hotelManager);
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("1 - Prikaz svih smjena");
            Console.WriteLine("2 - Kreiranje nove smjene");
            Console.WriteLine("3 - Dodavanje zaposlenika");
            Console.WriteLine("4 - Povratak na prethodni izbornik");
        }

        private static void ShowAllShifts(HotelManager hotelManager)
        {
            if (hotelManager.shifts.Count == 0)
            {
                Console.WriteLine("Nema evidentiranih smjena!\n");
                return;
            }

            foreach (var shift in hotelManager.shifts.OrderBy(s => s.date))
            {
                DisplayShift(shift, hotelManager);
            }

            Console.WriteLine();
        }

        private static void DisplayShift(Shift shift, HotelManager hotelManager)
        {
            string shiftName = GetShiftName(shift.type);

            Console.WriteLine($"\nSmjena: {shiftName} {shift.date}");

            var employeesInShift = hotelManager.employees
                .Where(e => e.shiftId == shift.id)
                .ToList();

            if (employeesInShift.Count == 0)
            {
                Console.WriteLine("Nema zaposlenika u ovoj smjeni!\n");
                return;
            }

            foreach (var employee in employeesInShift)
            {
                DisplayEmployee(employee);
            }
        }

        private static string GetShiftName(ShiftType shiftType)
        {
            return shiftType switch
            {
                ShiftType.Morning => "Jutarnja",
                ShiftType.Afternoon => "Popodnevna",
                _ => "Nepoznata"
            };
        }

        private static void DisplayEmployee(Employee employee)
        {
            string positionName = GetPositionName(employee.position, employee.sex);

            Console.WriteLine(
                $"\t{positionName}: {employee.name} {employee.surname} ({employee.birthDay.Year})"
            );
        }

        private static string GetPositionName(Position position, Sex sex)
        {
            return position switch
            {
                Position.Receptionist =>
                    sex == Sex.Male ? "Recepcionar" : "Recepcionarka",

                Position.Valet =>
                    sex == Sex.Male ? "Sobar" : "Sobarica",

                Position.Chef =>
                    sex == Sex.Male ? "Kuhar" : "Kuharica",

                _ => "Nepoznata pozicija"
            };
        }

        private static void CreateShift(HotelManager hotelManager)
        {
            if (!TryReadShiftDate(out DateOnly shiftDate))
                return;

            if (!TryReadShiftType(out ShiftType shiftType))
                return;

            List<Employee> selectedEmployees = SelectEmployeesForShift(hotelManager);

            if (selectedEmployees == null)
            {
                Console.WriteLine("Smjena nije kreirana!\n");
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            Shift newShift = new Shift(shiftType, shiftDate);

            hotelManager.shifts.Add(newShift);

            foreach (var employee in selectedEmployees)
            {
                employee.shiftId = newShift.id;
                employee.updateTime = DateTime.Now;
            }

            Console.WriteLine("Smjena je uspješno kreirana!\n");
        }

        private static bool TryReadShiftDate(out DateOnly shiftDate)
        {
            Console.Write("Unesite datum smjene (YYYY-MM-DD): ");

            return DateOnly.TryParseExact(
                Console.ReadLine(),
                "yyyy-MM-dd",
                out shiftDate
            );
        }

        private static bool TryReadShiftType(out ShiftType shiftType)
        {
            Console.WriteLine("\nOdaberite tip smjene:");
            Console.WriteLine("1. Jutarnja");
            Console.WriteLine("2. Popodnevna");

            Console.Write("Odabir: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > 2)
            {
                Console.WriteLine("Neispravan odabir!\n");
                shiftType = default;
                return false;
            }

            shiftType = choice == 1
                ? ShiftType.Morning
                : ShiftType.Afternoon;

            return true;
        }

        private static List<Employee> SelectEmployeesForShift(HotelManager hotelManager)
        {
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
                        Console.WriteLine(
                            $"Nema dovoljno dostupnih zaposlenika za poziciju: {name}!\n"
                        );

                        return null;
                    }

                    DisplayAvailableEmployees(availableEmployees);

                    if (!TrySelectEmployee(
                        availableEmployees,
                        out Employee selectedEmployee))
                    {
                        return null;
                    }

                    selectedEmployees.Add(selectedEmployee);
                }
            }

            return selectedEmployees;
        }

        private static void DisplayAvailableEmployees(List<Employee> availableEmployees)
        {
            for (int i = 0; i < availableEmployees.Count; i++)
            {
                Employee employee = availableEmployees[i];

                string positionName = GetPositionName(
                    employee.position,
                    employee.sex
                );

                Console.WriteLine(
                    $"{i + 1}. {positionName}: " +
                    $"{employee.name} {employee.surname} " +
                    $"({employee.birthDay.Year})"
                );
            }
        }

        private static bool TrySelectEmployee(List<Employee> availableEmployees, out Employee selectedEmployee)
        {
            Console.Write("Odaberite zaposlenika: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > availableEmployees.Count)
            {
                Console.WriteLine("Neispravan odabir!\n");
                selectedEmployee = null;
                return false;
            }

            selectedEmployee = availableEmployees[choice - 1];
            return true;
        }

        private static void AddEmployee(HotelManager hotelManager)
        {
            if (!TryReadEmployeeData(
                out string name,
                out string surname,
                out DateOnly birthDate,
                out Sex sex,
                out Position position))
            {
                return;
            }

            if (!ConfirmAction())
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            Employee employee = new Employee(
                name,
                surname,
                birthDate,
                Guid.Empty,
                sex,
                position
            );

            hotelManager.employees.Add(employee);

            Console.WriteLine("Zaposlenik uspješno dodan!\n");
        }

        private static bool TryReadEmployeeData(
            out string name,
            out string surname,
            out DateOnly birthDate,
            out Sex sex,
            out Position position)
        {
            Console.Write("Unesite ime: ");
            name = Console.ReadLine()?.Trim();

            Console.Write("Unesite prezime: ");
            surname = Console.ReadLine()?.Trim();

            Console.Write("Unesite datum rođenja (YYYY-MM-DD): ");
            string dateString = Console.ReadLine();

            Console.Write("Unesite spol (m/ž): ");
            string sexString = Console.ReadLine()?.Trim().ToLower();

            Console.Write("Unesite poziciju: ");
            string positionString = Console.ReadLine()?.Trim().ToLower();

            birthDate = default;
            sex = default;
            position = default;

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
                dateString,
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

            if (!TryParseSex(sexString, out sex))
            {
                Console.WriteLine("Krivi spol!\n");
                return false;
            }

            if (!TryParsePosition(positionString, out position))
            {
                Console.WriteLine("Pozicija ne postoji!\n");
                return false;
            }

            return true;
        }

        private static bool TryParseSex(string sexString, out Sex sex)
        {
            switch (sexString)
            {
                case "m":
                    sex = Sex.Male;
                    return true;

                case "z":
                case "ž":
                    sex = Sex.Female;
                    return true;

                default:
                    sex = default;
                    return false;
            }
        }

        private static bool TryParsePosition(string positionString, out Position position)
        {
            switch (positionString)
            {
                case "recepcionar":
                case "recepcionarka":
                    position = Position.Receptionist;
                    return true;

                case "sobar":
                case "sobarica":
                case "sobarka":
                    position = Position.Valet;
                    return true;

                case "kuhar":
                case "kuharica":
                    position = Position.Chef;
                    return true;

                default:
                    position = default;
                    return false;
            }
        }

        private static bool ConfirmAction()
        {
            Console.Write("Potvrdite radnju (y ili n): ");
            string confirmation = Console.ReadLine()?.Trim().ToLower();

            return confirmation == "y" || confirmation == "yes";
        }
    }
}
