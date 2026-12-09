using System.Text.RegularExpressions;
using AutoService.Data;
using AutoService.Helpers;
using AutoService.Models;

namespace AutoService.Services
{
    public class ClientService
    {
        // Търсене по име или телефон. Празен текст = всички клиенти.
        public List<ClientRow> Search(string? text)
        {
            using var db = new AppDbContext();
            IQueryable<Client> query = db.Clients;

            if (!string.IsNullOrWhiteSpace(text))
            {
                var t = text.Trim();
                query = query.Where(c => c.FullName.Contains(t) || c.Phone.Contains(t));
            }

            return query
                .OrderBy(c => c.FullName)
                .Select(c => new ClientRow
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Email = c.Email ?? "",
                    CarCount = c.Cars.Count
                })
                .ToList();
        }

        public void Add(Client client)
        {
            Validate(client);
            using var db = new AppDbContext();
            db.Clients.Add(client);
            db.SaveChangesSafe();
        }

        public void Update(Client client)
        {
            Validate(client);
            using var db = new AppDbContext();
            var existing = db.Clients.Find(client.Id) ?? throw new AppException("Клиентът не е намерен.");
            existing.FullName = client.FullName;
            existing.Phone = client.Phone;
            existing.Email = client.Email;
            db.SaveChangesSafe();
        }

        public void Delete(int id)
        {
            using var db = new AppDbContext();
            var existing = db.Clients.Find(id) ?? throw new AppException("Клиентът не е намерен.");

            if (db.Cars.Any(c => c.ClientId == id))
            {
                throw new AppException("Клиентът има автомобили в системата и не може да бъде изтрит. " +
                                       "Първо изтрийте или преместете автомобилите му.");
            }

            db.Clients.Remove(existing);
            db.SaveChangesSafe();
        }

        private static void Validate(Client c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                throw new AppException("Моля, въведете име на клиента.");
            if (c.FullName.Length > 100)
                throw new AppException("Името е твърде дълго (максимум 100 символа).");

            if (string.IsNullOrWhiteSpace(c.Phone))
                throw new AppException("Моля, въведете телефон.");
            if (!Regex.IsMatch(c.Phone, @"^\+?[0-9\s\-()]{6,20}$"))
                throw new AppException("Телефонът е невалиден. Използвайте цифри, интервали, тире или скоби (напр. 0888 123 456).");

            if (!string.IsNullOrWhiteSpace(c.Email))
            {
                if (c.Email.Length > 100 || !Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new AppException("E-mail адресът е невалиден (напр. ime@example.com).");
            }
        }
    }
}
