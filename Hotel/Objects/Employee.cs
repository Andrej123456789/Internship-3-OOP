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

        public Employee(string name, string surname, DateOnly birthDay, Guid shiftId, Sex sex, Position position)
        {
            id = Guid.NewGuid();
            creationDate = DateTime.Now;
            updateTime = DateTime.Now;

            this.name = name;
            this.surname = surname;
            this.birthDay = birthDay;
            this.shiftId = shiftId;
            this.sex = sex;
            this.position = position;
        }
    }
}
