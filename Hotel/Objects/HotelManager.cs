using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public class HotelManager
    {
        public List<Guest> guests { get; set; } = new();
        public List<Reservation> reserations { get; set; } = new();
        public List<Room> rooms { get; set; } = new();
        public List<Employee> employees { get; set; } = new();
        public List<Shift> shifts { get; set; } = new();
    }
}
