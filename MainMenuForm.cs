using System;
using System.Windows.Forms;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
           
        }

       
        private void InventoryButton_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var form = new InventoryManagementForm())
            {
                form.ShowDialog(); 
            }

            this.Show();
        }

      
        private void StorageLocationsButton_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var form = new StorageLocationManagementForm())
            {
                form.ShowDialog(); 
            }

            this.Show();
        }

        
        private void StockButton_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var form = new StockManagementForm())
            {
                form.ShowDialog(); 
            }

            this.Show();
        }

       
        private void LogoutButton_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }
    }
}
