using Task3;

namespace Task3
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }





        public Student(int StudentId, string Name, int Age)
        {
            this.StudentId = StudentId;

            this.Name = Name;
            this.Age = Age;


            Courses = new List<Course>();
        }






        public bool Enroll(Course course)
        {
            if (course == null)
            {
                return false;
            }


            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                {
                    return false;
                }
            }



            Courses.Add(course);


            return true;
        }




        public string PrintDetails()
        {
            string details = $"Student ID: {StudentId}, Name: {Name}, Age: {Age}";



            if (Courses.Count == 0)
            {
                details += "no any courses";
            }
            else

            {


                details += "&Courses=>";

                for (int i = 0; i < Courses.Count; i++)
                {
                    details += Courses[i].Title;
                }
            }

            return details;
        }
    }



    public class Instructor
    {

        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }



        public Instructor(int instructorId, string name, string specialization)
        {


            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;


        }



        public string PrintDetails()
        {
            return ($"Instructor ID:{InstructorId},Name:{Name},Specialization:{Specialization}");
        }

    }


    /// /////////////////////////////////////////////////////////////////////////////////////////////////////




    public class Course

    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }



        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;

            Title = title;

            Instructor = instructor;
        }



        public string PrintDetails()
        {
            string instructorName;


            if (Instructor != null)
            {
                instructorName = Instructor.Name;
            }
            else
            {
                instructorName = "No anyinstructors";
            }

            return ($"Courseid:{CourseId},Title:{Title},Instructor:{instructorName}");
        }
    }





    //////////////////////////////////////////////////////////////////////////////////////////////////////////////


    public class StudentManager
    {

        public List<Student> Students { get; set; }

        public List<Course> Courses { get; set; }

        public List<Instructor> Instructors { get; set; }



        public StudentManager()
        {
            Students = new List<Student>();

            Courses = new List<Course>();

            Instructors = new List<Instructor>();
        }




        public bool AddStudent(Student student)
        {
            if (student == null)
            {
                return false;
            }

            Students.Add(student);

            return true;
        }


        // -------------------------------



        public bool AddCourse(Course course)
        {
            if (course == null)
            {
                return false;
            }

            Courses.Add(course);
            return true;
        }

        //-----------------------------------


        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null)
            {
                return false;
            }

            Instructors.Add(instructor);

            return true;
        }

        //-----------------------------------


        public Student FindStudent(int studentId)
        {

            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)

                    return Students[i];

            }

            return null;
        }


        //-----------------------------------



        public Course FindCourse(int courseId)
        {

            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                    return Courses[i];

            }

            return null;
        }

        //-----------------------------------

        public Instructor FindInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                {
                    return Instructors[i];
                }
            }

            return null;
        }


        //-----------------------------------

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student == null || course == null)
            {
                return false;
            }

            return student.Enroll(course);
        }

        //-----------------------------------








    }









    internal class Program

    {

        static StudentManager manager = new StudentManager();
        static void Main(string[] args)
        {


            bool exit = false;

            do
            {


                Console.WriteLine("1.Add Student");
                Console.WriteLine("2.Add Instructor");
                Console.WriteLine("3.Add Course");
                Console.WriteLine("4.Enroll Student in Course");
                Console.WriteLine("5.Show All Students");
                Console.WriteLine("6.Show All Courses");
                Console.WriteLine("7.Show All Instructors");
                Console.WriteLine("8.Find Student by ID");
                Console.WriteLine("9.Find Course by ID");
                Console.WriteLine("10.Exit");


                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;

                    case "2":
                        AddInstructor();
                        break;

                    case "3":
                        AddCourse();
                        break;

                    case "4":
                        EnrollStudentInCourse();
                        break;

                    case "5":
                        ShowAllStudents();
                        break;

                    case "6":
                        ShowAllCourses();
                        break;

                    case "7":
                        ShowAllInstructors();
                        break;

                    case "8":
                        FindStudent();
                        break;

                    case "9":
                        FindCourse();
                        break;

                    case "10":
                        exit = true;
                        Console.WriteLine("byebye");
                        break;





                    default:
                        Console.WriteLine("Invalid");
                        break;
                }



            } while (!exit);


        }



        //-----------------------------------
        static void AddStudent()
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());



            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();



            Console.Write("Enter Student Age: ");
            int age = Convert.ToInt32(Console.ReadLine());



            Student student = new Student(id, name, age);



            if (manager.AddStudent(student))
            {
                Console.WriteLine("Student be added ");
            }
        }

        //-----------------------------------


        static void AddInstructor()
        {
            Console.Write("Enter Instructor ID:");
            int id = Convert.ToInt32(Console.ReadLine());



            Console.Write("Enter Instructor Name:");
            string name = Console.ReadLine();



            Console.Write("Enter Specialization: ");
            string specialization = Console.ReadLine();



            Instructor instructor = new Instructor(id, name, specialization);

            if (manager.AddInstructor(instructor))
            {
                Console.WriteLine("Instructor be added");
            }



        }


        //-----------------------------------

        static void AddCourse()
        {
            Console.Write("Enter Course ID: ");
            int id = Convert.ToInt32(Console.ReadLine());



            Console.Write("Enter Course Title: ");
            string title = Console.ReadLine();




            Console.Write("Enter Instructor ID: ");
            int instructorId = Convert.ToInt32(Console.ReadLine());



            Instructor instructor = manager.FindInstructor(instructorId);


            Course course = new Course(id, title, instructor);

            if (manager.AddCourse(course))
            {
                Console.WriteLine("Course be added ");
            }
        }


        //-----------------------------------

        static void EnrollStudentInCourse()
        {

            Console.Write("Enter Student ID: ");
            int studentId = Convert.ToInt32(Console.ReadLine());



            Console.Write("Enter Course ID: ");
            int courseId = Convert.ToInt32(Console.ReadLine());



            if (manager.EnrollStudentInCourse(studentId, courseId))
            {
                Console.WriteLine("Student be enrolled");
            }

        }

        //-----------------------------------// /////
        static void ShowAllStudents()
        {

            for (int i = 0; i < manager.Students.Count; i++)
            {
                Console.WriteLine(manager.Students[i].PrintDetails());
            }


        }

        //-----------------------------------
        static void ShowAllCourses()
        {

            for (int i = 0; i < manager.Courses.Count; i++)
            {
                Console.WriteLine(manager.Courses[i].PrintDetails());
            }

        }

        //  -----------------------------------

        static void ShowAllInstructors()
        {

            for (int i = 0; i < manager.Instructors.Count; i++)
            {
                Console.WriteLine(manager.Instructors[i].PrintDetails());
            }

        }

        //  -----------------------------------
        static void FindStudent()
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());


            Student student = manager.FindStudent(id);



            Console.WriteLine(student.PrintDetails());

        }

        static void FindCourse()
        {
            Console.Write("Enter Course ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Course course = manager.FindCourse(id);

            Console.WriteLine(course.PrintDetails());

        }







    }

    /*تاسك استغفر الله العظيم يعني حاجه جميله*/




}


