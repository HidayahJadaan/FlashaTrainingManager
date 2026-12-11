using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int TraineeId { get; set; }
        public int CourseId { get; set; }
    }

}
