using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class InventoryManagementForm : Form
    {
        public InventoryManagementForm()
        {
            InitializeComponent();
            LoadLocations();
            LoadInventory();
        }

        private void LoadLocations()
        {
            LocationComboBox.Items.Clear();

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT LocationID, Name FROM dbo.Locations ORDER BY Name", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                LocationComboBox.Items.Add(
                    new ComboBoxItem(
                        reader["Name"].ToString(),
                        (int)reader["LocationID"]
                    )
                );
            }
        }

        private void LoadInventory()
        {
            InventoryListView.Items.Clear();

            using var conn = DataBase.GetConnection();
            conn.Open();

            string sql = @"
                SELECT 
                    p.ProductID,
                    p.SKU,
                    p.Name,
                    p.Category,
                    p.UnitPrice,
                    p.Quantity,
                    p.LocationID,
                    l.Name AS LocationName
                FROM dbo.Products p
                JOIN dbo.Locations l ON p.LocationID = l.LocationID";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["ProductID"].ToString());
                item.SubItems.Add(reader["SKU"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Category"].ToString());
                item.SubItems.Add(reader["UnitPrice"].ToString());
                item.SubItems.Add(reader["Quantity"].ToString());
                item.SubItems.Add(reader["LocationName"].ToString());

                item.Tag = reader["LocationID"]; // store LocationID
                InventoryListView.Items.Add(item);
            }
        }

        private void SelectItemButton_Click(object sender, EventArgs e)
        {
            if (InventoryListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            var item = InventoryListView.SelectedItems[0];

            ProductIDTextBox.Text = item.SubItems[0].Text;
            ProductNameTextBox.Text = item.SubItems[2].Text;
            CategoryComboBox.Text = item.SubItems[3].Text;
            PriceTextBox.Text = item.SubItems[4].Text;
            QuantityTextBox.Text = item.SubItems[5].Text;

            int locationId = (int)item.Tag;

            foreach (ComboBoxItem loc in LocationComboBox.Items)
            {
                if (loc.Value == locationId)
                {
                    LocationComboBox.SelectedItem = loc;
                    break;
                }
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (LocationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a location.");
                return;
            }

            var location = (ComboBoxItem)LocationComboBox.SelectedItem;

            using var conn = DataBase.GetConnection();
            conn.Open();

            string sql = @"
                UPDATE dbo.Products
                SET Name=@Name,
                    Category=@Category,
                    UnitPrice=@Price,
                    Quantity=@Quantity,
                    LocationID=@LocationID
                WHERE ProductID=@ProductID";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", ProductNameTextBox.Text);
            cmd.Parameters.AddWithValue("@Category", CategoryComboBox.Text);
            cmd.Parameters.AddWithValue("@Price", decimal.Parse(PriceTextBox.Text));
            cmd.Parameters.AddWithValue("@Quantity", int.Parse(QuantityTextBox.Text));
            cmd.Parameters.AddWithValue("@LocationID", location.Value);
            cmd.Parameters.AddWithValue("@ProductID", int.Parse(ProductIDTextBox.Text));

            cmd.ExecuteNonQuery();

            LoadInventory();
            MessageBox.Show("Product updated successfully.");
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProductIDTextBox.Text))
                return;

            var confirm = MessageBox.Show(
                "Delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd =
                new SqlCommand("DELETE FROM dbo.Products WHERE ProductID=@ID", conn);

            cmd.Parameters.AddWithValue("@ID", int.Parse(ProductIDTextBox.Text));
            cmd.ExecuteNonQuery();

            LoadInventory();
        }

        private void AddNewButton_Click(object sender, EventArgs e)
        {
            using var form = new InventoryAddItemForm();
            form.ShowDialog();
            LoadInventory();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
