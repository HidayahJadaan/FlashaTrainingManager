using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem.Models
{
    public class Trainee : Person
    {
        public Trainee(int id, string name, string email) : base(id, name, email)
        {

        }

        public override string GetPersonalInformation()
        {
            return $"- {Name} (Email: {Email})";
        }
    }
}
