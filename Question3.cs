namespace LinqExamples
{
    public class Question3
    {
        public static void Solution()
        {
            // Example 3: Employees grouped by Salary
            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Nidal", Salary = 3000 },
                new Employee { Id = 2, Name = "Sara", Salary = 4000 },
                new Employee { Id = 3, Name = "Areen", Salary = 3500 },
                new Employee { Id = 3, Name = "Abdullah", Salary = 3000 },
                new Employee { Id = 3, Name = "Ehab", Salary = 1000 }, // :p
                new Employee { Id = 3, Name = "Afaf", Salary = 3500 },
                new Employee { Id = 3, Name = "Worood", Salary = 3500 }
            };

            var queryEmployees = employees.GroupBy(e => e.Salary)
                .Where(g => g.Count() > 2)
                .Select(g => new
                {
                    Salary = g.Key,
                    Employees = string.Join(", ", g.OrderBy(e => e.Name).Select(e => e.Name))
                });

            Console.WriteLine("[");

            foreach (var group in queryEmployees)
            {
                Console.WriteLine($"  {{ Salary = {group.Salary}, EmployeeNames = \"{group.Employees}\" }}");
            }
            Console.WriteLine("]");


        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
    }

}
