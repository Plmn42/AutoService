#nullable disable
namespace AutoService.Forms
{
    partial class RepairsForm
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
            pnlTop = new FlowLayoutPanel();
            lblCar = new Label();
            cmbCar = new ComboBox();
            grid = new DataGridView();
            tblFields = new TableLayoutPanel();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            pnlButtons = new FlowLayoutPanel();
            btnNew = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            tblFields.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.AutoSize = true;
            pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlTop.Controls.Add(lblCar);
            pnlTop.Controls.Add(cmbCar);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8, 6, 8, 6);
            pnlTop.Size = new Size(900, 41);
            pnlTop.TabIndex = 3;
            //
            // lblCar
            //
            lblCar.AutoSize = true;
            lblCar.Location = new Point(11, 15);
            lblCar.Margin = new Padding(3, 9, 6, 3);
            lblCar.Name = "lblCar";
            lblCar.Size = new Size(64, 15);
            lblCar.TabIndex = 0;
            lblCar.Text = "Автомобил:";
            //
            // cmbCar
            //
            cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCar.FormattingEnabled = true;
            cmbCar.Location = new Point(84, 12);
            cmbCar.Margin = new Padding(3, 6, 12, 3);
            cmbCar.Name = "cmbCar";
            cmbCar.Size = new Size(600, 23);
            cmbCar.TabIndex = 1;
            cmbCar.SelectedIndexChanged += cmbCar_SelectedIndexChanged;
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
            grid.Location = new Point(0, 41);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(900, 250);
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
            tblFields.Controls.Add(lblDate, 0, 0);
            tblFields.Controls.Add(dtpDate, 1, 0);
            tblFields.Controls.Add(lblPrice, 2, 0);
            tblFields.Controls.Add(txtPrice, 3, 0);
            tblFields.Controls.Add(lblDescription, 0, 1);
            tblFields.Controls.Add(txtDescription, 1, 1);
            tblFields.Controls.Add(lblStatus, 0, 2);
            tblFields.Controls.Add(cmbStatus, 1, 2);
            tblFields.Dock = DockStyle.Bottom;
            tblFields.Location = new Point(0, 291);
            tblFields.Name = "tblFields";
            tblFields.Padding = new Padding(8, 6, 8, 0);
            tblFields.RowCount = 3;
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.RowStyles.Add(new RowStyle());
            tblFields.Size = new Size(900, 106);
            tblFields.TabIndex = 1;
            //
            // lblDate
            //
            lblDate.Anchor = AnchorStyles.Left;
            lblDate.AutoSize = true;
            lblDate.Location = new Point(11, 14);
            lblDate.Margin = new Padding(3, 6, 8, 6);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(36, 15);
            lblDate.TabIndex = 0;
            lblDate.Text = "Дата:";
            //
            // dtpDate
            //
            dtpDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(58, 10);
            dtpDate.Margin = new Padding(3, 4, 16, 4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(372, 23);
            dtpDate.TabIndex = 1;
            //
            // lblPrice
            //
            lblPrice.Anchor = AnchorStyles.Left;
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(449, 14);
            lblPrice.Margin = new Padding(3, 6, 8, 6);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(57, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Цена (€):";
            //
            // txtPrice
            //
            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Location = new Point(517, 10);
            txtPrice.Margin = new Padding(3, 4, 16, 4);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(356, 23);
            txtPrice.TabIndex = 3;
            //
            // lblDescription
            //
            lblDescription.Anchor = AnchorStyles.Left;
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(11, 45);
            lblDescription.Margin = new Padding(3, 6, 8, 6);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(62, 15);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Описание:";
            //
            // txtDescription
            //
            txtDescription.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblFields.SetColumnSpan(txtDescription, 3);
            txtDescription.Location = new Point(84, 41);
            txtDescription.Margin = new Padding(3, 4, 16, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(789, 23);
            txtDescription.TabIndex = 5;
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(11, 76);
            lblStatus.Margin = new Padding(3, 6, 8, 6);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(47, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Статус:";
            //
            // cmbStatus
            //
            cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(84, 72);
            cmbStatus.Margin = new Padding(3, 4, 16, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(346, 23);
            cmbStatus.TabIndex = 7;
            //
            // pnlButtons
            //
            pnlButtons.AutoSize = true;
            pnlButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlButtons.Controls.Add(btnNew);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 397);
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
            btnAdd.Size = new Size(110, 32);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добави ремонт";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnSave
            //
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Location = new Point(243, 9);
            btnSave.MinimumSize = new Size(0, 32);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(10, 3, 10, 3);
            btnSave.Size = new Size(120, 32);
            btnSave.TabIndex = 2;
            btnSave.Text = "Запази промени";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // RepairsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(grid);
            Controls.Add(tblFields);
            Controls.Add(pnlButtons);
            Controls.Add(pnlTop);
            Name = "RepairsForm";
            Size = new Size(900, 444);
            Load += RepairsForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            tblFields.ResumeLayout(false);
            tblFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlTop;
        private Label lblCar;
        private ComboBox cmbCar;
        private DataGridView grid;
        private TableLayoutPanel tblFields;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private FlowLayoutPanel pnlButtons;
        private Button btnNew;
        private Button btnAdd;
        private Button btnSave;
    }
}
