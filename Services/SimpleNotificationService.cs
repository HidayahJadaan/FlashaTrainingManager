using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem.Services
{
    public class SimpleNotificationService : INotification
    {
        public void NotifySuccessMessage(string message)
        {
            Console.WriteLine("[SUCCESS] " + message);
        }

        public void NotifyERRORMessage(string message)
        {
            Console.WriteLine("[ERROR] " + message);
        }
    }

}
