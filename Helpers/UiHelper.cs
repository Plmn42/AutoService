using System.Globalization;

namespace AutoService.Helpers
{
    // Елемент за ComboBox: Id (скрита стойност) + Text (това, което се вижда).
    public class ComboItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public override string ToString() => Text;
    }

    // Общи помощни методи за всички екрани (съобщения, парсване, създаване на контроли).
    public static class UiHelper
    {
        // ---------- Мащабиране ----------
        // Windows може да увеличава екрана (125%, 150%...). Всички фиксирани размери
        // минават през Px(), за да растат заедно с шрифта и да няма отрязан текст.
        private static readonly float Scale = GetScale();

        private static float GetScale()
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            return g.DpiX / 96f;
        }

        public static int Px(int value) => (int)Math.Round(value * Scale);

        // ---------- Съобщения ----------
        public static void ShowError(string message) =>
            MessageBox.Show(message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static void ShowInfo(string message) =>
            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool Confirm(string message) =>
            MessageBox.Show(message, "Потвърждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // Изпълнява действие и показва ясно съобщение при грешка. Връща true при успех.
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

        // ---------- Парсване на числа ----------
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

        // ---------- Таблица ----------
        public static DataGridView CreateGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window
        };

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

        // ---------- Ленти (етикети, полета и бутони един до друг) ----------
        // Лентата сама се оразмерява по съдържанието и пренася на нов ред, ако не се събира.
        public static FlowLayoutPanel CreateBar(DockStyle dock = DockStyle.Top) => new FlowLayoutPanel
        {
            Dock = dock,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(Px(8), Px(6), Px(8), Px(6))
        };

        public static Label BarLabel(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(Px(3), Px(9), Px(6), Px(3))
        };

        public static T BarItem<T>(FlowLayoutPanel bar, T control, int width = 0) where T : Control
        {
            if (width > 0)
            {
                control.Width = Px(width);
            }
            control.Margin = new Padding(Px(3), Px(6), Px(12), Px(3));
            bar.Controls.Add(control);
            return control;
        }

        public static Button BarButton(FlowLayoutPanel bar, string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(Px(10), Px(3), Px(10), Px(3)),
                Margin = new Padding(Px(3)),
                MinimumSize = new Size(0, Px(32))
            };
            button.Click += onClick;
            bar.Controls.Add(button);
            return button;
        }

        // ---------- Таблица с полета: етикет | поле | етикет | поле ----------
        public static TableLayoutPanel CreateFieldGrid()
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                Padding = new Padding(Px(8), Px(6), Px(8), 0)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            return table;
        }

        // Добавя етикет в колона col и полето до него в col + 1.
        // colSpan > 1 разтяга полето върху повече колони (за дълги полета като "Описание").
        public static void AddField(TableLayoutPanel table, string label, Control input, int col, int row, int colSpan = 1)
        {
            var caption = new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(Px(3), Px(6), Px(8), Px(6))
            };
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            input.Margin = new Padding(Px(3), Px(4), Px(16), Px(4));

            table.Controls.Add(caption, col, row);
            table.Controls.Add(input, col + 1, row);
            if (colSpan > 1)
            {
                table.SetColumnSpan(input, colSpan);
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
