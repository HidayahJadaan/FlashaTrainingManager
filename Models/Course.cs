using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public int Capacity { get; set; }
        public int AvailableSeats { get; set; }
        //==================================
        public Course(int id, string title, int duration, int capacity, int availableSeats)
        {
            Id = id;
            Title = title;
            Duration = duration;
            Capacity = capacity;
            AvailableSeats = availableSeats;
        }
        //===================================
        public bool TryReserveSeat()
        {
            if (AvailableSeats <= 0)
            {
                return false;
            }

            AvailableSeats--;
            return true;
        }
    }
}
