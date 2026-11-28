using System;

namespace Experiment_1
{
    public class Student
    {
        // Access Modifier: private fields for encapsulation
        private int grNo;
        private string name;
        private string department;
        private int semester;
        private double fees;


        public Student(int grNo, string name, string department, int semester, double fees)
        {
            this.grNo = grNo;
            this.name = name;
            this.department = department;
            this.semester = semester;
            this.fees = fees;
        }

        // Add a parameterless constructor to Student to allow default construction
        public Student()
        {
            grNo = 0;
            name = string.Empty;
            department = string.Empty;
            semester = 0;
            fees = 0.0;
        }

        // Method to get student data from console input
        public void GetStudentData()
        {
            Console.WriteLine("=============================================");
            Console.WriteLine("      STUDENT ADMISSION REGISTRATION         ");
            Console.WriteLine("=============================================");

            Console.Write("Enter Student GR No    : ");
            grNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name     : ");
            name = Console.ReadLine();

            Console.Write("Enter Department       : ");
            department = Console.ReadLine();

            Console.Write("Enter Semester         : ");
            semester = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Total Fees (Rs.) : ");
            fees = Convert.ToDouble(Console.ReadLine());
        }

        // Method: Calculate Scholarship Discount (10% if fees > 50000)
        public double CalculateScholarship()
        {
            if (fees > 50000)
            {
                return fees * 0.10; // 10% discount
            }
            return 0.0;
        }

        // Method: Calculate Final Payable Fees after discount
        public double CalculateFinalFees()
        {
            double discount = CalculateScholarship();
            return fees - discount;
        }

        // Method: Display Student Admission details and Scholarship calculation
        public void DisplayStudentData()
        {
            double scholarshipAmount = CalculateScholarship();
            double finalFees = CalculateFinalFees();

            Console.WriteLine("\n=============================================");
            Console.WriteLine("        STUDENT ADMISSION DETAILS            ");
            Console.WriteLine("=============================================");
            Console.WriteLine($"GR No              : {grNo}");
            Console.WriteLine($"Name               : {name}");
            Console.WriteLine($"Department         : {department}");
            Console.WriteLine($"Semester           : {semester}");
            Console.WriteLine($"Original Fees      : Rs. {fees:F2}");

            Console.WriteLine("---------------------------------------------");
            if (scholarshipAmount > 0)
            {
                Console.WriteLine($"Scholarship Status : APPROVED (10% Discount applied)");
                Console.WriteLine($"Discount Amount    : Rs. {scholarshipAmount:F2}");
            }
            else
            {
                Console.WriteLine($"Scholarship Status : NOT APPLICABLE (Fees <= Rs. 50,000)");
                Console.WriteLine($"Discount Amount    : Rs. 0.00");
            }
            Console.WriteLine($"Final Payable Fees : Rs. {finalFees:F2}");
            Console.WriteLine("=============================================");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Student Admission Management System";

            // Creating Object using Default Constructor and user input
            Student student1 = new Student();
            student1.GetStudentData();
            student1.DisplayStudentData();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

