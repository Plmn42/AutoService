using System.Globalization;
using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    // Ремонти: история за избран автомобил, добавяне, редакция и смяна на статус.
    public class RepairsForm : UserControl
    {
        private readonly RepairService _service = new();
        private readonly CarService _carService = new();
        private readonly int? _initialCarId;

        private readonly ComboBox _cmbCar = new();
        private readonly DataGridView _grid = UiHelper.CreateGrid();
        private readonly DateTimePicker _dtpDate = new() { Format = DateTimePickerFormat.Short };
        private readonly TextBox _txtPrice = new();
        private readonly TextBox _txtDescription = new();
        private readonly ComboBox _cmbStatus = new();

        public RepairsForm(int? carId = null)
        {
            _initialCarId = carId;

            var top = UiHelper.CreateBar();
            top.Controls.Add(UiHelper.BarLabel("Автомобил:"));
            UiHelper.BarItem(top, _cmbCar, 600);

            _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbStatus.DisplayMember = "Text";
            _cmbStatus.ValueMember = "Value";
            _cmbStatus.DataSource = RepairStatusExtensions.Items();

            var fields = UiHelper.CreateFieldGrid();
            UiHelper.AddField(fields, "Дата:", _dtpDate, 0, 0);
            UiHelper.AddField(fields, "Цена (€):", _txtPrice, 2, 0);
            UiHelper.AddField(fields, "Описание:", _txtDescription, 0, 1, 3);
            UiHelper.AddField(fields, "Статус:", _cmbStatus, 0, 2);

            var buttons = UiHelper.CreateBar(DockStyle.Bottom);
            UiHelper.BarButton(buttons, "Нов (изчисти)", (s, e) => ClearForm());
            UiHelper.BarButton(buttons, "Добави ремонт", (s, e) => OnAdd());
            UiHelper.BarButton(buttons, "Запази промени", (s, e) => OnSave());

            Controls.Add(_grid);
            Controls.Add(fields);
            Controls.Add(buttons);
            Controls.Add(top);
            _grid.BringToFront();

            _cmbCar.SelectedIndexChanged += (s, e) => LoadHistory();
            _grid.SelectionChanged += (s, e) => FillFromSelection();
            Load += (s, e) =>
            {
                LoadCars();
                LoadHistory();
            };
        }

        private RepairRow? SelectedRow =>
            _grid.SelectedRows.Count > 0 ? _grid.SelectedRows[0].DataBoundItem as RepairRow : null;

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
                UiHelper.BindCombo(_cmbCar, items);

                if (_initialCarId.HasValue)
                {
                    _cmbCar.SelectedValue = _initialCarId.Value;
                }
            });
        }

        private void LoadHistory()
        {
            if (_cmbCar.SelectedValue is not int carId)
            {
                _grid.DataSource = null;
                return;
            }

            UiHelper.TryRun(() =>
            {
                _grid.DataSource = _service.ForCar(carId);
                UiHelper.HideColumn(_grid, "Id");
                UiHelper.HideColumn(_grid, "StatusValue");
                UiHelper.FormatColumn(_grid, "Date", "dd.MM.yyyy");
                UiHelper.FormatColumn(_grid, "Price", "N2");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            _dtpDate.Value = row.Date;
            _txtDescription.Text = row.Description;
            _txtPrice.Text = row.Price.ToString("0.00", CultureInfo.InvariantCulture);
            _cmbStatus.SelectedValue = row.StatusValue;
        }

        private void ClearForm()
        {
            _grid.ClearSelection();
            _dtpDate.Value = DateTime.Today;
            _txtDescription.Text = "";
            _txtPrice.Text = "";
            _cmbStatus.SelectedIndex = 0;
            _txtDescription.Focus();
        }

        private Repair ReadForm()
        {
            if (_cmbCar.SelectedValue is not int carId)
                throw new AppException("Моля, изберете автомобил.");
            if (_cmbStatus.SelectedValue is not RepairStatus status)
                throw new AppException("Моля, изберете статус.");

            return new Repair
            {
                CarId = carId,
                Date = _dtpDate.Value.Date,
                Description = _txtDescription.Text,
                Price = UiHelper.ParseDecimal(_txtPrice.Text, "цената"),
                Status = status
            };
        }

        private void OnAdd()
        {
            if (UiHelper.TryRun(() => _service.Add(ReadForm())))
            {
                UiHelper.ShowInfo("Ремонтът е добавен.");
                LoadHistory();
                ClearForm();
            }
        }

        private void OnSave()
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
    }
}
