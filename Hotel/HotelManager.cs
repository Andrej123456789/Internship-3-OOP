using Hotel.Objects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel
{
    public class HotelManager
    {
        public List<Guest> guests { get; set; } = new();
        public List<Reservation> reserations { get; set; } = new();
        public List<Room> rooms { get; set; } = new();
        public List<Employee> employees { get; set; } = new();
        public List<Shift> shifts { get; set; } = new();

        public Guest? FindGuest(Guid guestId)
        {
            return guests.FirstOrDefault(g => g.id == guestId);
        }

        public Guest? LoginGuest(string email, string password)
        {
            return guests.FirstOrDefault(g => g.email == email && g.password == password);
        }

        public bool EmailExists(string email)
        {
            return guests.Any(g => g.email == email);
        }

        public Room? FindRoom(Guid roomId)
        {
            return rooms.FirstOrDefault(r => r.id == roomId);
        }

        public Room? FindRoomByNumber(int number)
        {
            return rooms.FirstOrDefault(r => r.number == number);
        }

        public List<Room> FindRoomsByCategory(Category category)
        {
            return rooms
                .Where(r => r.category == category)
                .ToList();
        }

        public List<Room> GetAvailableRooms(DateOnly firstDay, DateOnly lastDay)
        {
            return rooms
                .Where(room => !reserations.Any(r =>
                    r.roomId == room.id &&
                    r.status == Status.Confirmed &&
                    firstDay < r.lastDay &&
                    lastDay > r.firstDay))
                .ToList();
        }

        public int GetRoomReservationCount(Guid roomId)
        {
            return reserations.Count(r => r.roomId == roomId);
        }

        public int GetConfirmedRoomReservationCount(Guid roomId)
        {
            return reserations.Count(r =>
                r.roomId == roomId &&
                r.status == Status.Confirmed);
        }

        public List<Reservation> GetGuestReservations(Guid guestId)
        {
            return reserations
                .Where(r => r.guestId == guestId)
                .OrderBy(r => r.firstDay)
                .ToList();
        }

        public Reservation? FindReservation(Guid reservationId)
        {
            return reserations.FirstOrDefault(r => r.id == reservationId);
        }

        public List<Reservation> GetReservationsByRoom(Guid roomId)
        {
            return reserations
                .Where(r => r.roomId == roomId)
                .ToList();
        }

        public List<Reservation> GetAllReservations()
        {
            return reserations
                .OrderBy(r => r.firstDay)
                .ToList();
        }

        public void UpdateExpiredReservations()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            foreach (var reservation in reserations)
            {
                if (reservation.status == Status.Confirmed &&
                    reservation.lastDay <= today)
                {
                    reservation.status = Status.Completed;
                    reservation.updateTime = DateTime.Now;
                }
            }
        }
    }
}
