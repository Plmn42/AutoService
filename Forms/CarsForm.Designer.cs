#nullable disable
namespace AutoService.Forms
{
    partial class CarsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSearch = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            grid = new DataGridView();
            tblFields = new TableLayoutPanel();
            lblClient = new Label();
            cmbClient = new ComboBox();
            lblPlate = new Label();
            txtPlate = new TextBox();
            lblMake = new Label();
            txtMake = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblYear = new Label();
            txtYear = new TextBox();
            lblMileage = new Label();
            txtMileage = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnNew = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnRepairs = new Button();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            tblFields.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            //
            // pnlSearch
            //
            pnlSearch.AutoSize = true;
            pnlSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnShowAll);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(8, 6, 8, 6);
            pnlSearch.Size = new Size(900, 47);
            pnlSearch.TabIndex = 3;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(11, 15);
            lblSearch.Margin = new Padding(3, 9, 6, 3);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(140, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Търсене по рег. номер:";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(160, 12);
            txtSearch.Margin = new Padding(3, 6, 12, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            //
            // btnSearch
            //
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.Location = new Point(375, 9);
            btnSearch.MinimumSize = new Size(0, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(10, 3, 10, 3);
            btnSearch.Size = new Size(72, 32);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Търси";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            //
            // btnShowAll
            //
            btnShowAll.AutoSize = true;
            btnShowAll.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowAll.Location = new Point(453, 9);
            btnShowAll.MinimumSize = new Size(0, 32);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Padding = new Padding(10, 3, 10, 3);
            btnShowAll.Size = new Size(120, 32);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Покажи всички";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(0, 47);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(900, 230);
            grid.TabIndex = 0;
            grid.SelectionChanged += grid_SelectionChanged;
            //
            // tblFields
            //
            tblFields.AutoSize = true;
            tblFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblFields.ColumnCount = 4;
            tblFields.ColumnStyles.Add(new ColumnStyle());
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFields.ColumnStyles.Add(new ColumnStyle());
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFields.Controls.Add(lblClient, 0, 0);
            tblFields.Controls.Add(cmbClient, 1, 0);
            tblFields.Controls.Add(lblPlate, 2, 0);
            tblFields.Controls.Add(txtPlate, 3, 0);
            tblFields.Controls.Add(lblMake, 0, 1);
            tblFields.Controls.Add(txtMake, 1, 1);
            tblFields.Controls.Add(lblModel, 2, 1);
            tblFields.Controls.Add(txtModel, 3, 1);
            tblFields.Controls.Add(lblYear, 0, 2);
            tblFields.Controls.Add(txtYear, 1, 2);
            tblFields.Controls.Add(lblMileage, 2, 2);
            tblFields.Controls.Add(txtMileage, 3, 2);
            tblFields.Dock = DockStyle.Bottom;
            tblFields.Location = new Point(0, 277);
            tblFields.Name = "tblFields";
            tblFields.Padding = new Padding(8, 6, 8, 0);
            tblFields.RowCount = 3;
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.Size = new Size(900, 106);
            tblFields.TabIndex = 1;
            //
            // lblClient
            //
            lblClient.Anchor = AnchorStyles.Left;
            lblClient.AutoSize = true;
            lblClient.Location = new Point(11, 14);
            lblClient.Margin = new Padding(3, 6, 8, 6);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(46, 15);
            lblClient.TabIndex = 0;
            lblClient.Text = "Клиент:";
            //
            // cmbClient
            //
            cmbClient.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(69, 10);
            cmbClient.Margin = new Padding(3, 4, 16, 4);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(360, 23);
            cmbClient.TabIndex = 1;
            //
            // lblPlate
            //
            lblPlate.Anchor = AnchorStyles.Left;
            lblPlate.AutoSize = true;
            lblPlate.Location = new Point(448, 14);
            lblPlate.Margin = new Padding(3, 6, 8, 6);
            lblPlate.Name = "lblPlate";
            lblPlate.Size = new Size(67, 15);
            lblPlate.TabIndex = 2;
            lblPlate.Text = "Рег. номер:";
            //
            // txtPlate
            //
            txtPlate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPlate.Location = new Point(526, 10);
            txtPlate.Margin = new Padding(3, 4, 16, 4);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(347, 23);
            txtPlate.TabIndex = 3;
            //
            // lblMake
            //
            lblMake.Anchor = AnchorStyles.Left;
            lblMake.AutoSize = true;
            lblMake.Location = new Point(11, 45);
            lblMake.Margin = new Padding(3, 6, 8, 6);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(45, 15);
            lblMake.TabIndex = 4;
            lblMake.Text = "Марка:";
            //
            // txtMake
            //
            txtMake.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMake.Location = new Point(69, 41);
            txtMake.Margin = new Padding(3, 4, 16, 4);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(360, 23);
            txtMake.TabIndex = 5;
            //
            // lblModel
            //
            lblModel.Anchor = AnchorStyles.Left;
            lblModel.AutoSize = true;
            lblModel.Location = new Point(448, 45);
            lblModel.Margin = new Padding(3, 6, 8, 6);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(44, 15);
            lblModel.TabIndex = 6;
            lblModel.Text = "Модел:";
            //
            // txtModel
            //
            txtModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtModel.Location = new Point(526, 41);
            txtModel.Margin = new Padding(3, 4, 16, 4);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(347, 23);
            txtModel.TabIndex = 7;
            //
            // lblYear
            //
            lblYear.Anchor = AnchorStyles.Left;
            lblYear.AutoSize = true;
            lblYear.Location = new Point(11, 76);
            lblYear.Margin = new Padding(3, 6, 8, 6);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(48, 15);
            lblYear.TabIndex = 8;
            lblYear.Text = "Година:";
            //
            // txtYear
            //
            txtYear.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtYear.Location = new Point(69, 72);
            txtYear.Margin = new Padding(3, 4, 16, 4);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(360, 23);
            txtYear.TabIndex = 9;
            //
            // lblMileage
            //
            lblMileage.Anchor = AnchorStyles.Left;
            lblMileage.AutoSize = true;
            lblMileage.Location = new Point(448, 76);
            lblMileage.Margin = new Padding(3, 6, 8, 6);
            lblMileage.Name = "lblMileage";
            lblMileage.Size = new Size(72, 15);
            lblMileage.TabIndex = 10;
            lblMileage.Text = "Пробег (км):";
            //
            // txtMileage
            //
            txtMileage.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMileage.Location = new Point(526, 72);
            txtMileage.Margin = new Padding(3, 4, 16, 4);
            txtMileage.Name = "txtMileage";
            txtMileage.Size = new Size(347, 23);
            txtMileage.TabIndex = 11;
            //
            // pnlButtons
            //
            pnlButtons.AutoSize = true;
            pnlButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnRepairs);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 383);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Padding = new Padding(8, 6, 8, 6);
            pnlButtons.Size = new Size(900, 47);
            pnlButtons.TabIndex = 2;
            //
            // btnNew
            //
            btnNew.AutoSize = true;
            btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNew.Location = new Point(11, 9);
            btnNew.MinimumSize = new Size(0, 32);
            btnNew.Name = "btnNew";
            btnNew.Padding = new Padding(10, 3, 10, 3);
            btnNew.Size = new Size(110, 32);
            btnNew.TabIndex = 0;
            btnNew.Text = "Нов (изчисти)";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            //
            // btnAdd
            //
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.Location = new Point(127, 9);
            btnAdd.MinimumSize = new Size(0, 32);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(10, 3, 10, 3);
            btnAdd.Size = new Size(80, 32);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добави";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnSave
            //
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Location = new Point(213, 9);
            btnSave.MinimumSize = new Size(0, 32);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(10, 3, 10, 3);
            btnSave.Size = new Size(120, 32);
            btnSave.TabIndex = 2;
            btnSave.Text = "Запази промени";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // btnDelete
            //
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.Location = new Point(339, 9);
            btnDelete.MinimumSize = new Size(0, 32);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(10, 3, 10, 3);
            btnDelete.Size = new Size(80, 32);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Изтрий";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // btnRepairs
            //
            btnRepairs.AutoSize = true;
            btnRepairs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRepairs.Location = new Point(425, 9);
            btnRepairs.MinimumSize = new Size(0, 32);
            btnRepairs.Name = "btnRepairs";
            btnRepairs.Padding = new Padding(10, 3, 10, 3);
            btnRepairs.Size = new Size(170, 32);
            btnRepairs.TabIndex = 4;
            btnRepairs.Text = "Ремонти на автомобила";
            btnRepairs.UseVisualStyleBackColor = true;
            btnRepairs.Click += btnRepairs_Click;
            //
            // CarsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(grid);
            Controls.Add(tblFields);
            Controls.Add(pnlButtons);
            Controls.Add(pnlSearch);
            Name = "CarsForm";
            Size = new Size(900, 430);
            Load += CarsForm_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            tblFields.ResumeLayout(false);
            tblFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private DataGridView grid;
        private TableLayoutPanel tblFields;
        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblPlate;
        private TextBox txtPlate;
        private Label lblMake;
        private TextBox txtMake;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblYear;
        private TextBox txtYear;
        private Label lblMileage;
        private TextBox txtMileage;
        private FlowLayoutPanel pnlButtons;
        private Button btnNew;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnRepairs;
    }
}
