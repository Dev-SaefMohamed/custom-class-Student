using System;
using System.Collections;
using System.Collections.Generic;

namespace OOP_Interfaces_Demo
{
    public class Student : IComparable<Student>
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Implement IComparable -> Compare by Id
        public int CompareTo(Student other)
        {
            if (other == null) return 1; // current object is greater than null
            return this.Id.CompareTo(other.Id); // compare IDs
        }

        // Override Equals() to compare by Id and Name
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Student)) return false;
            Student other = (Student)obj;
            return this.Id == other.Id && this.Name == other.Name;
        }

        // Override GetHashCode() -> combine Id and Name
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name);
        }

        public override string ToString()
        {
            return $"Student(Id={Id}, Name={Name})";
        }
    }

    // -------------------------------
    // A custom collection of Students
    // Implements IEnumerable -> So we can use foreach
    // -------------------------------
    public class StudentCollection : IEnumerable<Student>
    {
        private List<Student> students = new List<Student>();

        public void Add(Student s) => students.Add(s);

        // Implementation of IEnumerable using yield keyword
        public IEnumerator<Student> GetEnumerator()
        {
            // yield return returns elements one by one
            foreach (var s in students)
            {
                yield return s;
            }
        }

        // Explicit non-generic implementation
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // -------------------------------
    // Program class with Main
    // -------------------------------
    class Program
    {
        static void Main(string[] args)
        {
            // Create students
            var s1 = new Student { Id = 2, Name = "Ali" };
            var s2 = new Student { Id = 1, Name = "Sara" };
            var s3 = new Student { Id = 3, Name = "Mona" };

            // Create student collection
            var collection = new StudentCollection();
            collection.Add(s1);
            collection.Add(s2);
            collection.Add(s3);

            Console.WriteLine("Iterating over students using IEnumerable + yield:");
            foreach (var student in collection)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("\nSorting students using IComparable:");
            var list = new List<Student> { s1, s2, s3 };
            list.Sort(); // Uses IComparable implementation
            foreach (var student in list)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("\nTesting Equals() and GetHashCode():");
            var s4 = new Student { Id = 2, Name = "Ali" };
            Console.WriteLine($"s1.Equals(s4)? {s1.Equals(s4)}"); // True
            Console.WriteLine($"s1.GetHashCode(): {s1.GetHashCode()}");
            Console.WriteLine($"s4.GetHashCode(): {s4.GetHashCode()}");
        }
    }
}
