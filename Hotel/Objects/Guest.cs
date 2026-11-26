using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public class Guest : Person
    {
        public string email { get; set; }
        public string password { get; set; }

        public Guest(string name, string surname, DateOnly birthDay, string email, string password)
        {
            this.name = name;
            this.surname = surname;
            this.birthDay = birthDay;
            this.email = email;
            this.password = password;
        }

        ~Guest()
        {

        }
    }
}
