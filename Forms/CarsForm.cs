using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    // Автомобили: преглед, търсене по рег. номер, добавяне, редакция, изтриване.
    public class CarsForm : UserControl
    {
        // Главният прозорец слуша за това събитие и отваря екрана с ремонти.
        public event Action<int>? RepairsRequested;

        private readonly CarService _service = new();
        private readonly ClientService _clientService = new();

        private readonly TextBox _txtSearch = new();
        private readonly DataGridView _grid = UiHelper.CreateGrid();
        private readonly ComboBox _cmbClient = new();
        private readonly TextBox _txtPlate = new();
        private readonly TextBox _txtMake = new();
        private readonly TextBox _txtModel = new();
        private readonly TextBox _txtYear = new();
        private readonly TextBox _txtMileage = new();

        public CarsForm()
        {
            var top = UiHelper.CreateBar();
            top.Controls.Add(UiHelper.BarLabel("Търсене по рег. номер:"));
            UiHelper.BarItem(top, _txtSearch, 200);
            UiHelper.BarButton(top, "Търси", (s, e) => LoadData());
            UiHelper.BarButton(top, "Покажи всички", (s, e) =>
            {
                _txtSearch.Text = "";
                LoadData();
            });
            _txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadData();
                }
            };

            var fields = UiHelper.CreateFieldGrid();
            UiHelper.AddField(fields, "Клиент:", _cmbClient, 0, 0);
            UiHelper.AddField(fields, "Рег. номер:", _txtPlate, 2, 0);
            UiHelper.AddField(fields, "Марка:", _txtMake, 0, 1);
            UiHelper.AddField(fields, "Модел:", _txtModel, 2, 1);
            UiHelper.AddField(fields, "Година:", _txtYear, 0, 2);
            UiHelper.AddField(fields, "Пробег (км):", _txtMileage, 2, 2);

            var buttons = UiHelper.CreateBar(DockStyle.Bottom);
            UiHelper.BarButton(buttons, "Нов (изчисти)", (s, e) => ClearForm());
            UiHelper.BarButton(buttons, "Добави", (s, e) => OnAdd());
            UiHelper.BarButton(buttons, "Запази промени", (s, e) => OnSave());
            UiHelper.BarButton(buttons, "Изтрий", (s, e) => OnDelete());
            UiHelper.BarButton(buttons, "Ремонти на автомобила", (s, e) => OpenRepairs());

            Controls.Add(_grid);
            Controls.Add(fields);
            Controls.Add(buttons);
            Controls.Add(top);
            _grid.BringToFront();

            _grid.SelectionChanged += (s, e) => FillFromSelection();
            Load += (s, e) =>
            {
                LoadClients();
                LoadData();
            };
        }

        private CarRow? SelectedRow =>
            _grid.SelectedRows.Count > 0 ? _grid.SelectedRows[0].DataBoundItem as CarRow : null;

        private void LoadClients()
        {
            UiHelper.TryRun(() =>
            {
                var items = _clientService.Search(null)
                    .Select(c => new ComboItem { Id = c.Id, Text = c.FullName + " (" + c.Phone + ")" })
                    .ToList();
                UiHelper.BindCombo(_cmbClient, items);
            });
        }

        private void LoadData()
        {
            UiHelper.TryRun(() =>
            {
                _grid.DataSource = _service.Search(_txtSearch.Text);
                UiHelper.HideColumn(_grid, "Id");
                UiHelper.HideColumn(_grid, "ClientId");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            _cmbClient.SelectedValue = row.ClientId;
            _txtPlate.Text = row.PlateNumber;
            _txtMake.Text = row.Make;
            _txtModel.Text = row.Model;
            _txtYear.Text = row.Year.ToString();
            _txtMileage.Text = row.Mileage.ToString();
        }

        private void ClearForm()
        {
            _grid.ClearSelection();
            _txtPlate.Text = "";
            _txtMake.Text = "";
            _txtModel.Text = "";
            _txtYear.Text = "";
            _txtMileage.Text = "";
            _txtPlate.Focus();
        }

        // Чете полетата и ги превръща в Car. При грешно число хвърля AppException.
        private Car ReadForm()
        {
            if (_cmbClient.SelectedValue is not int clientId)
                throw new AppException("Моля, изберете клиент (собственик на автомобила).");

            return new Car
            {
                ClientId = clientId,
                PlateNumber = _txtPlate.Text,
                Make = _txtMake.Text,
                Model = _txtModel.Text,
                Year = UiHelper.ParseInt(_txtYear.Text, "година"),
                Mileage = UiHelper.ParseInt(_txtMileage.Text, "пробег")
            };
        }

        private void OnAdd()
        {
            if (UiHelper.TryRun(() => _service.Add(ReadForm())))
            {
                UiHelper.ShowInfo("Автомобилът е добавен.");
                LoadData();
                ClearForm();
            }
        }

        private void OnSave()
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

        private void OnDelete()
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

        // Иска от главния прозорец да покаже ремонтите на избрания автомобил.
        private void OpenRepairs()
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете автомобил от списъка.");
                return;
            }

            RepairsRequested?.Invoke(selected.Id);
        }
    }
}
