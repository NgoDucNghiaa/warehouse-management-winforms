using WarehouseManagement.Models;

namespace WarehouseManagement.Forms
{
    public partial class StockOutForm : Form
    {
        private User currentUser;

        public StockOutForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void StockOutForm_Load(object sender, EventArgs e)
        {
            lblInfo.Text = "Chức năng xuất kho đang được phát triển...";
        }
    }
}