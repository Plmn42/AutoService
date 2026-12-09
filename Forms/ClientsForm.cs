using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    // Клиенти: преглед, търсене, добавяне, редакция, изтриване.
    public class ClientsForm : UserControl
    {
        private readonly ClientService _service = new();

        private readonly TextBox _txtSearch = new();
        private readonly DataGridView _grid = UiHelper.CreateGrid();
        private readonly TextBox _txtName = new();
        private readonly TextBox _txtPhone = new();
        private readonly TextBox _txtEmail = new();

        public ClientsForm()
        {
            // Горна лента: търсене
            var top = UiHelper.CreateBar();
            top.Controls.Add(UiHelper.BarLabel("Търсене (име или телефон):"));
            UiHelper.BarItem(top, _txtSearch, 220);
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

            // Долу: полета за въвеждане и бутони
            var fields = UiHelper.CreateFieldGrid();
            UiHelper.AddField(fields, "Име:", _txtName, 0, 0);
            UiHelper.AddField(fields, "Телефон:", _txtPhone, 2, 0);
            UiHelper.AddField(fields, "E-mail:", _txtEmail, 0, 1);

            var buttons = UiHelper.CreateBar(DockStyle.Bottom);
            UiHelper.BarButton(buttons, "Нов (изчисти)", (s, e) => ClearForm());
            UiHelper.BarButton(buttons, "Добави", (s, e) => OnAdd());
            UiHelper.BarButton(buttons, "Запази промени", (s, e) => OnSave());
            UiHelper.BarButton(buttons, "Изтрий", (s, e) => OnDelete());

            // Редът на добавяне има значение: последното добавено се закача първо.
            Controls.Add(_grid);
            Controls.Add(fields);
            Controls.Add(buttons);
            Controls.Add(top);
            _grid.BringToFront();

            _grid.SelectionChanged += (s, e) => FillFromSelection();
            Load += (s, e) => LoadData();
        }

        private ClientRow? SelectedRow =>
            _grid.SelectedRows.Count > 0 ? _grid.SelectedRows[0].DataBoundItem as ClientRow : null;

        private void LoadData()
        {
            UiHelper.TryRun(() =>
            {
                _grid.DataSource = _service.Search(_txtSearch.Text);
                UiHelper.HideColumn(_grid, "Id");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            _txtName.Text = row.FullName;
            _txtPhone.Text = row.Phone;
            _txtEmail.Text = row.Email;
        }

        private void ClearForm()
        {
            _grid.ClearSelection();
            _txtName.Text = "";
            _txtPhone.Text = "";
            _txtEmail.Text = "";
            _txtName.Focus();
        }

        private Client ReadForm() => new Client
        {
            FullName = _txtName.Text.Trim(),
            Phone = _txtPhone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(_txtEmail.Text) ? null : _txtEmail.Text.Trim()
        };

        private void OnAdd()
        {
            if (UiHelper.TryRun(() => _service.Add(ReadForm())))
            {
                UiHelper.ShowInfo("Клиентът е добавен.");
                LoadData();
                ClearForm();
            }
        }

        private void OnSave()
        {
            var selected = SelectedRow;
            if (selected == null)
            {
                UiHelper.ShowError("Първо изберете клиент от списъка.");
                return;
            }

            var id = selected.Id;
            if (UiHelper.TryRun(() =>
            {
                var client = ReadForm();
                client.Id = id;
                _service.Update(client);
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
                UiHelper.ShowError("Първо изберете клиент от списъка.");
                return;
            }

            if (!UiHelper.Confirm($"Сигурни ли сте, че искате да изтриете клиента {selected.FullName}?"))
                return;

            var id = selected.Id;
            if (UiHelper.TryRun(() => _service.Delete(id)))
            {
                UiHelper.ShowInfo("Клиентът е изтрит.");
                LoadData();
                ClearForm();
            }
        }
    }
}
