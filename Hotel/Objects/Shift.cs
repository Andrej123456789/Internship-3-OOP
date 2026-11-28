using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public enum ShiftType
    {
        Morning,
        Afternoon
    }

    public class Shift
    {
        public Guid id { get; init; }
        public DateTime creationDate { get; init; }
        public DateTime updateTime { get; set; }
        public ShiftType type { get; set; }
        public DateOnly date { get; set; }

        public Shift(ShiftType type, DateOnly date)
        {
            id = Guid.NewGuid();
            creationDate = DateTime.Now;
            updateTime = DateTime.Now;

            this.type = type;
            this.date = date;
        }
    }
}
