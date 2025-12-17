namespace Inventory_Managment_Project___Version_2___001
{
    partial class InventoryManagementForm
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
            InventoryListView = new ListView();
            ProductID = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            NameColumn = new ColumnHeader();
            Category = new ColumnHeader();
            Price = new ColumnHeader();
            Quantity = new ColumnHeader();
            LocationID = new ColumnHeader();
            ProductIDTextBox = new TextBox();
            ProductIDLabel = new Label();
            ProductNameLabel = new Label();
            ProductNameTextBox = new TextBox();
            ProductDescriptionLabel = new Label();
            ProductDescriptionTextBox = new TextBox();
            CategoryComboBox = new ComboBox();
            ProductCategoryLabel = new Label();
            ProductPriceLabel = new Label();
            PriceTextBox = new TextBox();
            ProductQuantityLabel = new Label();
            QuantityTextBox = new TextBox();
            SelectItemButton = new Button();
            UpdateButton = new Button();
            DeleteButton = new Button();
            AddNewButton = new Button();
            BackButton = new Button();
            ProductLocationLabel = new Label();
            LocationComboBox = new ComboBox();
            SuspendLayout();
           
            InventoryListView.Columns.AddRange(new ColumnHeader[] { ProductID, columnHeader1, NameColumn, Category, Price, Quantity, LocationID });
            InventoryListView.FullRowSelect = true;
            InventoryListView.GridLines = true;
            InventoryListView.Location = new Point(12, 59);
            InventoryListView.Name = "InventoryListView";
            InventoryListView.Size = new Size(511, 137);
            InventoryListView.TabIndex = 0;
            InventoryListView.UseCompatibleStateImageBehavior = false;
            InventoryListView.View = View.Details;
          
            ProductID.Text = "ProductID";
            ProductID.Width = 70;
            
            columnHeader1.Tag = "SKUColumn";
            columnHeader1.Text = "SKU";
            
            NameColumn.Text = "Name";
             
            Category.Text = "Category";
            
            Price.Text = "Price";
           
            Quantity.Text = "Quantity";
          
            LocationID.Text = "LocationID";
           
            ProductIDTextBox.Location = new Point(220, 202);
            ProductIDTextBox.Name = "ProductIDTextBox";
            ProductIDTextBox.Size = new Size(118, 23);
            ProductIDTextBox.TabIndex = 1;
           
            ProductIDLabel.AutoSize = true;
            ProductIDLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductIDLabel.ForeColor = Color.White;
            ProductIDLabel.Location = new Point(12, 199);
            ProductIDLabel.Name = "ProductIDLabel";
            ProductIDLabel.Size = new Size(111, 30);
            ProductIDLabel.TabIndex = 2;
            ProductIDLabel.Text = "ProductID:";
          
            ProductNameLabel.AutoSize = true;
            ProductNameLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductNameLabel.ForeColor = Color.White;
            ProductNameLabel.Location = new Point(12, 232);
            ProductNameLabel.Name = "ProductNameLabel";
            ProductNameLabel.Size = new Size(152, 30);
            ProductNameLabel.TabIndex = 4;
            ProductNameLabel.Text = "Product Name:";
           
            ProductNameTextBox.Location = new Point(220, 239);
            ProductNameTextBox.Name = "ProductNameTextBox";
            ProductNameTextBox.Size = new Size(118, 23);
            ProductNameTextBox.TabIndex = 3;
          
            ProductDescriptionLabel.AutoSize = true;
            ProductDescriptionLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductDescriptionLabel.ForeColor = Color.White;
            ProductDescriptionLabel.Location = new Point(12, 272);
            ProductDescriptionLabel.Name = "ProductDescriptionLabel";
            ProductDescriptionLabel.Size = new Size(201, 30);
            ProductDescriptionLabel.TabIndex = 6;
            ProductDescriptionLabel.Text = "Product Description:";
           
            ProductDescriptionTextBox.Location = new Point(220, 279);
            ProductDescriptionTextBox.Name = "ProductDescriptionTextBox";
            ProductDescriptionTextBox.Size = new Size(118, 23);
            ProductDescriptionTextBox.TabIndex = 5;
           
            CategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Items.AddRange(new object[] { "DVD", "Blue-Ray", "VHS", "HD-DVD", "Digital" });
            CategoryComboBox.Location = new Point(220, 317);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(121, 23);
            CategoryComboBox.TabIndex = 7;
          
            ProductCategoryLabel.AutoSize = true;
            ProductCategoryLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductCategoryLabel.ForeColor = Color.White;
            ProductCategoryLabel.Location = new Point(12, 310);
            ProductCategoryLabel.Name = "ProductCategoryLabel";
            ProductCategoryLabel.Size = new Size(179, 30);
            ProductCategoryLabel.TabIndex = 8;
            ProductCategoryLabel.Text = "Product Category:";
           
            ProductPriceLabel.AutoSize = true;
            ProductPriceLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductPriceLabel.ForeColor = Color.White;
            ProductPriceLabel.Location = new Point(12, 349);
            ProductPriceLabel.Name = "ProductPriceLabel";
            ProductPriceLabel.Size = new Size(141, 30);
            ProductPriceLabel.TabIndex = 10;
            ProductPriceLabel.Text = "Product Price:";
           
            PriceTextBox.Location = new Point(220, 349);
            PriceTextBox.Name = "PriceTextBox";
            PriceTextBox.Size = new Size(118, 23);
            PriceTextBox.TabIndex = 9;
           
            ProductQuantityLabel.AutoSize = true;
            ProductQuantityLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductQuantityLabel.ForeColor = Color.White;
            ProductQuantityLabel.Location = new Point(15, 378);
            ProductQuantityLabel.Name = "ProductQuantityLabel";
            ProductQuantityLabel.Size = new Size(176, 30);
            ProductQuantityLabel.TabIndex = 12;
            ProductQuantityLabel.Text = "Product Quantity:";
           
            QuantityTextBox.Location = new Point(220, 385);
            QuantityTextBox.Name = "QuantityTextBox";
            QuantityTextBox.Size = new Size(118, 23);
            QuantityTextBox.TabIndex = 11;
          
            SelectItemButton.BackColor = Color.Red;
            SelectItemButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectItemButton.ForeColor = Color.White;
            SelectItemButton.Location = new Point(529, 59);
            SelectItemButton.Name = "SelectItemButton";
            SelectItemButton.Size = new Size(111, 41);
            SelectItemButton.TabIndex = 13;
            SelectItemButton.Text = "Select Item";
            SelectItemButton.UseVisualStyleBackColor = false;
            SelectItemButton.Click += SelectItemButton_Click;
           
            UpdateButton.BackColor = Color.Red;
            UpdateButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UpdateButton.ForeColor = Color.White;
            UpdateButton.Location = new Point(14, 453);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(111, 41);
            UpdateButton.TabIndex = 14;
            UpdateButton.Text = "Update";
            UpdateButton.UseVisualStyleBackColor = false;
            UpdateButton.Click += UpdateButton_Click;
          
            DeleteButton.BackColor = Color.Red;
            DeleteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = Color.White;
            DeleteButton.Location = new Point(131, 453);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(111, 41);
            DeleteButton.TabIndex = 15;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
         
            AddNewButton.BackColor = Color.Red;
            AddNewButton.Font = new Font("Segoe UI", 24F);
            AddNewButton.ForeColor = Color.White;
            AddNewButton.Location = new Point(1032, 127);
            AddNewButton.Name = "AddNewButton";
            AddNewButton.Size = new Size(202, 102);
            AddNewButton.TabIndex = 16;
            AddNewButton.Text = "Add New Item";
            AddNewButton.UseVisualStyleBackColor = false;
            AddNewButton.Click += AddNewButton_Click;
          
            BackButton.BackColor = Color.Red;
            BackButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(1032, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(202, 102);
            BackButton.TabIndex = 17;
            BackButton.Text = "Back to Menu";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
           
            ProductLocationLabel.AutoSize = true;
            ProductLocationLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductLocationLabel.ForeColor = Color.White;
            ProductLocationLabel.Location = new Point(12, 417);
            ProductLocationLabel.Name = "ProductLocationLabel";
            ProductLocationLabel.Size = new Size(175, 30);
            ProductLocationLabel.TabIndex = 19;
            ProductLocationLabel.Text = "Product Location:";
           
            LocationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            LocationComboBox.FormattingEnabled = true;
            LocationComboBox.Items.AddRange(new object[] { "DVD", "Blue-Ray", "VHS", "HD-DVD", "Digital" });
            LocationComboBox.Location = new Point(220, 424);
            LocationComboBox.Name = "LocationComboBox";
            LocationComboBox.Size = new Size(121, 23);
            LocationComboBox.TabIndex = 18;
           
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1246, 618);
            Controls.Add(ProductLocationLabel);
            Controls.Add(LocationComboBox);
            Controls.Add(BackButton);
            Controls.Add(AddNewButton);
            Controls.Add(DeleteButton);
            Controls.Add(UpdateButton);
            Controls.Add(SelectItemButton);
            Controls.Add(ProductQuantityLabel);
            Controls.Add(QuantityTextBox);
            Controls.Add(ProductPriceLabel);
            Controls.Add(PriceTextBox);
            Controls.Add(ProductCategoryLabel);
            Controls.Add(CategoryComboBox);
            Controls.Add(ProductDescriptionLabel);
            Controls.Add(ProductDescriptionTextBox);
            Controls.Add(ProductNameLabel);
            Controls.Add(ProductNameTextBox);
            Controls.Add(ProductIDLabel);
            Controls.Add(ProductIDTextBox);
            Controls.Add(InventoryListView);
            Name = "InventoryManagementForm";
            Text = "InventoryManagementForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView InventoryListView;
        private ColumnHeader ProductID;
        private ColumnHeader NameColumn;
        private ColumnHeader Category;
        private ColumnHeader Price;
        private ColumnHeader Quantity;
        private TextBox ProductIDTextBox;
        private Label ProductIDLabel;
        private Label ProductNameLabel;
        private TextBox ProductNameTextBox;
        private Label ProductDescriptionLabel;
        private TextBox ProductDescriptionTextBox;
        private ComboBox CategoryComboBox;
        private Label ProductCategoryLabel;
        private Label ProductPriceLabel;
        private TextBox PriceTextBox;
        private Label ProductQuantityLabel;
        private TextBox QuantityTextBox;
        private Button SelectItemButton;
        private Button UpdateButton;
        private Button DeleteButton;
        private Button AddNewButton;
        private Button BackButton;
        private ColumnHeader columnHeader1;
        private ColumnHeader LocationID;
        private Label ProductLocationLabel;
        private ComboBox LocationComboBox;
    }
}