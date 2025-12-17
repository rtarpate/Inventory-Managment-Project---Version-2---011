namespace Inventory_Managment_Project___Version_2___001
{
    partial class InventoryAddItemForm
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
            ProductQuantityLabel = new Label();
            QuantityTextBox = new TextBox();
            ProductPriceLabel = new Label();
            PriceTextBox = new TextBox();
            ProductCategoryLabel = new Label();
            CategoryComboBox = new ComboBox();
            ProductDescriptionLabel = new Label();
            DescriptionTextBox = new TextBox();
            ProductNameLabel = new Label();
            NameTextBox = new TextBox();
            ProductSKULabel = new Label();
            SKUTextBox = new TextBox();
            AddButton = new Button();
            CancelButton = new Button();
            ProductLocationLabel = new Label();
            LocationComboBox = new ComboBox();
            BackButton = new Button();
            SuspendLayout();
          
            ProductQuantityLabel.AutoSize = true;
            ProductQuantityLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductQuantityLabel.ForeColor = Color.White;
            ProductQuantityLabel.Location = new Point(15, 231);
            ProductQuantityLabel.Name = "ProductQuantityLabel";
            ProductQuantityLabel.Size = new Size(176, 30);
            ProductQuantityLabel.TabIndex = 22;
            ProductQuantityLabel.Text = "Product Quantity:";
           
            QuantityTextBox.Location = new Point(220, 238);
            QuantityTextBox.Name = "QuantityTextBox";
            QuantityTextBox.Size = new Size(118, 23);
            QuantityTextBox.TabIndex = 21;
           
            ProductPriceLabel.AutoSize = true;
            ProductPriceLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductPriceLabel.ForeColor = Color.White;
            ProductPriceLabel.Location = new Point(12, 190);
            ProductPriceLabel.Name = "ProductPriceLabel";
            ProductPriceLabel.Size = new Size(141, 30);
            ProductPriceLabel.TabIndex = 20;
            ProductPriceLabel.Text = "Product Price:";
           
            PriceTextBox.Location = new Point(220, 190);
            PriceTextBox.Name = "PriceTextBox";
            PriceTextBox.Size = new Size(118, 23);
            PriceTextBox.TabIndex = 19;
           
            ProductCategoryLabel.AutoSize = true;
            ProductCategoryLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductCategoryLabel.ForeColor = Color.White;
            ProductCategoryLabel.Location = new Point(12, 141);
            ProductCategoryLabel.Name = "ProductCategoryLabel";
            ProductCategoryLabel.Size = new Size(179, 30);
            ProductCategoryLabel.TabIndex = 18;
            ProductCategoryLabel.Text = "Product Category:";
            
            CategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Items.AddRange(new object[] { "DVD", "Blue-Ray", "VHS", "HD-DVD", "Digital" });
            CategoryComboBox.Location = new Point(220, 148);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(121, 23);
            CategoryComboBox.TabIndex = 17;
            
            ProductDescriptionLabel.AutoSize = true;
            ProductDescriptionLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductDescriptionLabel.ForeColor = Color.White;
            ProductDescriptionLabel.Location = new Point(12, 97);
            ProductDescriptionLabel.Name = "ProductDescriptionLabel";
            ProductDescriptionLabel.Size = new Size(201, 30);
            ProductDescriptionLabel.TabIndex = 16;
            ProductDescriptionLabel.Text = "Product Description:";
             
            DescriptionTextBox.Location = new Point(220, 104);
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(118, 23);
            DescriptionTextBox.TabIndex = 15;
           
            ProductNameLabel.AutoSize = true;
            ProductNameLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductNameLabel.ForeColor = Color.White;
            ProductNameLabel.Location = new Point(12, 52);
            ProductNameLabel.Name = "ProductNameLabel";
            ProductNameLabel.Size = new Size(152, 30);
            ProductNameLabel.TabIndex = 14;
            ProductNameLabel.Text = "Product Name:";
           
            NameTextBox.Location = new Point(220, 59);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(118, 23);
            NameTextBox.TabIndex = 13;
           
            ProductSKULabel.AutoSize = true;
            ProductSKULabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductSKULabel.ForeColor = Color.White;
            ProductSKULabel.Location = new Point(12, 9);
            ProductSKULabel.Name = "ProductSKULabel";
            ProductSKULabel.Size = new Size(133, 30);
            ProductSKULabel.TabIndex = 24;
            ProductSKULabel.Text = "Product SKU:";
           
            SKUTextBox.Location = new Point(220, 16);
            SKUTextBox.Name = "SKUTextBox";
            SKUTextBox.Size = new Size(118, 23);
            SKUTextBox.TabIndex = 23;
            
            AddButton.BackColor = Color.Red;
            AddButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(9, 325);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(128, 41);
            AddButton.TabIndex = 25;
            AddButton.Text = "Add Item";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
           
            CancelButton.BackColor = Color.Red;
            CancelButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CancelButton.ForeColor = Color.White;
            CancelButton.Location = new Point(143, 325);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(128, 41);
            CancelButton.TabIndex = 26;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
           
            ProductLocationLabel.AutoSize = true;
            ProductLocationLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductLocationLabel.ForeColor = Color.White;
            ProductLocationLabel.Location = new Point(12, 271);
            ProductLocationLabel.Name = "ProductLocationLabel";
            ProductLocationLabel.Size = new Size(175, 30);
            ProductLocationLabel.TabIndex = 28;
            ProductLocationLabel.Text = "Product Location:";
            
            LocationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            LocationComboBox.FormattingEnabled = true;
            LocationComboBox.Items.AddRange(new object[] { "DVD", "Blue-Ray", "VHS", "HD-DVD", "Digital" });
            LocationComboBox.Location = new Point(220, 278);
            LocationComboBox.Name = "LocationComboBox";
            LocationComboBox.Size = new Size(121, 23);
            LocationComboBox.TabIndex = 27;
          
            BackButton.BackColor = Color.Red;
            BackButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(586, 16);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(202, 102);
            BackButton.TabIndex = 29;
            BackButton.Text = "Back to Inventory";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
           
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(BackButton);
            Controls.Add(ProductLocationLabel);
            Controls.Add(LocationComboBox);
            Controls.Add(CancelButton);
            Controls.Add(AddButton);
            Controls.Add(ProductSKULabel);
            Controls.Add(SKUTextBox);
            Controls.Add(ProductQuantityLabel);
            Controls.Add(QuantityTextBox);
            Controls.Add(ProductPriceLabel);
            Controls.Add(PriceTextBox);
            Controls.Add(ProductCategoryLabel);
            Controls.Add(CategoryComboBox);
            Controls.Add(ProductDescriptionLabel);
            Controls.Add(DescriptionTextBox);
            Controls.Add(ProductNameLabel);
            Controls.Add(NameTextBox);
            Name = "InventoryAddItemForm";
            Text = "InventoryAddItemForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ProductQuantityLabel;
        private TextBox QuantityTextBox;
        private Label ProductPriceLabel;
        private TextBox PriceTextBox;
        private Label ProductCategoryLabel;
        private ComboBox CategoryComboBox;
        private Label ProductDescriptionLabel;
        private TextBox DescriptionTextBox;
        private Label ProductNameLabel;
        private TextBox NameTextBox;
        private Label ProductSKULabel;
        private TextBox SKUTextBox;
        private Button AddButton;
        private Button CancelButton;
        private Label ProductLocationLabel;
        private ComboBox LocationComboBox;
        private Button BackButton;
    }
}