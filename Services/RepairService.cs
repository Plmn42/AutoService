using AutoService.Data;
using AutoService.Helpers;
using AutoService.Models;

namespace AutoService.Services
{
    public class RepairService
    {
        // История на всички ремонти за един автомобил (най-новите първи).
        public List<RepairRow> ForCar(int carId)
        {
            using var db = new AppDbContext();
            var data = db.Repairs
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .ToList();

            return data.Select(r => new RepairRow
            {
                Id = r.Id,
                Date = r.Date,
                Description = r.Description,
                Price = r.Price,
                Status = r.Status.ToText(),
                StatusValue = r.Status
            }).ToList();
        }

        public void Add(Repair repair)
        {
            Validate(repair);
            using var db = new AppDbContext();
            if (!db.Cars.Any(c => c.Id == repair.CarId))
                throw new AppException("Избраният автомобил не съществува.");

            db.Repairs.Add(repair);
            db.SaveChangesSafe();
        }

        // Редакция на ремонта, включително смяна на статуса.
        public void Update(Repair repair)
        {
            Validate(repair);
            using var db = new AppDbContext();
            var existing = db.Repairs.Find(repair.Id) ?? throw new AppException("Ремонтът не е намерен.");

            existing.Date = repair.Date;
            existing.Description = repair.Description;
            existing.Price = repair.Price;
            existing.Status = repair.Status;
            db.SaveChangesSafe();
        }

        private static void Validate(Repair r)
        {
            if (r.CarId <= 0)
                throw new AppException("Моля, изберете автомобил.");

            if (r.Date.Date < new DateTime(2000, 1, 1) || r.Date.Date > DateTime.Today.AddYears(1))
                throw new AppException("Датата е невалидна (трябва да е между 01.01.2000 и една година напред).");

            r.Description = (r.Description ?? "").Trim();
            if (r.Description.Length == 0)
                throw new AppException("Моля, въведете описание на ремонта.");
            if (r.Description.Length > 500)
                throw new AppException("Описанието е твърде дълго (максимум 500 символа).");

            if (r.Price < 0 || r.Price > 1_000_000m)
                throw new AppException("Цената трябва да е между 0 и 1 000 000.");

            if (!Enum.IsDefined(typeof(RepairStatus), r.Status))
                throw new AppException("Моля, изберете статус.");
        }
    }
}
