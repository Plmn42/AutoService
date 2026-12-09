using AutoService.Helpers;
using AutoService.Models;
using AutoService.Services;

namespace AutoService.Forms
{
    public partial class ClientsForm : UserControl
    {
        private readonly ClientService _service = new();

        public ClientsForm()
        {
            InitializeComponent();
        }

        private ClientRow? SelectedRow =>
            grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as ClientRow : null;

        private void ClientsForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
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
                UiHelper.ShowInfo("Клиентът е добавен.");
                LoadData();
                ClearForm();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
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

        private void btnDelete_Click(object? sender, EventArgs e)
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

        private void LoadData()
        {
            UiHelper.TryRun(() =>
            {
                grid.DataSource = _service.Search(txtSearch.Text);
                UiHelper.HideColumn(grid, "Id");
            });
        }

        private void FillFromSelection()
        {
            var row = SelectedRow;
            if (row == null) return;

            txtName.Text = row.FullName;
            txtPhone.Text = row.Phone;
            txtEmail.Text = row.Email;
        }

        private void ClearForm()
        {
            grid.ClearSelection();
            txtName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtName.Focus();
        }

        private Client ReadForm() => new Client
        {
            FullName = txtName.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
        };
    }
}
