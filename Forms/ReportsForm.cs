using AutoService.Helpers;
using AutoService.Services;

namespace AutoService.Forms
{
    public partial class ReportsForm : UserControl
    {
        private readonly ReportService _service = new();

        public ReportsForm()
        {
            InitializeComponent();

            dtpFrom.Value = DateTime.Today.AddYears(-1);
            dtpTo.Value = DateTime.Today;
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            ShowRevenue();
            ShowUnfinished();
        }

        private void btnCalculate_Click(object? sender, EventArgs e) => ShowRevenue();

        private void btnRefresh_Click(object? sender, EventArgs e) => ShowUnfinished();

        private void ShowRevenue()
        {
            UiHelper.TryRun(() =>
            {
                var report = _service.Revenue(dtpFrom.Value, dtpTo.Value, chkUnfinished.Checked);
                gridRevenue.DataSource = report.Rows;
                UiHelper.FormatColumn(gridRevenue, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(gridRevenue, "Price", "N2");
                lblTotal.Text = $"Оборот: {report.Total:N2} €   ({report.Count} ремонта)";
            });
        }

        private void ShowUnfinished()
        {
            UiHelper.TryRun(() =>
            {
                var rows = _service.Unfinished();
                gridUnfinished.DataSource = rows;
                UiHelper.FormatColumn(gridUnfinished, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(gridUnfinished, "Price", "N2");
                lblUnfinished.Text = $"Неготови ремонти: {rows.Count}";
            });
        }
    }
}
