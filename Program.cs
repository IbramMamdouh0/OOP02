using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            EmpArr[0] = new Employee(1, "Ali", SecurityLevel.DBA, 15000, new HiringDate(5, 3, 2020), 'M');
            EmpArr[1] = new Employee(2, "Mona", SecurityLevel.Guest, 8000, new HiringDate(10, 6, 2018), 'F');
            EmpArr[2] = new Employee(3, "Sara", SecurityLevel.SecurityOfficer, 20000, new HiringDate(15, 2, 2022), 'F');

            Console.WriteLine("=== Employees Before Sorting ===");
            foreach (var emp in EmpArr)
                Console.WriteLine(emp);

            Array.Sort(EmpArr);

            Console.WriteLine("\n=== Employees After Sorting by Hire Date ===");
            foreach (var emp in EmpArr)
                Console.WriteLine(emp);

            // Boxing/Unboxing Counter Example
            int boxingCount = 0, unboxingCount = 0;

            object obj = EmpArr[0].Salary;
            boxingCount++;

            decimal salary = (decimal)obj;
            unboxingCount++;

            Console.WriteLine($"\nBoxing operations: {boxingCount}, Unboxing operations: {unboxingCount}");
        }
    }
}
