using System.Globalization;
using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    public partial class RepairsForm : UserControl
    {
        private readonly RepairService _service = new();
        private readonly CarService _carService = new();
        private readonly int? _initialCarId;

        public RepairsForm()
        {
            InitializeComponent();

            cmbStatus.DisplayMember = "Text";
            cmbStatus.ValueMember = "Value";
            cmbStatus.DataSource = RepairStatusExtensions.Items();
        }

        public RepairsForm(int carId) : this()
        {
            _initialCarId = carId;
        }

        private RepairRow? SelectedRow =>
            grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as RepairRow : null;

        private void RepairsForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadCars();
            LoadHistory();
        }

        private void cmbCar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadHistory();
        }

        private void grid_SelectionChanged(object? sender, EventArgs e) => FillFromSelection();

        private void btnNew_Click(object? sender, EventArgs e) => ClearForm();

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (UiHelper.TryRun(() => _service.Add(ReadForm())))
            {
                UiHelper.ShowInfo("Ремонтът е добавен.");
                LoadHistory();
                ClearForm();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете ремонт от списъка.");
                return;
            }

            var id = selected.Id;
            if (UiHelper.TryRun(() =>
            {
                var repair = ReadForm();
                repair.Id = id;
                _service.Update(repair);
            }))
            {
                UiHelper.ShowInfo("Промените са запазени.");
                LoadHistory();
            }
        }

        private void LoadCars()
        {
            UiHelper.TryRun(() =>
            {
                var items = _carService.Search(null)
                    .Select(c => new ComboItem
                    {
                        Id = c.Id,
                        Text = $"{c.PlateNumber} - {c.Make} {c.Model} ({c.ClientName})"
                    })
                    .ToList();
                UiHelper.BindCombo(cmbCar, items);

                if (_initialCarId.HasValue)
                {
                    cmbCar.SelectedValue = _initialCarId.Value;
                }
            });
        }

        private void LoadHistory()
        {
            if (cmbCar.SelectedValue is not int carId)
            {
                grid.DataSource = null;
                return;
            }

            UiHelper.TryRun(() =>
            {
                grid.DataSource = _service.ForCar(carId);
                UiHelper.HideColumn(grid, "Id");
                UiHelper.HideColumn(grid, "StatusValue");
                UiHelper.FormatColumn(grid, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(grid, "Price", "N2");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            dtpDate.Value = row.Date;
            txtDescription.Text = row.Description;
            txtPrice.Text = row.Price.ToString("0.00", CultureInfo.InvariantCulture);
            cmbStatus.SelectedValue = row.StatusValue;
        }

        private void ClearForm()
        {
            grid.ClearSelection();
            dtpDate.Value = DateTime.Today;
            txtDescription.Text = "";
            txtPrice.Text = "";
            cmbStatus.SelectedIndex = 0;
            txtDescription.Focus();
        }

        private Repair ReadForm()
        {
            if (cmbCar.SelectedValue is not int carId)
                throw new AppException("Моля, изберете автомобил.");
            if (cmbStatus.SelectedValue is not RepairStatus status)
                throw new AppException("Моля, изберете статус.");

            return new Repair
            {
                CarId = carId,
                Date = dtpDate.Value.Date,
                Description = txtDescription.Text,
                Price = UiHelper.ParseDecimal(txtPrice.Text, "цената"),
                Status = status
            };
        }
    }
}
