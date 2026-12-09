using AutoService.Data;
using AutoService.Helpers;
using AutoService.Models;

namespace AutoService.Services
{
    public class CarService
    {
        // Маха интервали/тирета и прави буквите главни, за да е номерът винаги в един формат.
        public static string NormalizePlate(string? plate) =>
            new string((plate ?? "").Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

        // Търсене по регистрационен номер (част от номера също върши работа).
        public List<CarRow> Search(string? plate)
        {
            using var db = new AppDbContext();
            IQueryable<Car> query = db.Cars;

            var t = NormalizePlate(plate);
            if (t.Length > 0)
            {
                query = query.Where(c => c.PlateNumber.Contains(t));
            }

            return query
                .OrderBy(c => c.PlateNumber)
                .Select(c => new CarRow
                {
                    Id = c.Id,
                    ClientId = c.ClientId,
                    PlateNumber = c.PlateNumber,
                    Make = c.Make,
                    Model = c.Model,
                    Year = c.Year,
                    Mileage = c.Mileage,
                    ClientName = c.Client!.FullName
                })
                .ToList();
        }

        public void Add(Car car)
        {
            Validate(car);
            using var db = new AppDbContext();
            CheckClientExists(db, car.ClientId);
            CheckPlateUnique(db, car);
            db.Cars.Add(car);
            db.SaveChangesSafe();
        }

        public void Update(Car car)
        {
            Validate(car);
            using var db = new AppDbContext();
            var existing = db.Cars.Find(car.Id) ?? throw new AppException("Автомобилът не е намерен.");
            CheckClientExists(db, car.ClientId);
            CheckPlateUnique(db, car);

            existing.ClientId = car.ClientId;
            existing.PlateNumber = car.PlateNumber;
            existing.Make = car.Make;
            existing.Model = car.Model;
            existing.Year = car.Year;
            existing.Mileage = car.Mileage;
            db.SaveChangesSafe();
        }

        public void Delete(int id)
        {
            using var db = new AppDbContext();
            var existing = db.Cars.Find(id) ?? throw new AppException("Автомобилът не е намерен.");

            if (db.Repairs.Any(r => r.CarId == id))
            {
                throw new AppException("Автомобилът има записани ремонти и не може да бъде изтрит, " +
                                       "за да не се загуби историята на ремонтите.");
            }

            db.Cars.Remove(existing);
            db.SaveChangesSafe();
        }

        private static void CheckClientExists(AppDbContext db, int clientId)
        {
            if (!db.Clients.Any(c => c.Id == clientId))
                throw new AppException("Избраният клиент не съществува.");
        }

        private static void CheckPlateUnique(AppDbContext db, Car car)
        {
            if (db.Cars.Any(c => c.PlateNumber == car.PlateNumber && c.Id != car.Id))
                throw new AppException("Автомобил с този регистрационен номер вече съществува.");
        }

        private static void Validate(Car car)
        {
            if (car.ClientId <= 0)
                throw new AppException("Моля, изберете клиент (собственик на автомобила).");

            car.PlateNumber = NormalizePlate(car.PlateNumber);
            if (car.PlateNumber.Length == 0)
                throw new AppException("Моля, въведете регистрационен номер.");
            if (car.PlateNumber.Length < 4 || car.PlateNumber.Length > 10)
                throw new AppException("Регистрационният номер трябва да е между 4 и 10 символа (напр. CB1234AB).");

            car.Make = (car.Make ?? "").Trim();
            car.Model = (car.Model ?? "").Trim();
            if (car.Make.Length == 0)
                throw new AppException("Моля, въведете марка.");
            if (car.Model.Length == 0)
                throw new AppException("Моля, въведете модел.");
            if (car.Make.Length > 50 || car.Model.Length > 50)
                throw new AppException("Марката и моделът могат да са до 50 символа.");

            var maxYear = DateTime.Today.Year + 1;
            if (car.Year < 1900 || car.Year > maxYear)
                throw new AppException($"Годината трябва да е между 1900 и {maxYear}.");

            if (car.Mileage < 0 || car.Mileage > 3_000_000)
                throw new AppException("Пробегът трябва да е между 0 и 3 000 000 км.");
        }
    }
}
