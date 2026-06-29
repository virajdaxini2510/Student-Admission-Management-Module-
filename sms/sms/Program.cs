using System;
using System.Collections.Generic;

namespace StudentAdmissionManagement
{
    /// <summary>
    /// Student Class
    /// </summary>
    class Student
    {
        
        private int admissionNo;
        private string name;
        private string course;
        private double feePaid;

        // A 'private static' field is shared by ALL Student objects.
        // We use it to count admissions and generate admission numbers.
        private static int admissionCounter = 1000;

        // ----------- ACCESS MODIFIERS: public properties -----------
        // 'public' members are accessible everywhere. Properties give
        // controlled (validated) access to the private fields.
        public int AdmissionNo            // read-only outside the class
        {
            get 
            { 
                return admissionNo; 
            }
        }

        public string Name
        {
            get 
            { 
                return name; 
            }
            set 
            { 
                //name = value;
                name = string.IsNullOrWhiteSpace(value) ? "Unknown" : value.Trim(); 
            }
        }

        public string Course
        {
            get 
            { 
                return course; 
            }
            set 
            { 
                course = string.IsNullOrWhiteSpace(value) ? "Not Assigned" : value.Trim(); 
            }
        }

        public double FeePaid
        {
            get 
            { 
                return feePaid; 
            }
            set 
            {
                // fees can not be negative
                feePaid = value < 0 ? 0 : value; 
            }   
        }

        // public static read-only count of all admissions made
        public static int TotalAdmissions
        {
            get 
            { 
                return admissionCounter - 1000; 
            }
            // As it is read only it should nothave setter 
        }

        // ===================== CONSTRUCTORS =====================

        // 1) DEFAULT (parameterless) constructor.
        //    Runs when we write: new Student();
        public Student()
        {
            admissionNo = ++admissionCounter;   // auto-generated unique no, default is 1000 so we are incrementing it by one
            name = "Unknown";
            course = "Not Assigned";
            feePaid = 0;
        }

        // 2) PARAMETERIZED constructor.
        //    Sets the object's state at the moment it is created.
        public Student(string name, string course, double feePaid)
        {
            admissionNo = ++admissionCounter;
            // 'this' refers to the current object; using the properties
            // means the validation rules are applied automatically.
            this.Name = name;
            this.Course = course;
            this.FeePaid = feePaid;
        }

        // 3) COPY constructor.
        //    Builds a NEW object by copying another object's data
        //    (but still gets its own new admission number).
        public Student(Student other)
        {
            admissionNo = ++admissionCounter;
            this.name = other.name;
            this.course = other.course;
            this.feePaid = other.feePaid;
        }

        // ===================== METHOD (behaviour) =====================
        // A public method exposes behaviour of the object.
        public void Display()
        {
            Console.WriteLine("  Adm.No: {0,-5}  Name: {1,-18}  Course: {2,-12}  Fee Paid: {3,8}",
                              admissionNo, name, course, feePaid);
        }
    }

    // ===================== MAIN PROGRAM =====================
    class Program
    {
        // In-memory storage of admitted students (no database needed here).
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("     STUDENT ADMISSION MANAGEMENT MODULE");
            Console.WriteLine("     (Class | Object | Constructor | Access Modifiers)");
            Console.WriteLine("==================================================");

            SeedSampleData();   // demonstrates all three constructors

            int choice;
            do
            {
                Console.WriteLine("\n---------------- MENU ----------------");
                Console.WriteLine(" 1. Admit New Student (parameterized constructor)");
                Console.WriteLine(" 2. Display All Students");
                Console.WriteLine(" 3. Search Student by Admission No");
                Console.WriteLine(" 4. Clone a Student (copy constructor)");
                Console.WriteLine(" 5. Show Total Admissions (static member)");
                Console.WriteLine(" 0. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine(">> Invalid input! Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1: AdmitStudent(); break;
                    case 2: DisplayAll(); break;
                    case 3: SearchStudent(); break;
                    case 4: CloneStudent(); break;
                    case 5: Console.WriteLine(">> Total admissions so far: " + Student.TotalAdmissions); break;
                    case 0: Console.WriteLine(">> Exiting... Thank you!"); break;
                    default: Console.WriteLine(">> Invalid choice! Try again."); break;
                }
            } while (choice != 0);
        }

        // Create a few objects using each constructor type.
        static void SeedSampleData()
        {
            // DEFAULT constructor, then set values through properties
            Student s1 = new Student();
            s1.Name = "Aarav Patel";
            s1.Course = "CE";
            s1.FeePaid = 25000;

            // PARAMETERIZED constructor
            Student s2 = new Student("Priya Shah", "CSE", 30000);

            // COPY constructor (copy of s2, then change the name)
            Student s3 = new Student(s2);
            s3.Name = "Riya Shah";

            students.Add(s1);
            students.Add(s2);
            students.Add(s3);

            Console.WriteLine("\n(3 sample students were seeded using the default, "
                              + "parameterized and copy constructors.)");
        }

        // Uses the PARAMETERIZED constructor
        static void AdmitStudent()
        {
            Console.Write("Enter student name   : ");
            string name = Console.ReadLine();

            Console.Write("Enter course (CE/CSE): ");
            string course = Console.ReadLine();

            double fee;
            Console.Write("Enter fee paid       : ");
            while (!double.TryParse(Console.ReadLine(), out fee) || fee < 0)
            {
                Console.Write("Invalid amount. Enter a non-negative number: ");
            }

            Student s = new Student(name, course, fee);  // object creation
            students.Add(s);
            Console.WriteLine(">> Student admitted successfully. Admission No = " + s.AdmissionNo);
        }

        static void DisplayAll()
        {
            if (students.Count == 0)
            {
                Console.WriteLine(">> No students admitted yet.");
                return;
            }
            Console.WriteLine("\n------------------- ADMITTED STUDENTS -------------------");
            foreach (Student s in students)
            {
                s.Display();
            }
            Console.WriteLine("---------------------------------------------------------");
        }

        static void SearchStudent()
        {
            Console.Write("Enter admission no to search: ");
            int no;
            if (!int.TryParse(Console.ReadLine(), out no))
            {
                Console.WriteLine(">> Invalid number.");
                return;
            }

            Student found = students.Find(x => x.AdmissionNo == no);
            if (found != null)
            {
                Console.Write(">> Record found:\n");
                found.Display();
            }
            else
            {
                Console.WriteLine(">> No student found with admission no " + no);
            }
        }

        // Uses the COPY constructor
        static void CloneStudent()
        {
            Console.Write("Enter admission no to clone: ");
            int no;
            if (!int.TryParse(Console.ReadLine(), out no))
            {
                Console.WriteLine(">> Invalid number.");
                return;
            }

            Student original = students.Find(x => x.AdmissionNo == no);
            if (original == null)
            {
                Console.WriteLine(">> No student found with admission no " + no);
                return;
            }

            Student copy = new Student(original);  // copy constructor
            students.Add(copy);
            Console.WriteLine(">> Student cloned. New Admission No = " + copy.AdmissionNo);
        }
    }
}