using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem.Services
{
    //PART D;

    public interface INotification
    {
        void NotifySuccessMessage(string message);
        void NotifyERRORMessage(string message);
    }
}
