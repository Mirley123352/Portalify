//Up:
//Students
//Courses
//Instructors

//Gpa-> float
//FullName -> nvarchar(max)

//FullName is NOT nullable.
//it is automatically 

//Down: drops all created tables.

//Database does not exist, the migration does not create a database

//the id been primary key automatically, schema is generated from c# not sql

using Microsoft.EntityFrameworkCore;

namespace StudentPortalConsole
{
    // =================================================================
    // THE MODEL — used by BOTH halves of today.
    // `Id` becomes an auto-incrementing PRIMARY KEY purely by EF's
    // naming convention. We never write PRIMARY KEY anywhere.
    // =================================================================
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int YearOfStudy { get; set; }
        public double Gpa { get; set; }
        //20 % 3 = 2
        public DateTime EnrollmentDate { get; set; }
        //migration up add new column does not recreate table and the rows remain
        //after , the rows remain
        //4 rows
    }

    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = "";
        public int Credits { get; set; }
    }

    public class Instructor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int YearsOfExperience { get; set; }
        public string? AssignedCourseName { get; set; }
    }

    
    public static class StudentQueryExtensions
    {
        // `this` on the first parameter is what makes this an extension
        // method. Deferred, because its body just returns a Where(...).
        public static IEnumerable<Student> MyTopStudents(this IEnumerable<Student> source)
        {
            return source.Where(s => s.Gpa >= 2.5);
        }
    }

    
    public class StudentPortalContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ⚠️ CHECK THIS MATCHES YOUR SERVER BEFORE THE SESSION.
            //   Server=.                     the SQL Server on this machine.
            //                                If Sessions 3-4 used a named
            //                                instance, change it to match
            //                                (e.g. Server=.\SQLEXPRESS).
            //                                A wrong server name here is the
            //                                most likely cause of a failed
            //                                demo, and the error message
            //                                never mentions server names.
            //   Database=...                 which database. It does not
            //                                exist until Update-Database.
            //   Trusted_Connection=True      log in as the current Windows
            //                                user; no username/password.
            //   TrustServerCertificate=True  modern SQL Server encrypts by
            //                                default and a local dev cert
            //                                isn't trusted. Dev only —
            //                                never against production.
            //
            // Hardcoding a connection string here is a genuine
            // anti-pattern, done deliberately today so all four parts are
            // visible in one place while being learned. Session 15 moves
            // it to appsettings.json, where it belongs.
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-U8HO6B5\\SQLEX2022;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // =========================================================
            // Seed data for the LINQ half — identical values to Session
            // 12, so every answer is directly comparable (Rule 15).
            // =========================================================
            List<Student> students = new List<Student>
            {
                new Student { FullName = "Yara Adel",    YearOfStudy = 2, Gpa = 3.5 },
                new Student { FullName = "Omar Hesham",  YearOfStudy = 3, Gpa = 2.8 },
                new Student { FullName = "Nada Samir",   YearOfStudy = 1, Gpa = 3.9 },
                new Student { FullName = "Kareem Fouad", YearOfStudy = 4, Gpa = 3.2 }
            };

            List<Instructor> instructors = new List<Instructor>
            {
                new Instructor { FullName = "Hamdy",       YearsOfExperience = 10,
                                 AssignedCourseName = "Web Development Using .NET" },
                new Instructor { FullName = "Mona Khalil", YearsOfExperience = 6,
                                 AssignedCourseName = "Database Fundamentals" }
            };

            List<Course> courses = new List<Course>
            {
                new Course { CourseName = "Web Development Using .NET", Credits = 4 },
                new Course { CourseName = "Database Fundamentals",      Credits = 3 }
            };

            // =========================================================
            // WARM-UP — Session 12's chain, unchanged, for comparison
            // =========================================================
            Console.WriteLine("===== WARM-UP: Session 12's chain =====");
            var warmUp = students
                .Where(s => s.Gpa > 3.0)
                .OrderByDescending(s => s.Gpa)
                .Select(s => s.FullName)
                .ToList();
            foreach (string n in warmUp) Console.WriteLine($"  {n}");
            // → Nada Samir, Yara Adel, Kareem Fouad

            List<Student> empty = new List<Student>();
            Console.WriteLine(empty.Count());
            Console.WriteLine(empty.Any());
           // Console.WriteLine(empty.Average(s => s.Gpa));
            // 0
            // false
            // exception because average / 0 so invalid

            foreach (var g in students.GroupBy(s => s.YearOfStudy))
            {
                Console.Write($"{g.Key} ");
            }
            // 2 3 1 4

            var q = students.Where(s => s.YearOfStudy >= 3);
            students.Add(new Student { FullName = "Test Person", YearOfStudy = 3, Gpa = 3.0 });
            Console.WriteLine(q.Count());
            // 3 because test person is included

            //threshold = 2.5 + ((20 % 4) * 0.3) = 2.5 + 0
            Console.WriteLine();
            Console.WriteLine("===== BLOCK 1: Aggregates =====");
            Console.WriteLine($"Total students: {students.Count()}");                 // 4
            Console.WriteLine($"Above 2.5: {students.Count(s => s.Gpa > 2.5)}");      // 4
            Console.WriteLine($"Average GPA: {students.Average(s => s.Gpa):F2}");     // 3.35
            Console.WriteLine($"Highest GPA: {students.Max(s => s.Gpa)}");            // 3.9
            Console.WriteLine($"Lowest GPA: {students.Min(s => s.Gpa)}");             // 2.8
            Console.WriteLine($"Anyone failing below 2.0: {students.Any(s => s.Gpa < 2.0)}");   // False
            Console.WriteLine($"All passing above 2.0: {students.All(s => s.Gpa >= 2.0)}");     // True

           
            List<Student> noStudents = new List<Student>();
            Console.WriteLine($"Empty count: {noStudents.Count()}");   // 0, safe
            Console.WriteLine($"Empty any: {noStudents.Any()}");       // False, safe
            //Console.WriteLine(noStudents.Average(s => s.Gpa));
            //exception 
            if (noStudents.Any())
            {
                Console.WriteLine($"Empty average: {noStudents.Average(s => s.Gpa)}");
            }
            else
            {
                Console.WriteLine("Empty average: skipped — guarded with Any() first");
            }

            
            foreach (var group in students.GroupBy(s => s.YearOfStudy))
            {
                Console.WriteLine($"Year {group.Key}: {group.Count()} student(s)");
                foreach (Student s in group)
                {
                    Console.WriteLine($"   {s.FullName}");
                }
            }
            // not sorted.
            // GroupBy preserves the first encountered key order.

            
            foreach (var group in students.GroupBy(s => s.Gpa >= 2.5 ? "Not Bad" : "Bad"))
            {
                Console.WriteLine($"{group.Key}: {group.Count()} student(s)");
                foreach (Student s in group)
                {
                    Console.WriteLine($"   {s.FullName} ({s.Gpa:F2})");
                }
            }

            foreach (var group in students.GroupBy(s => s.YearOfStudy).OrderBy(g => g.Key))
            {
                Console.WriteLine($"Year {group.Key}: {group.Count()} student(s)");
                foreach (Student s in group)
                {
                    Console.WriteLine($"   {s.FullName}");
                }
            }
            //sorted by key

            //((20 % 5) + 3 = 3
            var teaching = instructors.Join(
                courses,                        // the SECOND collection
                i => i.AssignedCourseName,      // key from the FIRST
                c => c.CourseName,              // key from the SECOND
                (i, c) => $"{i.FullName} teaches {c.CourseName} ({c.Credits} credits)");

            foreach (string line in teaching) Console.WriteLine($"   {line}");

            var teachingQuery = from i in instructors
                                join c in courses on i.AssignedCourseName equals c.CourseName
                                select $"{i.FullName} teaches {c.CourseName} ({c.Credits} credits)";
            foreach (string line in teachingQuery) Console.WriteLine($"   {line}");

            Instructor mirley = new Instructor
            {
                FullName = "Mirley Maged",
                YearsOfExperience = 3,
                AssignedCourseName = "Machine Learning"   // no such course
            };
            instructors.Add(mirley);

            var teachingWithMirley = instructors.Join(
                courses,
                i => i.AssignedCourseName,
                c => c.CourseName,
                (i, c) => $"{i.FullName} teaches {c.CourseName}");
            Console.WriteLine($"-- {instructors.Count} instructors in, " +
                              $"{teachingWithMirley.Count()} rows out --");   // 3 in, 2 out
            instructors.Remove(mirley);
            //3 instructors in 2 rows out because inner join and machine learning does not exist
            //groupJoin and DefaultIfEmpty

            var deferredQuery = students.Where(s => s.Gpa > 3.0);
            students.Add(new Student { FullName = "Layla Mostafa", YearOfStudy = 2, Gpa = 3.7 });
            Console.WriteLine($"Deferred count (includes Layla): {deferredQuery.Count()}");
            //4

            students.RemoveAt(students.Count - 1);

            var highAchievers = students.Where(s => s.Gpa > 3.0);
            Console.WriteLine($"Count (run 1): {highAchievers.Count()}");
            foreach (Student s in highAchievers)
            {
                Console.WriteLine($"   {s.FullName}");
            }
            Console.WriteLine($"Average (run 3): {highAchievers.Average(s => s.Gpa):F2}");
            //3 times

            var highAchieversList = students.Where(s => s.Gpa > 3.0).ToList();
            Console.WriteLine($"Fixed count: {highAchieversList.Count}");
            Console.WriteLine($"Fixed average: {highAchieversList.Average(s => s.Gpa):F2}");
            //once then reuse the list , more effecient and performance

            
            var myTopStudents = students
                .MyTopStudents()                       
                .OrderBy(s => s.FullName)         
                .Select(s => s.FullName)
                .ToList();
            foreach (string n in myTopStudents) Console.WriteLine($"   {n}");
            // deferred because where

            

            try
            {
                using (var context = new StudentPortalContext())
                {
                    // Seed once. Add() only records INTENT; SaveChanges()
                    // issues the actual INSERTs, in one transaction.
                    if (!context.Students.Any())
                    {
                        context.Students.Add(new Student { FullName = "Yara Adel",    YearOfStudy = 2, Gpa = 3.5 });
                        context.Students.Add(new Student { FullName = "Omar Hesham",  YearOfStudy = 3, Gpa = 2.8 });
                        context.Students.Add(new Student { FullName = "Nada Samir",   YearOfStudy = 1, Gpa = 3.9 });
                        context.Students.Add(new Student { FullName = "Kareem Fouad", YearOfStudy = 4, Gpa = 3.2 });
                        context.SaveChanges();
                        Console.WriteLine("Seeded 4 students into the database.");
                    }

                    
                    var dbTopNames = context.Students
                        .Where(s => s.Gpa > 3.0)
                        .OrderByDescending(s => s.Gpa)
                        .Select(s => s.FullName)
                        .ToList();

                    foreach (string n in dbTopNames) Console.WriteLine($"   {n}");
                    // → Nada Samir, Yara Adel, Kareem Fouad — identical output

                    // ⚠️ NEVER do this against a real table:
                    //    context.Students.ToList().Where(s => s.Gpa > 3.0)
                    // Same answer, but ToList() first drags the ENTIRE table
                    // across the network and filters in C# afterwards.

                    // Aggregates run on the SERVER too — this becomes
                    // SELECT AVG(...), not "fetch all rows then average".
                    Console.WriteLine($"   DB average GPA: {context.Students.Average(s => s.Gpa):F2}");
                    Console.WriteLine($"   DB student count: {context.Students.Count()}");

                    //context.Students.Where(s => s.Gpa > 3.0).ToList();
                    //filter in sql before retrieve data , use this
                    //context.Students.ToList().Where(s => s.Gpa > 3.0);
                    //download the table then filter in c# less efficient and slower
                }
            }
            catch (Exception ex)
            {
                // Expected before the migration is applied — Block 4
                // demonstrates this failure deliberately.
                Console.WriteLine();
                Console.WriteLine("EF section could not run:");
                Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}");
                Console.WriteLine("  Most likely causes, in order:");
                Console.WriteLine("   1. Migration not applied — run Add-Migration then Update-Database");
                Console.WriteLine("   2. Wrong Server= in the connection string (check against SSMS)");
                Console.WriteLine("   3. Missing TrustServerCertificate=True");
            }

            Console.WriteLine();
            Console.WriteLine("Done.");

            //Lab 20
            //Thershold: 2.5 + ((20 % 4) × 0.3) = 2.5
            //Experience: (20 % 5) + 3 = 3
            //Property: 20 % 3 = 2 EnrollmentDate

            //the incorrect result may unnoticed , but crash the developer noticed
            //add migration generate migration code only , update database change to the database , to review changes before saving in database
            //transelate into sql and excutes in sql server not memory, avoids unnecessary database queries
        }
    }
}
