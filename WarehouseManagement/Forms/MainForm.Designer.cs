namespace WarehouseManagement.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnProducts;
        private Button btnStockIn;
        private Button btnStockOut;
        private Button btnInventory;
        private Button btnSuppliers;
        private Button btnCustomers;
        private Button btnCategories;
        private Button btnUserManagement;
        private Button btnLogout;
        private Label lblWelcome;
        private Label lblTitle;
        private Panel panelMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnProducts = new Button();
            this.btnStockIn = new Button();
            this.btnStockOut = new Button();
            this.btnInventory = new Button();
            this.btnSuppliers = new Button();
            this.btnCustomers = new Button();
            this.btnCategories = new Button();
            this.btnUserManagement = new Button();
            this.btnLogout = new Button();
            this.lblWelcome = new Label();
            this.lblTitle = new Label();
            this.panelMenu = new Panel();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(0, 123, 255);
            this.lblTitle.Location = new Point(250, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(300, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ KHO";
            
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Microsoft Sans Serif", 10F);
            this.lblWelcome.Location = new Point(50, 80);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(200, 17);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Chào mừng: [Tên người dùng]";
            
            // panelMenu
            this.panelMenu.BackColor = Color.FromArgb(248, 249, 250);
            this.panelMenu.BorderStyle = BorderStyle.FixedSingle;
            this.panelMenu.Controls.Add(this.btnProducts);
            this.panelMenu.Controls.Add(this.btnStockIn);
            this.panelMenu.Controls.Add(this.btnStockOut);
            this.panelMenu.Controls.Add(this.btnInventory);
            this.panelMenu.Controls.Add(this.btnSuppliers);
            this.panelMenu.Controls.Add(this.btnCustomers);
            this.panelMenu.Controls.Add(this.btnCategories);
            this.panelMenu.Controls.Add(this.btnUserManagement);
            this.panelMenu.Location = new Point(50, 120);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new Size(700, 350);
            this.panelMenu.TabIndex = 2;
            
            // btnProducts
            this.btnProducts.BackColor = Color.FromArgb(0, 123, 255);
            this.btnProducts.ForeColor = Color.White;
            this.btnProducts.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnProducts.Location = new Point(50, 30);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new Size(150, 60);
            this.btnProducts.TabIndex = 0;
            this.btnProducts.Text = "QUẢN LÝ\nSẢN PHẨM";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new EventHandler(this.btnProducts_Click);
            
            // btnStockIn
            this.btnStockIn.BackColor = Color.FromArgb(40, 167, 69);
            this.btnStockIn.ForeColor = Color.White;
            this.btnStockIn.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnStockIn.Location = new Point(250, 30);
            this.btnStockIn.Name = "btnStockIn";
            this.btnStockIn.Size = new Size(150, 60);
            this.btnStockIn.TabIndex = 1;
            this.btnStockIn.Text = "NHẬP KHO";
            this.btnStockIn.UseVisualStyleBackColor = false;
            this.btnStockIn.Click += new EventHandler(this.btnStockIn_Click);
            
            // btnStockOut
            this.btnStockOut.BackColor = Color.FromArgb(220, 53, 69);
            this.btnStockOut.ForeColor = Color.White;
            this.btnStockOut.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnStockOut.Location = new Point(450, 30);
            this.btnStockOut.Name = "btnStockOut";
            this.btnStockOut.Size = new Size(150, 60);
            this.btnStockOut.TabIndex = 2;
            this.btnStockOut.Text = "XUẤT KHO";
            this.btnStockOut.UseVisualStyleBackColor = false;
            this.btnStockOut.Click += new EventHandler(this.btnStockOut_Click);
            
            // btnInventory
            this.btnInventory.BackColor = Color.FromArgb(255, 193, 7);
            this.btnInventory.ForeColor = Color.Black;
            this.btnInventory.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnInventory.Location = new Point(50, 120);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new Size(150, 60);
            this.btnInventory.TabIndex = 3;
            this.btnInventory.Text = "TỒN KHO";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new EventHandler(this.btnInventory_Click);
            
            // btnSuppliers
            this.btnSuppliers.BackColor = Color.FromArgb(23, 162, 184);
            this.btnSuppliers.ForeColor = Color.White;
            this.btnSuppliers.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnSuppliers.Location = new Point(250, 120);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new Size(150, 60);
            this.btnSuppliers.TabIndex = 4;
            this.btnSuppliers.Text = "NHÀ CUNG CẤP";
            this.btnSuppliers.UseVisualStyleBackColor = false;
            this.btnSuppliers.Click += new EventHandler(this.btnSuppliers_Click);
            
            // btnCustomers
            this.btnCustomers.BackColor = Color.FromArgb(108, 117, 125);
            this.btnCustomers.ForeColor = Color.White;
            this.btnCustomers.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnCustomers.Location = new Point(450, 120);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new Size(150, 60);
            this.btnCustomers.TabIndex = 5;
            this.btnCustomers.Text = "KHÁCH HÀNG";
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new EventHandler(this.btnCustomers_Click);
            
            // btnCategories
            this.btnCategories.BackColor = Color.FromArgb(111, 66, 193);
            this.btnCategories.ForeColor = Color.White;
            this.btnCategories.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnCategories.Location = new Point(50, 210);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new Size(150, 60);
            this.btnCategories.TabIndex = 6;
            this.btnCategories.Text = "DANH MỤC";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Click += new EventHandler(this.btnCategories_Click);
            
            // btnUserManagement
            this.btnUserManagement.BackColor = Color.FromArgb(220, 53, 69);
            this.btnUserManagement.ForeColor = Color.White;
            this.btnUserManagement.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnUserManagement.Location = new Point(250, 210);
            this.btnUserManagement.Name = "btnUserManagement";
            this.btnUserManagement.Size = new Size(150, 60);
            this.btnUserManagement.TabIndex = 7;
            this.btnUserManagement.Text = "QUẢN LÝ\nNGƯỜI DÙNG";
            this.btnUserManagement.UseVisualStyleBackColor = false;
            this.btnUserManagement.Click += new EventHandler(this.btnUserManagement_Click);
            
            // btnLogout
            this.btnLogout.BackColor = Color.FromArgb(108, 117, 125);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.btnLogout.Location = new Point(650, 500);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(100, 40);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "ĐĂNG XUẤT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new EventHandler(this.btnLogout_Click);
            
            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý kho hàng";
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}