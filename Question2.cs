namespace LinqExamples
{
    public class Question2
    {
        public static void Solution()
        {
            // Example 2: Orders list
            var orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerName = "Ali", Amount = 100.0 },
                new Order { OrderId = 2, CustomerName = "Ahamd", Amount = 150.0 },
                new Order { OrderId = 3, CustomerName = "Ali", Amount = 200.0 },
                new Order { OrderId = 4, CustomerName = "Haya", Amount = 150.0 }
            };

            var queryOrders = orders.GroupBy(o => o.CustomerName)
                              .Select(g => new
                              {
                                  CustomerName = g.Key,
                                  TotalAmount = g.Sum(x => x.Amount)
                              });

            foreach (var order in queryOrders)
            {
                Console.WriteLine($"Name: {order.CustomerName}, Total: {order.TotalAmount}");
            }
        }
    }
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public double Amount { get; set; }
    }

}
