using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class StorageLocationManagementForm : Form
    {
        public StorageLocationManagementForm()
        {
            InitializeComponent();
            LoadLocations();
        }

        private void LoadLocations()
        {
            LocationListView.Items.Clear();

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT LocationID, Name, Address, Type FROM dbo.Locations ORDER BY Name",
                conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["LocationID"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Address"].ToString());
                item.SubItems.Add(reader["Type"].ToString());

                LocationListView.Items.Add(item);
            }
        }

        private void LocationListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LocationListView.SelectedItems.Count == 0)
                return;

            PopulateFields(LocationListView.SelectedItems[0]);
        }

        private void SelectButton_Click(object sender, EventArgs e)
        {
            if (LocationListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a location.");
                return;
            }

            PopulateFields(LocationListView.SelectedItems[0]);
        }

        private void PopulateFields(ListViewItem item)
        {
            LocationIDTextBox.Text = item.SubItems[0].Text;
            LocationNameTextBox.Text = item.SubItems[1].Text;
            AddressTextBox.Text = item.SubItems[2].Text;
            TypeComboBox.Text = item.SubItems[3].Text;
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LocationIDTextBox.Text))
            {
                MessageBox.Show("Please select a location to update.");
                return;
            }

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                @"UPDATE dbo.Locations
                  SET Name = @name,
                      Address = @address,
                      Type = @type
                  WHERE LocationID = @id", conn);

            cmd.Parameters.Add("@id", SqlDbType.Int)
                          .Value = int.Parse(LocationIDTextBox.Text);

            cmd.Parameters.Add("@name", SqlDbType.NVarChar)
                          .Value = LocationNameTextBox.Text.Trim();

            cmd.Parameters.Add("@address", SqlDbType.NVarChar)
                          .Value = AddressTextBox.Text.Trim();

            cmd.Parameters.Add("@type", SqlDbType.NVarChar)
                          .Value = TypeComboBox.Text;

            cmd.ExecuteNonQuery();

            LoadLocations();
            MessageBox.Show("Location updated successfully.");
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LocationIDTextBox.Text))
            {
                MessageBox.Show("Please select a location to delete.");
                return;
            }

            int locationId = int.Parse(LocationIDTextBox.Text);

            using var conn = DataBase.GetConnection();
            conn.Open();


            using var checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Products WHERE LocationID = @id",
                conn);

            checkCmd.Parameters.Add("@id", SqlDbType.Int).Value = locationId;

            int productCount = (int)checkCmd.ExecuteScalar();

            if (productCount > 0)
            {
                MessageBox.Show(
                    $"This location cannot be deleted.\n" +
                    $"There are {productCount} product(s) assigned to it.",
                    "Delete Blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this location?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            using var deleteCmd = new SqlCommand(
                "DELETE FROM dbo.Locations WHERE LocationID = @id",
                conn);

            deleteCmd.Parameters.Add("@id", SqlDbType.Int).Value = locationId;
            deleteCmd.ExecuteNonQuery();

            LoadLocations();
            ClearFields();

            MessageBox.Show("Location deleted successfully.");
        }

        private void ClearFields()
        {
            LocationIDTextBox.Clear();
            LocationNameTextBox.Clear();
            AddressTextBox.Clear();
            TypeComboBox.SelectedIndex = -1;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {

            using (var form = new StorageLocationAddForm())
            {
                form.ShowDialog();
            }

            LoadLocations();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
