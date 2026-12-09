using AutoService.Helpers;

namespace AutoService.Forms
{
    // Единственият прозорец на приложението.
    // Главното меню и екраните (Клиенти, Автомобили, Ремонти, Справки) се сменят в него.
    // Бутонът "Назад" връща към главното меню.
    public class MainForm : Form
    {
        // Горна лента: бутон "Назад" и заглавие. Оразмерява се по съдържанието.
        private readonly Panel _header = new() { Dock = DockStyle.Top, Height = UiHelper.Px(64) };
        private readonly Panel _content = new() { Dock = DockStyle.Fill };
        private readonly Button _btnBack = new()
        {
            Text = "← Назад",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(UiHelper.Px(10), UiHelper.Px(4), UiHelper.Px(10), UiHelper.Px(4)),
            MinimumSize = new Size(UiHelper.Px(110), UiHelper.Px(40)),
            Left = UiHelper.Px(12),
            Top = UiHelper.Px(12),
            Visible = false
        };
        private readonly Label _lblTitle = new()
        {
            AutoSize = true,
            Top = UiHelper.Px(14),
            Font = new Font("Segoe UI", 16f, FontStyle.Bold)
        };

        private readonly Panel _menu = new() { Dock = DockStyle.Fill };
        private readonly FlowLayoutPanel _menuButtons = new()
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };

        private UserControl? _current;   // екранът, който се показва в момента

        public MainForm()
        {
            Text = "Автосервиз";
            ClientSize = new Size(UiHelper.Px(1000), UiHelper.Px(650));
            MinimumSize = new Size(UiHelper.Px(820), UiHelper.Px(560));
            StartPosition = FormStartPosition.CenterScreen;

            _btnBack.Click += (s, e) => ShowMenu();
            _header.Controls.Add(_btnBack);
            _header.Controls.Add(_lblTitle);

            // Главно меню (бутоните са в средата на прозореца)
            AddMenuButton("Клиенти", () => new ClientsForm());
            AddMenuButton("Автомобили", CreateCarsScreen);
            AddMenuButton("Ремонти", () => new RepairsForm());
            AddMenuButton("Справки", () => new ReportsForm());

            var exit = CreateMenuButton("Изход");
            exit.Margin = new Padding(UiHelper.Px(6), UiHelper.Px(24), UiHelper.Px(6), UiHelper.Px(6));
            exit.Click += (s, e) => Close();
            _menuButtons.Controls.Add(exit);

            _menu.Controls.Add(_menuButtons);
            _menu.Resize += (s, e) => CenterMenu();
            _content.Controls.Add(_menu);

            Controls.Add(_content);
            Controls.Add(_header);
            _content.BringToFront();

            Load += (s, e) => ShowMenu();
        }

        private static Button CreateMenuButton(string text) => new Button
        {
            Text = text,
            Width = UiHelper.Px(320),
            Height = UiHelper.Px(54),
            Margin = new Padding(UiHelper.Px(6)),
            Font = new Font("Segoe UI", 12f)
        };

        private void AddMenuButton(string text, Func<UserControl> createScreen)
        {
            var button = CreateMenuButton(text);
            button.Click += (s, e) => Open(text, createScreen());
            _menuButtons.Controls.Add(button);
        }

        // Екранът с автомобили може да поиска да отвори ремонтите на избран автомобил.
        private UserControl CreateCarsScreen()
        {
            var cars = new CarsForm();
            cars.RepairsRequested += carId =>
                BeginInvoke(() => Open("Ремонти", new RepairsForm(carId)));
            return cars;
        }

        private void CenterMenu()
        {
            _menuButtons.Left = Math.Max(0, (_menu.Width - _menuButtons.Width) / 2);
            _menuButtons.Top = Math.Max(0, (_menu.Height - _menuButtons.Height) / 2);
        }

        // Показва екран на мястото на менюто (или на предишния екран).
        private void Open(string title, UserControl screen)
        {
            CloseCurrent();
            _current = screen;
            screen.Dock = DockStyle.Fill;
            _content.Controls.Add(screen);
            screen.BringToFront();

            _menu.Visible = false;
            _btnBack.Visible = true;
            _lblTitle.Left = _btnBack.Right + UiHelper.Px(20);
            _lblTitle.Text = title;
        }

        private void ShowMenu()
        {
            CloseCurrent();
            _menu.Visible = true;
            _btnBack.Visible = false;
            _lblTitle.Left = UiHelper.Px(20);
            _lblTitle.Text = "Автосервиз - главно меню";
            CenterMenu();
        }

        private void CloseCurrent()
        {
            if (_current == null) return;

            _content.Controls.Remove(_current);
            _current.Dispose();
            _current = null;
        }
    }
}
