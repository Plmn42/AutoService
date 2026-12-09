using AutoService.Data;
using AutoService.Forms;

namespace AutoService
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Създава базата и таблиците, ако ги няма, и добавя тестовите данни.
                using var db = new AppDbContext();
                db.Database.EnsureCreated();
                SeedData.Seed(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Неуспешна връзка с базата данни (SQL Server LocalDB).\n" +
                    "Проверете, че LocalDB е инсталиран (Visual Studio Installer -> Data storage and processing).\n\n" +
                    ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
