//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using Microsoft.EntityFrameworkCore;

//namespace ITI_Assignment03    
//{
//    // ----------------- Models -----------------
//    public class Student
//    {
//        [Key] public int ID { get; set; }
//        public string FName { get; set; } = string.Empty;
//        public string LName { get; set; } = string.Empty;
//        public int Age { get; set; }

//        public int DepartmentId { get; set; }
//        public Department Department { get; set; } = null!;

//        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
//    }

//    public class Department
//    {
//        [Key] public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;

//        public ICollection<Student> Students { get; set; } = new List<Student>();
//        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
//    }

//    public class Course
//    {
//        [Key] public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;

//        public int TopicId { get; set; }
//        public Topic Topic { get; set; } = null!;

//        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
//        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
//    }

//    public class Topic
//    {
//        [Key] public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;
//        public ICollection<Course> Courses { get; set; } = new List<Course>();
//    }

//    public class Instructor
//    {
//        [Key] public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;
//        public decimal Salary { get; set; }
//        public decimal Bouns { get; set; }
//        public decimal HourRate { get; set; }
//        public string Adress { get; set; } = string.Empty;

//        public int DepartmentId { get; set; }
//        public Department Department { get; set; } = null!;

//        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
//    }

//    public class Stud_Course
//    {
//        public int StudentId { get; set; }
//        public Student Student { get; set; } = null!;

//        public int CourseId { get; set; }
//        public Course Course { get; set; } = null!;

//        public string Grade { get; set; } = string.Empty;
//    }

//    public class Course_Inst
//    {
//        public int InstructorId { get; set; }
//        public Instructor Instructor { get; set; } = null!;

//        public int CourseId { get; set; }
//        public Course Course { get; set; } = null!;

//        public string Evaluate { get; set; } = string.Empty;
//    }

//    // ----------------- DbContext -----------------
//    public class ITIDbContext : DbContext
//    {
//        public DbSet<Student> Students { get; set; } = null!;
//        public DbSet<Course> Courses { get; set; } = null!;
//        public DbSet<Topic> Topics { get; set; } = null!;
//        public DbSet<Department> Departments { get; set; } = null!;
//        public DbSet<Instructor> Instructors { get; set; } = null!;
//        public DbSet<Stud_Course> Stud_Courses { get; set; } = null!;
//        public DbSet<Course_Inst> Course_Insts { get; set; } = null!;

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ITI_Assignment03DB;Trusted_Connection=True;");
//            optionsBuilder.UseLazyLoadingProxies(); // Lazy Loading
//        }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<Stud_Course>().HasKey(sc => new { sc.StudentId, sc.CourseId });
//            modelBuilder.Entity<Course_Inst>().HasKey(ci => new { ci.InstructorId, ci.CourseId });

//            // Manual Seed
//            modelBuilder.Entity<Department>().HasData(
//                new Department { ID = 1, Name = "IT" },
//                new Department { ID = 2, Name = "CS" }
//            );

//            modelBuilder.Entity<Student>().HasData(
//                new Student { ID = 1, FName = "Ahmed", LName = "Ali", Age = 22, DepartmentId = 1 },
//                new Student { ID = 2, FName = "Sara", LName = "Mohamed", Age = 21, DepartmentId = 2 }
//            );

//            modelBuilder.Entity<Topic>().HasData(
//                new Topic { ID = 1, Name = "Programming" },
//                new Topic { ID = 2, Name = "Databases" }
//            );

//            modelBuilder.Entity<Course>().HasData(
//                new Course { ID = 1, Name = "C# Basics", TopicId = 1 },
//                new Course { ID = 2, Name = "SQL Server", TopicId = 2 }
//            );

//            // Dynamic Seed
//            var instructors = new List<Instructor>();
//            for (int i = 1; i <= 3; i++)
//            {
//                instructors.Add(new Instructor
//                {
//                    ID = i,
//                    Name = $"Instructor{i}",
//                    Salary = 5000 + i * 1000,
//                    HourRate = 50 + i * 10,
//                    Bouns = 500,
//                    Adress = "City" + i,
//                    DepartmentId = i % 2 + 1
//                });
//            }
//            modelBuilder.Entity<Instructor>().HasData(instructors);
//        }
//    }

//    // ----------------- Program -----------------
//    class Program
//    {
//        static void Main()
//        {
//            using var context = new ITIDbContext();
//            context.Database.EnsureDeleted();
//            context.Database.EnsureCreated();

//            Console.WriteLine("----- Eager Loading -----");
//            var studentsEager = context.Students.Include(s => s.Department);
//            foreach (var s in studentsEager)
//                Console.WriteLine($"{s.FName} {s.LName} - Dept: {s.Department.Name}");

//            Console.WriteLine("\n----- Lazy Loading -----");
//            var studentsLazy = context.Students; // Lazy Loading
//            foreach (var s in studentsLazy)
//                Console.WriteLine($"{s.FName} {s.LName} - Dept: {s.Department.Name}");

//            Console.WriteLine("\nPress any key to exit...");
//            Console.ReadKey();
//        }
//    }
//}
