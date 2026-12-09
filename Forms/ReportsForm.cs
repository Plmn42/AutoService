using AutoService.Helpers;
using AutoService.Services;

namespace AutoService.Forms
{
    // Справки: оборот за период и списък с неготовите ремонти.
    public class ReportsForm : UserControl
    {
        private readonly ReportService _service = new();

        private readonly DateTimePicker _dtpFrom = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker _dtpTo = new() { Format = DateTimePickerFormat.Short };
        private readonly CheckBox _chkUnfinished = new() { Text = "Включи и неготовите ремонти", AutoSize = true };
        private readonly Label _lblTotal = new()
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Padding = new Padding(UiHelper.Px(8), UiHelper.Px(4), UiHelper.Px(8), UiHelper.Px(6))
        };
        private readonly DataGridView _gridRevenue = UiHelper.CreateGrid();

        private readonly Label _lblUnfinished = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Margin = new Padding(UiHelper.Px(12), UiHelper.Px(8), UiHelper.Px(3), UiHelper.Px(3))
        };
        private readonly DataGridView _gridUnfinished = UiHelper.CreateGrid();

        public ReportsForm()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var tabRevenue = new TabPage("Оборот за период");
            var tabUnfinished = new TabPage("Неготови ремонти");
            tabs.TabPages.Add(tabRevenue);
            tabs.TabPages.Add(tabUnfinished);
            Controls.Add(tabs);

            // ----- Таб 1: оборот -----
            var topRevenue = UiHelper.CreateBar();
            topRevenue.Controls.Add(UiHelper.BarLabel("От:"));
            UiHelper.BarItem(topRevenue, _dtpFrom, 130);
            topRevenue.Controls.Add(UiHelper.BarLabel("До:"));
            UiHelper.BarItem(topRevenue, _dtpTo, 130);
            _chkUnfinished.Margin = new Padding(UiHelper.Px(3), UiHelper.Px(9), UiHelper.Px(12), UiHelper.Px(3));
            topRevenue.Controls.Add(_chkUnfinished);
            UiHelper.BarButton(topRevenue, "Изчисли оборот", (s, e) => ShowRevenue());

            // Редът на добавяне: таблица (запълва), сума, лента (най-горе)
            tabRevenue.Controls.Add(_gridRevenue);
            tabRevenue.Controls.Add(_lblTotal);
            tabRevenue.Controls.Add(topRevenue);
            _gridRevenue.BringToFront();

            // ----- Таб 2: неготови ремонти -----
            var topUnfinished = UiHelper.CreateBar();
            UiHelper.BarButton(topUnfinished, "Обнови", (s, e) => ShowUnfinished());
            topUnfinished.Controls.Add(_lblUnfinished);

            tabUnfinished.Controls.Add(_gridUnfinished);
            tabUnfinished.Controls.Add(topUnfinished);
            _gridUnfinished.BringToFront();

            // По подразбиране: последната една година (така тестовите данни се виждат веднага).
            _dtpFrom.Value = DateTime.Today.AddYears(-1);
            _dtpTo.Value = DateTime.Today;

            Load += (s, e) =>
            {
                ShowRevenue();
                ShowUnfinished();
            };
        }

        private void ShowRevenue()
        {
            UiHelper.TryRun(() =>
            {
                var report = _service.Revenue(_dtpFrom.Value, _dtpTo.Value, _chkUnfinished.Checked);
                _gridRevenue.DataSource = report.Rows;
                UiHelper.FormatColumn(_gridRevenue, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(_gridRevenue, "Price", "N2");
                _lblTotal.Text = $"Оборот: {report.Total:N2} €   ({report.Count} ремонта)";
            });
        }

        private void ShowUnfinished()
        {
            UiHelper.TryRun(() =>
            {
                var rows = _service.Unfinished();
                _gridUnfinished.DataSource = rows;
                UiHelper.FormatColumn(_gridUnfinished, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(_gridUnfinished, "Price", "N2");
                _lblUnfinished.Text = $"Неготови ремонти: {rows.Count}";
            });
        }
    }
}
