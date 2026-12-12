using System;
using System.Collections.Generic;
using System.Linq;
 
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
} 
public class Program
{
    public static void Main()
    { 
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        Console.WriteLine("==================================");
        Console.WriteLine(" E-COMMERCE SALES ANALYTICS ENGINE");
        Console.WriteLine("==================================");
 
        Console.WriteLine("\n1. ALL ORDERS");

        orders.ForEach(o =>
            Console.WriteLine($"{o.OrderId} - {o.CustomerName} - {o.Category} - {o.TotalAmount:C} - Delivered: {o.IsDelivered}")
        );
         
        var deliveredOrders = orders
            .Where(o => o.IsDelivered);

        Console.WriteLine("\n2. DELIVERED ORDERS");

        Console.WriteLine(string.Join("\n",
            deliveredOrders.Select(o => $"{o.CustomerName} - Order {o.OrderId}")
        ));
         
        var electronicsOrders = orders
            .Where(o => o.Category == "Electronics");

        Console.WriteLine("\n3. ELECTRONICS ORDERS");

        Console.WriteLine(string.Join("\n",
            electronicsOrders.Select(o => $"{o.CustomerName} - {o.TotalAmount:C}")
        ));
         
        var highValueOrders = orders
            .Where(o => o.TotalAmount > 500);

        Console.WriteLine("\n4. HIGH-VALUE ORDERS (ABOVE 500)");

        Console.WriteLine(string.Join("\n",
            highValueOrders.Select(o => $"{o.CustomerName} - {o.TotalAmount:C}")
        ));
         
        var sortedOrders = orders
            .OrderByDescending(o => o.TotalAmount);

        Console.WriteLine("\n5. ORDERS SORTED BY AMOUNT");

        Console.WriteLine(string.Join("\n",
            sortedOrders.Select(o => $"{o.CustomerName} - {o.TotalAmount:C}")
        ));
         
        var customerNames = orders
            .Select(o => o.CustomerName);

        Console.WriteLine("\n6. CUSTOMER NAMES");

        Console.WriteLine(string.Join(", ", customerNames));
         
        decimal totalSales = orders
            .Sum(o => o.TotalAmount);

        Console.WriteLine("\n7. TOTAL SALES");

        Console.WriteLine($"Total Sales: {totalSales:C}");
         
        decimal averageOrder = orders
            .Average(o => o.TotalAmount);

        Console.WriteLine("\n8. AVERAGE ORDER VALUE");

        Console.WriteLine($"Average Order Value: {averageOrder:C}");
         
        int deliveredCount = orders
            .Count(o => o.IsDelivered);

        Console.WriteLine("\n9. TOTAL DELIVERED ORDERS");

        Console.WriteLine($"Delivered Orders: {deliveredCount}");
         
        var categorySales = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalSales = g.Sum(o => o.TotalAmount),
                OrderCount = g.Count()
            });

        Console.WriteLine("\n10. CATEGORY-WISE SALES");

        Console.WriteLine(string.Join("\n",
            categorySales.Select(c =>
                $"{c.Category} - Sales: {c.TotalSales:C} - Orders: {c.OrderCount}")
        ));

        Console.WriteLine("\n==================================");
        Console.WriteLine(" ANALYTICS COMPLETED SUCCESSFULLY");
        Console.WriteLine("==================================");
    }
}
