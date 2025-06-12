namespace SolidTask
{
    public class Order
    {
        public int Id { get; set; }
        public required string CustomerEmail { get; set; }
        public bool IsValid { get; set; }
    }

    interface ISaveToDatabase
    {
        public void Save(Order order);
    }

    class SqlDatabase : ISaveToDatabase
    {
        public void Save(Order order)
        {
            Console.WriteLine($"Saving order #{order.Id} to SQL database...");
        }
    }

    interface ILogger
    {
        public void Send(string sender, string message);
    }

    class SmtpEmailSender : ILogger
    {
        public void Send(string email, string message)
        {
            Console.WriteLine($"Sending email to {email}: {message}");
        }
    }

    class OrderService
    {
        private readonly ISaveToDatabase _database;
        private readonly ILogger _logger;

        public OrderService(ISaveToDatabase database, ILogger logger)
        {
            _database = database;
            _logger = logger;
        }

        public bool ProcessOrder(Order order)
        {
            if (!order.IsValid)
                return false;

            _database.Save(order);
            _logger.Send(order.CustomerEmail, "Order confirmed!");

            return true;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Random random = new Random();
            ISaveToDatabase database = new SqlDatabase();
            ILogger logger = new SmtpEmailSender();

            OrderService orderService = new OrderService(database,logger);

            for (int i = 0; i < 8; i++)
            {
                Order order = new Order()
                {
                    Id = random.Next(),
                    CustomerEmail = $"user{random.Next()}@example.ru",
                    IsValid = true
                };

                orderService.ProcessOrder(order);
            }
        }
    }
}