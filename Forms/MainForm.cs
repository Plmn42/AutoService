namespace AutoService.Forms
{
    public partial class MainForm : Form
    {
        private UserControl? _current;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            ShowMenu();
        }

        private void btnBack_Click(object? sender, EventArgs e) => ShowMenu();

        private void btnClients_Click(object? sender, EventArgs e) =>
            Open("Клиенти", new ClientsForm());

        private void btnCars_Click(object? sender, EventArgs e) =>
            Open("Автомобили", CreateCarsScreen());

        private void btnRepairs_Click(object? sender, EventArgs e) =>
            Open("Ремонти", new RepairsForm());

        private void btnReports_Click(object? sender, EventArgs e) =>
            Open("Справки", new ReportsForm());

        private void btnExit_Click(object? sender, EventArgs e) => Close();

        private void pnlMenu_Resize(object? sender, EventArgs e) => CenterMenu();

        private UserControl CreateCarsScreen()
        {
            var cars = new CarsForm();
            cars.RepairsRequested += carId =>
                BeginInvoke(() => Open("Ремонти", new RepairsForm(carId)));
            return cars;
        }

        private void CenterMenu()
        {
            if (DesignMode) return;

            flowMenu.Left = Math.Max(0, (pnlMenu.Width - flowMenu.Width) / 2);
            flowMenu.Top = Math.Max(0, (pnlMenu.Height - flowMenu.Height) / 2);
        }

        private void Open(string title, UserControl screen)
        {
            CloseCurrent();
            _current = screen;
            screen.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(screen);
            screen.BringToFront();

            pnlMenu.Visible = false;
            btnBack.Visible = true;
            lblTitle.Left = btnBack.Right + 20;
            lblTitle.Text = title;
        }

        private void ShowMenu()
        {
            CloseCurrent();
            pnlMenu.Visible = true;
            btnBack.Visible = false;
            lblTitle.Left = 20;
            lblTitle.Text = "Автосервиз - главно меню";
            CenterMenu();
        }

        private void CloseCurrent()
        {
            if (_current == null) return;

            pnlContent.Controls.Remove(_current);
            _current.Dispose();
            _current = null;
        }
    }
}
