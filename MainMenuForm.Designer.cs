namespace Inventory_Managment_Project___Version_2___001
{
    partial class MainMenuForm
    {
       
        private System.ComponentModel.IContainer components = null;

     
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

       
        private void InitializeComponent()
        {
            TitleLabel = new Label();
            InventoryButton = new Button();
            StorageLocationsButton = new Button();
            StockButton = new Button();
            LogoutButton = new Button();
            SuspendLayout();
         
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = Color.White;
            TitleLabel.Location = new Point(12, 9);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(502, 47);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "Inventory Management System";
         
            InventoryButton.BackColor = Color.Red;
            InventoryButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InventoryButton.ForeColor = Color.White;
            InventoryButton.Location = new Point(12, 59);
            InventoryButton.Name = "InventoryButton";
            InventoryButton.Size = new Size(202, 102);
            InventoryButton.TabIndex = 6;
            InventoryButton.Text = "Inventory";
            InventoryButton.UseVisualStyleBackColor = false;
            InventoryButton.Click += InventoryButton_Click;
       
            StorageLocationsButton.BackColor = Color.Red;
            StorageLocationsButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StorageLocationsButton.ForeColor = Color.White;
            StorageLocationsButton.Location = new Point(12, 167);
            StorageLocationsButton.Name = "StorageLocationsButton";
            StorageLocationsButton.Size = new Size(202, 102);
            StorageLocationsButton.TabIndex = 7;
            StorageLocationsButton.Text = "Storage Locations";
            StorageLocationsButton.UseVisualStyleBackColor = false;
            StorageLocationsButton.Click += StorageLocationsButton_Click;
        
            StockButton.BackColor = Color.Red;
            StockButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StockButton.ForeColor = Color.White;
            StockButton.Location = new Point(12, 275);
            StockButton.Name = "StockButton";
            StockButton.Size = new Size(202, 102);
            StockButton.TabIndex = 8;
            StockButton.Text = "Stock";
            StockButton.UseVisualStyleBackColor = false;
            StockButton.Click += StockButton_Click;
        
            LogoutButton.BackColor = Color.Red;
            LogoutButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LogoutButton.ForeColor = Color.White;
            LogoutButton.Location = new Point(586, 336);
            LogoutButton.Name = "LogoutButton";
            LogoutButton.Size = new Size(202, 102);
            LogoutButton.TabIndex = 9;
            LogoutButton.Text = "Logout";
            LogoutButton.UseVisualStyleBackColor = false;
            LogoutButton.Click += LogoutButton_Click;
         
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(LogoutButton);
            Controls.Add(StockButton);
            Controls.Add(StorageLocationsButton);
            Controls.Add(InventoryButton);
            Controls.Add(TitleLabel);
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TitleLabel;
        private Button InventoryButton;
        private Button StorageLocationsButton;
        private Button StockButton;
        private Button LogoutButton;
    }
}