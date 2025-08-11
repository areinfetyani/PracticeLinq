namespace LinqExamples
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("LINQ Examples");

            Console.WriteLine("====================================");
            Console.WriteLine("Example 1: Products starting with 'M'");
            Question1.Solution();

            Console.WriteLine("====================================");
            Console.WriteLine("Example 2: Orders grouped by Customer Name and Total Amount Spent");
            Question2.Solution();

            Console.WriteLine("====================================");
            Console.WriteLine("Example 3: Employees grouped by Salary");
            Question3.Solution();

            Console.WriteLine("====================================");
            Console.WriteLine("Example 4: Students and their grades");
            Question4.Solution();
        }
    }
}
