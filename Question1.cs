using System.ComponentModel.DataAnnotations;

namespace LinqExamples
{
    public class Question1
    {
        public static void Solution()
        {
            // Example 1: Products starting with "M"
            var products = new List<string> { "Laptop", "Mouse", "Keyboard", "Monitor", "Speaker" };

            IEnumerable<string> queryStartWithM = products.Where(p => p.StartsWith("M"));

            foreach (var product in queryStartWithM)
            {
                Console.WriteLine(product);
            }

            Console.WriteLine();
        }
    }
  
}
