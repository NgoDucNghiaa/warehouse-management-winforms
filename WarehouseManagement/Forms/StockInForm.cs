using WarehouseManagement.Models;

namespace WarehouseManagement.Forms
{
    public partial class StockInForm : Form
    {
        private User currentUser;

        public StockInForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void StockInForm_Load(object sender, EventArgs e)
        {
            lblInfo.Text = "Chức năng nhập kho đang được phát triển...";
        }
    }
}