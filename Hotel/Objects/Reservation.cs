using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public enum Status
    {
        Confirmed,
        Canceled,
        Completed,
    }
    public class Reservation
    {
        public Guid id { get; init; }
        public DateTime creationDate { get; init; }
        public DateTime updateTime { get; set; }
        public Guid guestId { get; set; }
        public Guid roomId { get; set; }
        public DateOnly firstDay { get; set; }
        public DateOnly lastDay { get; set; }
        public int stays { get; init; }
        public int totalPrice { get; init; }
        public Status status { get; set; }
    }
}
