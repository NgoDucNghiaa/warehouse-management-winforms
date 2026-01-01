namespace WarehouseManagement.Forms
{
    public partial class SimpleMainForm : Form
    {
        public SimpleMainForm()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Quản lý sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Quản lý tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Nhập kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Xuất kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SimpleMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}