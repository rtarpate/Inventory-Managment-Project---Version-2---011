using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class InventoryAddItemForm : Form
    {
        public InventoryAddItemForm()
        {
            InitializeComponent();
            LoadLocations();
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

            if (LocationComboBox.Items.Count > 0)
                LocationComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (LocationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a storage location.");
                return;
            }

            var location = (ComboBoxItem)LocationComboBox.SelectedItem;

            using var conn = DataBase.GetConnection();
            conn.Open();

            string sql = @"
                INSERT INTO dbo.Products
                (SKU, Name, Description, Category, UnitPrice, Quantity, LocationID)
                VALUES
                (@SKU, @Name, @Desc, @Cat, @Price, @Qty, @LocationID)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SKU", SKUTextBox.Text);
            cmd.Parameters.AddWithValue("@Name", NameTextBox.Text);
            cmd.Parameters.AddWithValue("@Desc", DescriptionTextBox.Text);
            cmd.Parameters.AddWithValue("@Cat", CategoryComboBox.Text);
            cmd.Parameters.AddWithValue("@Price", decimal.Parse(PriceTextBox.Text));
            cmd.Parameters.AddWithValue("@Qty", int.Parse(QuantityTextBox.Text));
            cmd.Parameters.AddWithValue("@LocationID", location.Value);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Item added successfully.");
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
