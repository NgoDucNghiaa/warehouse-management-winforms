namespace WarehouseManagement.Forms
{
    partial class UserManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblInfo;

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
            this.lblInfo = new Label();
            this.SuspendLayout();
            
            // lblInfo
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new Font("Microsoft Sans Serif", 12F);
            this.lblInfo.Location = new Point(100, 100);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new Size(200, 20);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Chức năng đang phát triển...";
            
            // UserManagementForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 300);
            this.Controls.Add(this.lblInfo);
            this.Name = "UserManagementForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý người dùng";
            this.Load += new EventHandler(this.UserManagementForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}