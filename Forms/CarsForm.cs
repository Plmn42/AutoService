using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    public partial class CarsForm : UserControl
    {
        public event Action<int>? RepairsRequested;

        private readonly CarService _service = new();
        private readonly ClientService _clientService = new();

        public CarsForm()
        {
            InitializeComponent();
        }

        private CarRow? SelectedRow =>
            grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as CarRow : null;

        private void CarsForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadClients();
            LoadData();
        }

        private void btnSearch_Click(object? sender, EventArgs e) => LoadData();

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadData();
            }
        }

        private void grid_SelectionChanged(object? sender, EventArgs e) => FillFromSelection();

        private void btnNew_Click(object? sender, EventArgs e) => ClearForm();

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (UiHelper.TryRun(() => _service.Add(ReadForm())))
            {
                UiHelper.ShowInfo("Автомобилът е добавен.");
                LoadData();
                ClearForm();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете автомобил от списъка.");
                return;
            }

            var id = selected.Id;
            if (UiHelper.TryRun(() =>
            {
                var car = ReadForm();
                car.Id = id;
                _service.Update(car);
            }))
            {
                UiHelper.ShowInfo("Промените са запазени.");
                LoadData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете автомобил от списъка.");
                return;
            }

            if (!UiHelper.Confirm($"Сигурни ли сте, че искате да изтриете автомобил {selected.PlateNumber}?"))
                return;

            var id = selected.Id;
            if (UiHelper.TryRun(() => _service.Delete(id)))
            {
                UiHelper.ShowInfo("Автомобилът е изтрит.");
                LoadData();
                ClearForm();
            }
        }

        private void btnRepairs_Click(object? sender, EventArgs e)
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете автомобил от списъка.");
                return;
            }

            RepairsRequested?.Invoke(selected.Id);
        }

        private void LoadClients()
        {
            UiHelper.TryRun(() =>
            {
                var items = _clientService.Search(null)
                    .Select(c => new ComboItem { Id = c.Id, Text = c.FullName + " (" + c.Phone + ")" })
                    .ToList();
                UiHelper.BindCombo(cmbClient, items);
            });
        }

        private void LoadData()
        {
            UiHelper.TryRun(() =>
            {
                grid.DataSource = _service.Search(txtSearch.Text);
                UiHelper.HideColumn(grid, "Id");
                UiHelper.HideColumn(grid, "ClientId");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            cmbClient.SelectedValue = row.ClientId;
            txtPlate.Text = row.PlateNumber;
            txtMake.Text = row.Make;
            txtModel.Text = row.Model;
            txtYear.Text = row.Year.ToString();
            txtMileage.Text = row.Mileage.ToString();
        }

        private void ClearForm()
        {
            grid.ClearSelection();
            txtPlate.Text = "";
            txtMake.Text = "";
            txtModel.Text = "";
            txtYear.Text = "";
            txtMileage.Text = "";
            txtPlate.Focus();
        }

        private Car ReadForm()
        {
            if (cmbClient.SelectedValue is not int clientId)
                throw new AppException("Моля, изберете клиент (собственик на автомобила).");

            return new Car
            {
                ClientId = clientId,
                PlateNumber = txtPlate.Text,
                Make = txtMake.Text,
                Model = txtModel.Text,
                Year = UiHelper.ParseInt(txtYear.Text, "година"),
                Mileage = UiHelper.ParseInt(txtMileage.Text, "пробег")
            };
        }
    }
}
