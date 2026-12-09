namespace AutoService.Models
{
    // Статусите на един ремонт. В базата се пазят като числа (0, 1, 2).
    public enum RepairStatus
    {
        Received = 0,   // Приет
        InRepair = 1,   // В ремонт
        Done = 2        // Готов
    }

    // Помощен клас за ComboBox със статуси (стойност + текст за показване).
    public class StatusItem
    {
        public RepairStatus Value { get; set; }
        public string Text { get; set; } = "";
    }

    public static class RepairStatusExtensions
    {
        // Превежда статуса на български за показване в интерфейса.
        public static string ToText(this RepairStatus status) => status switch
        {
            RepairStatus.Received => "Приет",
            RepairStatus.InRepair => "В ремонт",
            RepairStatus.Done => "Готов",
            _ => status.ToString()
        };

        public static List<StatusItem> Items() =>
            Enum.GetValues<RepairStatus>()
                .Select(s => new StatusItem { Value = s, Text = s.ToText() })
                .ToList();
    }

    // Таблица Clients
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? Email { get; set; }

        public List<Car> Cars { get; set; } = new();
    }

    // Таблица Cars (външен ключ към Clients)
    public class Car
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public string PlateNumber { get; set; } = "";
        public string Make { get; set; } = "";
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public int Mileage { get; set; }

        public List<Repair> Repairs { get; set; } = new();
    }

    // Таблица Repairs (външен ключ към Cars)
    public class Repair
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public RepairStatus Status { get; set; }
    }
}
