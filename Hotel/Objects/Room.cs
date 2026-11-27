using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Objects
{
    public enum Category
    {
        Standard,
        Deluxe,
        Suite
    }

    public class Room
    {
        public Guid id { get; init; }
        public DateTime creationDate { get; init; }
        public DateTime updateTime { get; set; }
        public int number { get; set; }
        public int floor { get; set; }
        public Category category { get; set; }
        public int capacity { get; set; }
        public int pricePerNight { get; set; }

        public Room(int number, int floor, Category category, int capacity, int pricePerNight)
        {
            id = Guid.NewGuid();
            creationDate = DateTime.Now;
            updateTime = DateTime.Now;

            this.number = number;
            this.floor = floor;
            this.category = category;
            this.capacity = capacity;
            this.pricePerNight = pricePerNight;
        }
    }
}
