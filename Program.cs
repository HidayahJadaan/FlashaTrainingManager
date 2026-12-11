using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFlashaManagementSystem
{

    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Person(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }

        public virtual string GetPersonalInformation() 
        {
            return $"- {Name} (Email: {Email})";
        }
    }
    //================================
    public class Trainee : Person
    {
        public Trainee(int id, string name, string email) : base(id, name ,email)
        {

        }

        public override string GetPersonalInformation()
        {
            return $"- {Name} (Email: {Email})";
        }
    }
    //================================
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
    //=========================
    public class Enrollment
    {
        public int Id { get; set; }
        public int TraineeId { get; set; }
        public int CourseId { get; set; }
    }

    //=================================
    //PART D;

    public interface INotification 
    {
        void NotifySuccessMessage(string message);
        void NotifyERRORMessage(string message);
    }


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





    //=================================
    internal class Program
    {
          static  List<Trainee> trainees = new List<Trainee>();
          static List<Course> courses = new List<Course>();
          static List<Enrollment> enrollments = new List<Enrollment>();
            static INotification notifier = new SimpleNotificationService();

        static void Main(string[] args)
        {
            ///======================================================
            courses.Add(new Course(1, "Full Stack Development", 40, 20, 2));
            courses.Add(new Course(2, "Cyber Security", 30, 15, 5));
            courses.Add(new Course(3, "Artificial Intelligence", 50, 25, 1));

            //====================================

            int choice = 0;

            while (choice != 6) 
            {
                Console.WriteLine("\n=== Simple FLASHA TRAINING CENTER ===");
                Console.WriteLine("1. List Available Courses"); ;
                Console.WriteLine("2. Register a new Trainee");
                Console.WriteLine("3. List Trainees");
                Console.WriteLine("4. Enroll a Trainee in a Course");
                Console.WriteLine("5. List Enrollments Report");
                Console.WriteLine("6. Exit");

            Console.WriteLine("Enter Your choice From the Main Menu");
                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    ListAvailabelCourses();
                }
                else if (choice == 2) 
                {
                    RegisterNewTrainee();
                }
                else if (choice == 3)
                {
                    ListTrainees();
                }
                else if (choice == 4) 
                {
                    EnrollTraineeInCourse();
                }
                else if (choice == 5) 
                {
                    ListEnrollmentsReport();
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Thank YOU, Exiting the program...");
                }
                else {
                    notifier.NotifyERRORMessage("Invalid choice. Please try again."); 
                }

            }



        } // End of Main method

        //===============================
        static void ListAvailabelCourses()
        {
            Console.WriteLine("\n--- Courses List ---");
            foreach (var course in courses) 
            {
                Console.WriteLine($"- {course.Title} " +
                    $"(Duration: {course.Duration} hours," +
                    $" Available Seats: " +
                    $"{course.AvailableSeats}/{course.Capacity})");
            }
        }
        //===============================
        static void RegisterNewTrainee() 
        {
            Console.WriteLine("\n--- Register New Trainee ---");
            Console.Write("Enter Trainee Name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name)) 
            {
                notifier.NotifyERRORMessage("Name Can't be blank");
            }
            Console.Write("Enter Trainee Email: ");
            string email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email))
            {
                notifier.NotifyERRORMessage("Email Can't be blank");
            }

            int newId = trainees.Count + 1;
            Trainee newTrainee = new Trainee(newId, name, email);
            trainees.Add(newTrainee);
            notifier.NotifySuccessMessage($"Trainee registered successfully");

        }
        //================================
        static void ListTrainees() 
        {
            if (trainees.Count == 0)
                Console.WriteLine("No Trainees yet.");
            Console.WriteLine("\n--- Trainees List ---");
            foreach (var trainee in trainees) 
            {
                Console.WriteLine(trainee.GetPersonalInformation());
            }
        }

        //====================================
        static void EnrollTraineeInCourse() 
        {
            Console.WriteLine("\n--- Enroll Trainee in Course ---");
            Console.Write("Enter Trainee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int traineeId))
            {
                notifier.NotifyERRORMessage("Invalid Trainee ID.");
                return;
            }
            //=========================================
            Console.Write("Enter Course ID: ");
            //int courseId = int.Parse(Console.ReadLine());
            if (!int.TryParse(Console.ReadLine(), out int courseId)
                {
                notifier.NotifyERRORMessage("Inalid Course Id");
            }
            //=====================================
            var trainee = trainees.FirstOrDefault(t => t.Id == traineeId);
            var course = courses.FirstOrDefault(c => c.Id == courseId);
            if (trainee == null)
            {
                notifier.NotifyERRORMessage("Trainee not found.");
                return;
            }
            if (course == null)
            {
                notifier.NotifyERRORMessage("Course not found.");
                return;
            }
            var existingEnrollments = enrollments.Where(e => e.TraineeId == traineeId
        && e.CourseId == courseId);

            if (existingEnrollments.Count() > 0)
            {
                notifier.NotifyERRORMessage("Trainee already enrolled!");
                return;
            }

            if (course.AvailableSeats <= 0)
            {
                notifier.NotifyERRORMessage("No available seats in the selected course.");
                return;
            }

        

            Enrollment newEnrollment = new Enrollment
            {
                Id = enrollments.Count + 1,
                TraineeId = traineeId,
                CourseId = courseId
            };
            enrollments.Add(newEnrollment);
            course.AvailableSeats--;
            notifier.NotifySuccessMessage($"Trainee {trainee.Name} enrolled in {course.Title} successfully.");


        }
        //================================================
        static void ListEnrollmentsReport()
        {
            Console.WriteLine("\n--- Enrollments Report ---");
            foreach (var enrollment in enrollments)
            {
                var trainee = trainees.FirstOrDefault(t => t.Id == enrollment.TraineeId);
                var course = courses.FirstOrDefault(c => c.Id == enrollment.CourseId);
                Console.WriteLine($"- {trainee.Name} enrolled in {course.Title}");
            }

            Console.WriteLine("==================================");
            Console.WriteLine("Final Report");
            Console.WriteLine("==================================");
            foreach (var course in courses)
            {
                int count = 0;
                Console.WriteLine($"Title: {course.Title}");
                foreach (var enrol in enrollments) 
                {
                    if (enrol.CourseId == course.Id) 
                    {
                        var trainee = trainees.FirstOrDefault(tr => tr.Id == enrol.TraineeId);
                        count++;
                    }

                }
                if (count == 0)
                {
                    Console.WriteLine("No Trainees Enrolled yet;");
                }
                else 
                {
                    Console.WriteLine($"Total Enrolled: {count}");
                }
                
            }





        }

        //===========================================

    }
}
