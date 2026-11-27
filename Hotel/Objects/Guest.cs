using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public class Guest : Person
    {
        public Guid id { get; init; }
        public DateTime creationDate { get; init; }
        public DateTime updateTime { get; set; }
        public string email { get; set; }
        public string password { get; set; }

        public Guest(string name, string surname, DateOnly birthDay, string email, string password)
        {
            id = Guid.NewGuid();
            creationDate = DateTime.Now;
            updateTime = DateTime.Now;

            this.name = name;
            this.surname = surname;
            this.birthDay = birthDay;
            this.email = email;
            this.password = password;
        }
    }
}
