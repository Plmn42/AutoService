#nullable disable
namespace AutoService.Forms
{
    partial class ClientsForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnNew = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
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
            lblSearch.Size = new Size(160, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Търсене (име или телефон):";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(180, 12);
            txtSearch.Margin = new Padding(3, 6, 12, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 23);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            //
            // btnSearch
            //
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.Location = new Point(415, 9);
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
            btnShowAll.Location = new Point(493, 9);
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
            grid.Size = new Size(900, 330);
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
            tblFields.Controls.Add(lblName, 0, 0);
            tblFields.Controls.Add(txtName, 1, 0);
            tblFields.Controls.Add(lblPhone, 2, 0);
            tblFields.Controls.Add(txtPhone, 3, 0);
            tblFields.Controls.Add(lblEmail, 0, 1);
            tblFields.Controls.Add(txtEmail, 1, 1);
            tblFields.Dock = DockStyle.Bottom;
            tblFields.Location = new Point(0, 377);
            tblFields.Name = "tblFields";
            tblFields.Padding = new Padding(8, 6, 8, 0);
            tblFields.RowCount = 2;
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.Size = new Size(900, 76);
            tblFields.TabIndex = 1;
            //
            // lblName
            //
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Location = new Point(11, 14);
            lblName.Margin = new Padding(3, 6, 8, 6);
            lblName.Name = "lblName";
            lblName.Size = new Size(35, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Име:";
            //
            // txtName
            //
            txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(57, 10);
            txtName.Margin = new Padding(3, 4, 16, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(366, 23);
            txtName.TabIndex = 1;
            //
            // lblPhone
            //
            lblPhone.Anchor = AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(442, 14);
            lblPhone.Margin = new Padding(3, 6, 8, 6);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(54, 15);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Телефон:";
            //
            // txtPhone
            //
            txtPhone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(507, 10);
            txtPhone.Margin = new Padding(3, 4, 16, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(366, 23);
            txtPhone.TabIndex = 3;
            //
            // lblEmail
            //
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(11, 45);
            lblEmail.Margin = new Padding(3, 6, 8, 6);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "E-mail:";
            //
            // txtEmail
            //
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(57, 41);
            txtEmail.Margin = new Padding(3, 4, 16, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(366, 23);
            txtEmail.TabIndex = 5;
            //
            // pnlButtons
            //
            pnlButtons.AutoSize = true;
            pnlButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 453);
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
            // ClientsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(grid);
            Controls.Add(tblFields);
            Controls.Add(pnlButtons);
            Controls.Add(pnlSearch);
            Name = "ClientsForm";
            Size = new Size(900, 500);
            Load += ClientsForm_Load;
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
        private Label lblName;
        private TextBox txtName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private FlowLayoutPanel pnlButtons;
        private Button btnNew;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
    }
}
