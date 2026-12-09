#nullable disable
namespace AutoService.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            pnlContent = new Panel();
            pnlMenu = new Panel();
            flowMenu = new FlowLayoutPanel();
            btnClients = new Button();
            btnCars = new Button();
            btnRepairs = new Button();
            btnReports = new Button();
            btnExit = new Button();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlMenu.SuspendLayout();
            flowMenu.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 64);
            pnlHeader.TabIndex = 1;
            //
            // btnBack
            //
            btnBack.AutoSize = true;
            btnBack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnBack.Location = new Point(12, 12);
            btnBack.MinimumSize = new Size(110, 40);
            btnBack.Name = "btnBack";
            btnBack.Padding = new Padding(10, 4, 10, 4);
            btnBack.Size = new Size(110, 40);
            btnBack.TabIndex = 0;
            btnBack.Text = "← Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(140, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Автосервиз - главно меню";
            //
            // pnlContent
            //
            pnlContent.Controls.Add(pnlMenu);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1000, 586);
            pnlContent.TabIndex = 0;
            //
            // pnlMenu
            //
            pnlMenu.Controls.Add(flowMenu);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(1000, 586);
            pnlMenu.TabIndex = 0;
            pnlMenu.Resize += pnlMenu_Resize;
            //
            // flowMenu
            //
            flowMenu.AutoSize = true;
            flowMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowMenu.Controls.Add(btnClients);
            flowMenu.Controls.Add(btnCars);
            flowMenu.Controls.Add(btnRepairs);
            flowMenu.Controls.Add(btnReports);
            flowMenu.Controls.Add(btnExit);
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.Location = new Point(334, 119);
            flowMenu.Name = "flowMenu";
            flowMenu.Size = new Size(332, 348);
            flowMenu.TabIndex = 0;
            flowMenu.WrapContents = false;
            //
            // btnClients
            //
            btnClients.Font = new Font("Segoe UI", 12F);
            btnClients.Location = new Point(6, 6);
            btnClients.Margin = new Padding(6);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(320, 54);
            btnClients.TabIndex = 0;
            btnClients.Text = "Клиенти";
            btnClients.UseVisualStyleBackColor = true;
            btnClients.Click += btnClients_Click;
            //
            // btnCars
            //
            btnCars.Font = new Font("Segoe UI", 12F);
            btnCars.Location = new Point(6, 72);
            btnCars.Margin = new Padding(6);
            btnCars.Name = "btnCars";
            btnCars.Size = new Size(320, 54);
            btnCars.TabIndex = 1;
            btnCars.Text = "Автомобили";
            btnCars.UseVisualStyleBackColor = true;
            btnCars.Click += btnCars_Click;
            //
            // btnRepairs
            //
            btnRepairs.Font = new Font("Segoe UI", 12F);
            btnRepairs.Location = new Point(6, 138);
            btnRepairs.Margin = new Padding(6);
            btnRepairs.Name = "btnRepairs";
            btnRepairs.Size = new Size(320, 54);
            btnRepairs.TabIndex = 2;
            btnRepairs.Text = "Ремонти";
            btnRepairs.UseVisualStyleBackColor = true;
            btnRepairs.Click += btnRepairs_Click;
            //
            // btnReports
            //
            btnReports.Font = new Font("Segoe UI", 12F);
            btnReports.Location = new Point(6, 204);
            btnReports.Margin = new Padding(6);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(320, 54);
            btnReports.TabIndex = 3;
            btnReports.Text = "Справки";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            //
            // btnExit
            //
            btnExit.Font = new Font("Segoe UI", 12F);
            btnExit.Location = new Point(6, 288);
            btnExit.Margin = new Padding(6, 24, 6, 6);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(320, 54);
            btnExit.TabIndex = 4;
            btnExit.Text = "Изход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 650);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(820, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Автосервиз";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            flowMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnBack;
        private Label lblTitle;
        private Panel pnlContent;
        private Panel pnlMenu;
        private FlowLayoutPanel flowMenu;
        private Button btnClients;
        private Button btnCars;
        private Button btnRepairs;
        private Button btnReports;
        private Button btnExit;
    }
}
