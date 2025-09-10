using ConsoleAppEFCore01G01.Contexts;
using EF_01.Core.Model;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppEF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
               using var context = new ITIContext();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n==== Assignment 03 Menu ====");
                Console.WriteLine("1. Insert Student");
                Console.WriteLine("2. View Students (Eager Loading)");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Lazy Loading Example");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": InsertStudent(context); break;
                    case "2": ViewStudentsEager(context); break;
                    case "3": UpdateStudent(context); break;
                    case "4": DeleteStudent(context); break;
                    case "5": LazyLoadingExample(context); break;
                    case "0": exit = true; break;
                }
            }
        }

        static void InsertStudent(ITIContext context)
        {
            Console.Write("First Name: ");
            var fname = Console.ReadLine();
            Console.Write("Last Name: ");
            var lname = Console.ReadLine();
            Console.Write("Address: ");
            var address = Console.ReadLine();

            var st = new Student { FName = fname, LName = lname, Address = address, Age = 20, Dep_Id = 1};
            context.Students.Add(st);
            context.SaveChanges();
            Console.WriteLine("Student Added.");
        }

        static void ViewStudentsEager(ITIContext context)
        {
            var students = context.Students
                .Include(s => s.StudCourses)
                .ThenInclude(sc => sc.Course)
                .ToList();

            foreach (var s in students)
            {
                Console.WriteLine($"{s.ID}: {s.FName} {s.LName} on {s.Address}");
                foreach (var sc in s.StudCourses)
                {
                    Console.WriteLine($"   Course: {sc.Course.Name}, Grade: {sc.Grade}");
                }
            }
        }

        static void UpdateStudent(ITIContext context)
        {
            Console.Write("Enter Student ID to Update: ");
            int id = int.Parse(Console.ReadLine());

            var st = context.Students.Find(id);
            if (st == null) { Console.WriteLine("Not found."); return; }

            Console.Write("New Address: ");
            st.Address = Console.ReadLine();
            context.SaveChanges();
            Console.WriteLine("Updated.");
        }

        static void DeleteStudent(ITIContext context)
        {
            Console.Write("Enter Student ID to Delete: ");
            int id = int.Parse(Console.ReadLine());

            var st = context.Students.Find(id);
            if (st == null) { Console.WriteLine("Not found."); return; }

            context.Students.Remove(st);
            context.SaveChanges();
            Console.WriteLine("Deleted.");
        }

        static void LazyLoadingExample(ITIContext context)
        {
            var st = context.Students.FirstOrDefault();
            // Add UseLazyLoadingProxies() on the context
            if (st != null)
            {
                Console.WriteLine($"{st.FName} {st.LName} on {st.Address}");
                
                foreach (var sc in st.StudCourses)
                {
                    Console.WriteLine($"   {sc.Course.Name}");
                }
            }
        }
    }
}
