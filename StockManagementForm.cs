using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class StockManagementForm : Form
    {
        public StockManagementForm()
        {
            InitializeComponent();

            LoadStock();

            StockListView.SelectedIndexChanged += StockListView_SelectedIndexChanged;
            SelectButton.Click += SelectButton_Click;
            UpdateButton.Click += UpdateButton_Click;
            BackButton.Click += BackButton_Click;
        }

        
        private void LoadStock()
        {
            StockListView.Items.Clear();

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT ProductID, Name, Quantity FROM dbo.Products",
                conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["ProductID"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Quantity"].ToString());

                StockListView.Items.Add(item);
            }
        }

      
        private void StockListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (StockListView.SelectedItems.Count == 0)
                return;

            PopulateFields(StockListView.SelectedItems[0]);
        }

        private void SelectButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ProductIDTextBox.Text, out int id))
            {
                MessageBox.Show("Enter a valid Product ID.");
                return;
            }

            foreach (ListViewItem item in StockListView.Items)
            {
                if (item.Text == id.ToString())
                {
                    item.Selected = true;
                    PopulateFields(item);
                    return;
                }
            }

            MessageBox.Show("Product ID not found.");
        }

     
        private void PopulateFields(ListViewItem item)
        {
            ProductIDTextBox.Text = item.SubItems[0].Text;
            StockTextBox.Text = item.SubItems[2].Text;
        }

       
        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ProductIDTextBox.Text, out int productId))
            {
                MessageBox.Show("Invalid Product ID.");
                return;
            }

            if (!int.TryParse(StockTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Stock must be a valid non-negative number.");
                return;
            }

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "UPDATE dbo.Products SET Quantity = @qty WHERE ProductID = @id",
                conn);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId;
            cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;

            cmd.ExecuteNonQuery();

            LoadStock();
            MessageBox.Show("Stock updated successfully.");
        }

      
        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
