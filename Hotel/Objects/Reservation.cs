using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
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
        public int stays { get; set; }
        public int totalPrice { get; set; }
        public Status status { get; set; }

        public Reservation(Guid guestId, Guid roomId, DateOnly firstDay, DateOnly lastDay, int room_price)
        {
            id = Guid.NewGuid();
            creationDate = DateTime.Now;
            updateTime = DateTime.Now;

            this.guestId = guestId;
            this.roomId = roomId;
            this.firstDay = firstDay;
            this.lastDay = lastDay;
            stays = lastDay.DayNumber - firstDay.DayNumber;
            totalPrice = room_price * stays;
            status = Status.Confirmed;
        }
    }
}
