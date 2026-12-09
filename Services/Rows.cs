using System.ComponentModel;
using AutoService.Models;

namespace AutoService.Services
{
    // "Row" класовете са това, което виждаме в таблиците (DataGridView).
    // [DisplayName] е заглавието на колоната, [Browsable(false)] скрива свойството.

    public class ClientRow
    {
        public int Id { get; set; }
        [DisplayName("Име")] public string FullName { get; set; } = "";
        [DisplayName("Телефон")] public string Phone { get; set; } = "";
        [DisplayName("E-mail")] public string Email { get; set; } = "";
        [DisplayName("Брой автомобили")] public int CarCount { get; set; }
    }

    public class CarRow
    {
        public int Id { get; set; }
        [Browsable(false)] public int ClientId { get; set; }
        [DisplayName("Рег. номер")] public string PlateNumber { get; set; } = "";
        [DisplayName("Марка")] public string Make { get; set; } = "";
        [DisplayName("Модел")] public string Model { get; set; } = "";
        [DisplayName("Година")] public int Year { get; set; }
        [DisplayName("Пробег (км)")] public int Mileage { get; set; }
        [DisplayName("Клиент")] public string ClientName { get; set; } = "";
    }

    public class RepairRow
    {
        public int Id { get; set; }
        [DisplayName("Дата")] public DateTime Date { get; set; }
        [DisplayName("Описание")] public string Description { get; set; } = "";
        [DisplayName("Цена (€)")] public decimal Price { get; set; }
        [DisplayName("Статус")] public string Status { get; set; } = "";
        [Browsable(false)] public RepairStatus StatusValue { get; set; }
    }

    // Ред за справките (ремонт + кола + клиент)
    public class ReportRow
    {
        [DisplayName("Дата")] public DateTime Date { get; set; }
        [DisplayName("Рег. номер")] public string PlateNumber { get; set; } = "";
        [DisplayName("Клиент")] public string ClientName { get; set; } = "";
        [DisplayName("Описание")] public string Description { get; set; } = "";
        [DisplayName("Цена (€)")] public decimal Price { get; set; }
        [DisplayName("Статус")] public string Status { get; set; } = "";
    }

    public class RevenueReport
    {
        public decimal Total { get; set; }
        public int Count { get; set; }
        public List<ReportRow> Rows { get; set; } = new();
    }
}
