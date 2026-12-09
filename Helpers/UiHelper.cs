using System.Globalization;

namespace AutoService.Helpers
{
    public class ComboItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public override string ToString() => Text;
    }

    public static class UiHelper
    {
        public static void ShowError(string message) =>
            MessageBox.Show(message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static void ShowInfo(string message) =>
            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool Confirm(string message) =>
            MessageBox.Show(message, "Потвърждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static bool TryRun(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (AppException ex)
            {
                ShowError(ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                ShowError("Възникна неочаквана грешка:\n" + ex.Message);
                return false;
            }
        }

        public static int ParseInt(string text, string field)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new AppException($"Моля, въведете {field}.");
            if (!int.TryParse(text.Trim().Replace(" ", ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                throw new AppException($"Стойността за {field} трябва да е цяло число.");
            return value;
        }

        public static decimal ParseDecimal(string text, string field)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new AppException($"Моля, въведете {field}.");
            var normalized = text.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
                throw new AppException($"Стойността за {field} трябва да е число (напр. 120.50).");
            return value;
        }

        public static void HideColumn(DataGridView grid, string name)
        {
            var column = grid.Columns[name];
            if (column != null)
            {
                column.Visible = false;
            }
        }

        public static void FormatColumn(DataGridView grid, string name, string format)
        {
            var column = grid.Columns[name];
            if (column != null)
            {
                column.DefaultCellStyle.Format = format;
            }
        }

        public static void BindCombo(ComboBox combo, List<ComboItem> items)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.DisplayMember = "Text";
            combo.ValueMember = "Id";
            combo.DataSource = items;
        }
    }
}
