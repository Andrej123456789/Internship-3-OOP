using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public enum Sex
    {
        Male,
        Female
    }

    public enum Position
    {
        Receptionist,
        Valet,
        Chef
    }

    public class Employee : Person
    {
        public Guid id { get; init; }
        public DateTime creationDate { get; init; }
        public DateTime updateTime { get; set; }
        public Guid shiftId { get; set; }
        public Sex sex { get; set; }
        public Position position { get; set; }
    }
}
