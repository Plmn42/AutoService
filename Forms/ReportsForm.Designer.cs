#nullable disable
namespace AutoService.Forms
{
    partial class ReportsForm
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
            tabs = new TabControl();
            tabRevenue = new TabPage();
            gridRevenue = new DataGridView();
            lblTotal = new Label();
            pnlRevenueTop = new FlowLayoutPanel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            chkUnfinished = new CheckBox();
            btnCalculate = new Button();
            tabUnfinished = new TabPage();
            gridUnfinished = new DataGridView();
            pnlUnfinishedTop = new FlowLayoutPanel();
            btnRefresh = new Button();
            lblUnfinished = new Label();
            tabs.SuspendLayout();
            tabRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRevenue).BeginInit();
            pnlRevenueTop.SuspendLayout();
            tabUnfinished.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridUnfinished).BeginInit();
            pnlUnfinishedTop.SuspendLayout();
            SuspendLayout();
            //
            // tabs
            //
            tabs.Controls.Add(tabRevenue);
            tabs.Controls.Add(tabUnfinished);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(900, 500);
            tabs.TabIndex = 0;
            //
            // tabRevenue
            //
            tabRevenue.Controls.Add(gridRevenue);
            tabRevenue.Controls.Add(lblTotal);
            tabRevenue.Controls.Add(pnlRevenueTop);
            tabRevenue.Location = new Point(4, 24);
            tabRevenue.Name = "tabRevenue";
            tabRevenue.Size = new Size(892, 472);
            tabRevenue.TabIndex = 0;
            tabRevenue.Text = "Оборот за период";
            tabRevenue.UseVisualStyleBackColor = true;
            //
            // gridRevenue
            //
            gridRevenue.AllowUserToAddRows = false;
            gridRevenue.AllowUserToDeleteRows = false;
            gridRevenue.AllowUserToResizeRows = false;
            gridRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridRevenue.BackgroundColor = SystemColors.Window;
            gridRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRevenue.Dock = DockStyle.Fill;
            gridRevenue.Location = new Point(0, 83);
            gridRevenue.MultiSelect = false;
            gridRevenue.Name = "gridRevenue";
            gridRevenue.ReadOnly = true;
            gridRevenue.RowHeadersVisible = false;
            gridRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRevenue.Size = new Size(892, 389);
            gridRevenue.TabIndex = 0;
            //
            // lblTotal
            //
            lblTotal.AutoSize = true;
            lblTotal.Dock = DockStyle.Top;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(0, 47);
            lblTotal.Name = "lblTotal";
            lblTotal.Padding = new Padding(8, 4, 8, 6);
            lblTotal.Size = new Size(178, 36);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Оборот: 0.00 €";
            //
            // pnlRevenueTop
            //
            pnlRevenueTop.AutoSize = true;
            pnlRevenueTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRevenueTop.Controls.Add(lblFrom);
            pnlRevenueTop.Controls.Add(dtpFrom);
            pnlRevenueTop.Controls.Add(lblTo);
            pnlRevenueTop.Controls.Add(dtpTo);
            pnlRevenueTop.Controls.Add(chkUnfinished);
            pnlRevenueTop.Controls.Add(btnCalculate);
            pnlRevenueTop.Dock = DockStyle.Top;
            pnlRevenueTop.Location = new Point(0, 0);
            pnlRevenueTop.Name = "pnlRevenueTop";
            pnlRevenueTop.Padding = new Padding(8, 6, 8, 6);
            pnlRevenueTop.Size = new Size(892, 47);
            pnlRevenueTop.TabIndex = 2;
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(11, 15);
            lblFrom.Margin = new Padding(3, 9, 6, 3);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(24, 15);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "От:";
            //
            // dtpFrom
            //
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(44, 12);
            dtpFrom.Margin = new Padding(3, 6, 12, 3);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 23);
            dtpFrom.TabIndex = 1;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(189, 15);
            lblTo.Margin = new Padding(3, 9, 6, 3);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(26, 15);
            lblTo.TabIndex = 2;
            lblTo.Text = "До:";
            //
            // dtpTo
            //
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(224, 12);
            dtpTo.Margin = new Padding(3, 6, 12, 3);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 23);
            dtpTo.TabIndex = 3;
            //
            // chkUnfinished
            //
            chkUnfinished.AutoSize = true;
            chkUnfinished.Location = new Point(369, 15);
            chkUnfinished.Margin = new Padding(3, 9, 12, 3);
            chkUnfinished.Name = "chkUnfinished";
            chkUnfinished.Size = new Size(176, 19);
            chkUnfinished.TabIndex = 4;
            chkUnfinished.Text = "Включи и неготовите ремонти";
            chkUnfinished.UseVisualStyleBackColor = true;
            //
            // btnCalculate
            //
            btnCalculate.AutoSize = true;
            btnCalculate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCalculate.Location = new Point(560, 9);
            btnCalculate.MinimumSize = new Size(0, 32);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Padding = new Padding(10, 3, 10, 3);
            btnCalculate.Size = new Size(120, 32);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Изчисли оборот";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            //
            // tabUnfinished
            //
            tabUnfinished.Controls.Add(gridUnfinished);
            tabUnfinished.Controls.Add(pnlUnfinishedTop);
            tabUnfinished.Location = new Point(4, 24);
            tabUnfinished.Name = "tabUnfinished";
            tabUnfinished.Size = new Size(892, 472);
            tabUnfinished.TabIndex = 1;
            tabUnfinished.Text = "Неготови ремонти";
            tabUnfinished.UseVisualStyleBackColor = true;
            //
            // gridUnfinished
            //
            gridUnfinished.AllowUserToAddRows = false;
            gridUnfinished.AllowUserToDeleteRows = false;
            gridUnfinished.AllowUserToResizeRows = false;
            gridUnfinished.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridUnfinished.BackgroundColor = SystemColors.Window;
            gridUnfinished.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridUnfinished.Dock = DockStyle.Fill;
            gridUnfinished.Location = new Point(0, 47);
            gridUnfinished.MultiSelect = false;
            gridUnfinished.Name = "gridUnfinished";
            gridUnfinished.ReadOnly = true;
            gridUnfinished.RowHeadersVisible = false;
            gridUnfinished.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUnfinished.Size = new Size(892, 425);
            gridUnfinished.TabIndex = 0;
            //
            // pnlUnfinishedTop
            //
            pnlUnfinishedTop.AutoSize = true;
            pnlUnfinishedTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlUnfinishedTop.Controls.Add(btnRefresh);
            pnlUnfinishedTop.Controls.Add(lblUnfinished);
            pnlUnfinishedTop.Dock = DockStyle.Top;
            pnlUnfinishedTop.Location = new Point(0, 0);
            pnlUnfinishedTop.Name = "pnlUnfinishedTop";
            pnlUnfinishedTop.Padding = new Padding(8, 6, 8, 6);
            pnlUnfinishedTop.Size = new Size(892, 47);
            pnlUnfinishedTop.TabIndex = 1;
            //
            // btnRefresh
            //
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.Location = new Point(11, 9);
            btnRefresh.MinimumSize = new Size(0, 32);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(10, 3, 10, 3);
            btnRefresh.Size = new Size(75, 32);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Обнови";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            //
            // lblUnfinished
            //
            lblUnfinished.AutoSize = true;
            lblUnfinished.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUnfinished.Location = new Point(101, 14);
            lblUnfinished.Margin = new Padding(12, 8, 3, 3);
            lblUnfinished.Name = "lblUnfinished";
            lblUnfinished.Size = new Size(160, 20);
            lblUnfinished.TabIndex = 1;
            lblUnfinished.Text = "Неготови ремонти: 0";
            //
            // ReportsForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(tabs);
            Name = "ReportsForm";
            Size = new Size(900, 500);
            Load += ReportsForm_Load;
            tabs.ResumeLayout(false);
            tabRevenue.ResumeLayout(false);
            tabRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridRevenue).EndInit();
            pnlRevenueTop.ResumeLayout(false);
            pnlRevenueTop.PerformLayout();
            tabUnfinished.ResumeLayout(false);
            tabUnfinished.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridUnfinished).EndInit();
            pnlUnfinishedTop.ResumeLayout(false);
            pnlUnfinishedTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabs;
        private TabPage tabRevenue;
        private DataGridView gridRevenue;
        private Label lblTotal;
        private FlowLayoutPanel pnlRevenueTop;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private CheckBox chkUnfinished;
        private Button btnCalculate;
        private TabPage tabUnfinished;
        private DataGridView gridUnfinished;
        private FlowLayoutPanel pnlUnfinishedTop;
        private Button btnRefresh;
        private Label lblUnfinished;
    }
}
