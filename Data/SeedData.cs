using AutoService.Models;

namespace AutoService.Data
{
    // Тестови данни. Попълват се само ако таблицата Clients е празна.
    public static class SeedData
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Clients.Any())
            {
                return;
            }

            var c1 = new Client { FullName = "Иван Петров", Phone = "0888 123 456", Email = "ivan.petrov@example.com" };
            var c2 = new Client { FullName = "Мария Георгиева", Phone = "0877 234 567", Email = "maria.g@example.com" };
            var c3 = new Client { FullName = "Георги Димитров", Phone = "0899 345 678", Email = null };
            var c4 = new Client { FullName = "Елена Стоянова", Phone = "0888 456 789", Email = "elena.s@example.com" };
            var c5 = new Client { FullName = "Николай Колев", Phone = "0878 567 890", Email = "n.kolev@example.com" };
            var c6 = new Client { FullName = "Петър Иванов", Phone = "0887 678 901", Email = null }; // без коли - може да се изтрие
            db.Clients.AddRange(c1, c2, c3, c4, c5, c6);

            var car1 = new Car { Client = c1, PlateNumber = "CB1234AB", Make = "Opel", Model = "Astra", Year = 2012, Mileage = 185000 };
            var car2 = new Car { Client = c1, PlateNumber = "CB5678KH", Make = "Volkswagen", Model = "Golf", Year = 2015, Mileage = 142000 };
            var car3 = new Car { Client = c2, PlateNumber = "PB4321BA", Make = "Toyota", Model = "Corolla", Year = 2018, Mileage = 96000 };
            var car4 = new Car { Client = c3, PlateNumber = "E7788PK", Make = "Skoda", Model = "Octavia", Year = 2016, Mileage = 168500 };
            var car5 = new Car { Client = c4, PlateNumber = "CA9012MH", Make = "BMW", Model = "320d", Year = 2014, Mileage = 210000 };
            var car6 = new Car { Client = c4, PlateNumber = "B3456TX", Make = "Renault", Model = "Clio", Year = 2010, Mileage = 230000 };
            var car7 = new Car { Client = c5, PlateNumber = "PA1111AA", Make = "Ford", Model = "Focus", Year = 2019, Mileage = 74000 };
            var car8 = new Car { Client = c5, PlateNumber = "CT2222BB", Make = "Dacia", Model = "Duster", Year = 2021, Mileage = 38000 };
            db.Cars.AddRange(car1, car2, car3, car4, car5, car6, car7, car8);

            var today = DateTime.Today;
            db.Repairs.AddRange(
                new Repair { Car = car1, Date = today.AddDays(-200), Description = "Смяна на масло и маслен филтър", Price = 85m, Status = RepairStatus.Done },
                new Repair { Car = car1, Date = today.AddDays(-90), Description = "Смяна на предни спирачни накладки", Price = 140m, Status = RepairStatus.Done },
                new Repair { Car = car1, Date = today.AddDays(-3), Description = "Диагностика на двигателя - свети check engine", Price = 60m, Status = RepairStatus.InRepair },
                new Repair { Car = car2, Date = today.AddDays(-150), Description = "Смяна на ангренажен комплект", Price = 420m, Status = RepairStatus.Done },
                new Repair { Car = car2, Date = today.AddDays(-20), Description = "Смяна на масло и филтри", Price = 95m, Status = RepairStatus.Done },
                new Repair { Car = car2, Date = today.AddDays(-1), Description = "Смяна на съединител", Price = 650m, Status = RepairStatus.Received },
                new Repair { Car = car3, Date = today.AddDays(-60), Description = "Подготовка за годишен технически преглед", Price = 70m, Status = RepairStatus.Done },
                new Repair { Car = car3, Date = today.AddDays(-10), Description = "Смяна на акумулатор", Price = 180m, Status = RepairStatus.Done },
                new Repair { Car = car4, Date = today.AddDays(-45), Description = "Ремонт на ходова част - носачи", Price = 310m, Status = RepairStatus.Done },
                new Repair { Car = car4, Date = today.AddDays(-5), Description = "Смяна на турбина", Price = 1250m, Status = RepairStatus.InRepair },
                new Repair { Car = car5, Date = today.AddDays(-120), Description = "Смяна на спирачни дискове и накладки", Price = 380m, Status = RepairStatus.Done },
                new Repair { Car = car5, Date = today.AddDays(-2), Description = "Теч от маслен картер - ремонт", Price = 150m, Status = RepairStatus.Received },
                new Repair { Car = car6, Date = today.AddDays(-300), Description = "Смяна на съединител", Price = 520m, Status = RepairStatus.Done },
                new Repair { Car = car6, Date = today.AddDays(-7), Description = "Смяна на гуми и баланс", Price = 90m, Status = RepairStatus.Done },
                new Repair { Car = car7, Date = today.AddDays(-30), Description = "Смяна на масло", Price = 80m, Status = RepairStatus.Done },
                new Repair { Car = car8, Date = today.AddDays(-15), Description = "Профилактика и смяна на филтри", Price = 110m, Status = RepairStatus.Done },
                new Repair { Car = car8, Date = today, Description = "Климатик - презареждане", Price = 55m, Status = RepairStatus.Received }
            );

            db.SaveChanges();
        }
    }
}
