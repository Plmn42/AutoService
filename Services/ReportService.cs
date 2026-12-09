using AutoService.Data;
using AutoService.Helpers;
using AutoService.Models;

namespace AutoService.Services
{
    public class ReportService
    {
        // Оборот за период. По подразбиране се броят само ремонтите със статус "Готов",
        // защото само те са реално приключени. includeUnfinished = true добавя и останалите.
        public RevenueReport Revenue(DateTime from, DateTime to, bool includeUnfinished)
        {
            if (from.Date > to.Date)
                throw new AppException("Началната дата не може да е след крайната дата.");

            var start = from.Date;
            var end = to.Date.AddDays(1);   // включваме целия последен ден

            using var db = new AppDbContext();
            IQueryable<Repair> query = db.Repairs.Where(r => r.Date >= start && r.Date < end);
            if (!includeUnfinished)
            {
                query = query.Where(r => r.Status == RepairStatus.Done);
            }

            var data = query
                .OrderBy(r => r.Date)
                .Select(r => new
                {
                    Date = r.Date,
                    Plate = r.Car!.PlateNumber,
                    ClientName = r.Car!.Client!.FullName,
                    Description = r.Description,
                    Price = r.Price,
                    Status = r.Status
                })
                .ToList();

            return new RevenueReport
            {
                Total = data.Sum(x => x.Price),
                Count = data.Count,
                Rows = data.Select(x => new ReportRow
                {
                    Date = x.Date,
                    PlateNumber = x.Plate,
                    ClientName = x.ClientName,
                    Description = x.Description,
                    Price = x.Price,
                    Status = x.Status.ToText()
                }).ToList()
            };
        }

        // Всички ремонти, които още не са "Готов".
        public List<ReportRow> Unfinished()
        {
            using var db = new AppDbContext();
            var data = db.Repairs
                .Where(r => r.Status != RepairStatus.Done)
                .OrderBy(r => r.Date)
                .Select(r => new
                {
                    Date = r.Date,
                    Plate = r.Car!.PlateNumber,
                    ClientName = r.Car!.Client!.FullName,
                    Description = r.Description,
                    Price = r.Price,
                    Status = r.Status
                })
                .ToList();

            return data.Select(x => new ReportRow
            {
                Date = x.Date,
                PlateNumber = x.Plate,
                ClientName = x.ClientName,
                Description = x.Description,
                Price = x.Price,
                Status = x.Status.ToText()
            }).ToList();
        }
    }
}
