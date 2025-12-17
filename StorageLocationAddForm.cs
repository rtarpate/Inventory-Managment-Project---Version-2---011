using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class StorageLocationAddForm : Form
    {
        public StorageLocationAddForm()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                TypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Location name and type are required.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using var conn = DataBase.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                @"INSERT INTO dbo.Locations (Name, Address, Type)
                  VALUES (@name, @address, @type)", conn);

            cmd.Parameters.Add("@name", SqlDbType.NVarChar)
                          .Value = NameTextBox.Text.Trim();

            cmd.Parameters.Add("@address", SqlDbType.NVarChar)
                          .Value = AddressTextBox.Text.Trim();

            cmd.Parameters.Add("@type", SqlDbType.NVarChar)
                          .Value = TypeComboBox.Text;

            cmd.ExecuteNonQuery();

            MessageBox.Show(
                "Location added successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

           
            this.Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
