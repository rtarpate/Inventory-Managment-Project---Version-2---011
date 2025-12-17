namespace Inventory_Managment_Project___Version_2___001
{
    partial class StockManagementForm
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
            StockListView = new ListView();
            ProductID = new ColumnHeader();
            NameColumn = new ColumnHeader();
            CurrentStock = new ColumnHeader();
            UpdateButton = new Button();
            ProuctStockLabel = new Label();
            StockTextBox = new TextBox();
            SelectButton = new Button();
            ProductIDLabel = new Label();
            ProductIDTextBox = new TextBox();
            BackButton = new Button();
            SuspendLayout();
            
            StockListView.Columns.AddRange(new ColumnHeader[] { ProductID, NameColumn, CurrentStock });
            StockListView.FullRowSelect = true;
            StockListView.GridLines = true;
            StockListView.Location = new Point(12, 41);
            StockListView.Name = "StockListView";
            StockListView.Size = new Size(362, 137);
            StockListView.TabIndex = 1;
            StockListView.UseCompatibleStateImageBehavior = false;
            StockListView.View = View.Details;
            
            ProductID.Text = "ProductID";
            ProductID.Width = 70;
            
            NameColumn.Text = "Name";
            
            CurrentStock.Text = "Current Stock";
            
            UpdateButton.BackColor = Color.Red;
            UpdateButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UpdateButton.ForeColor = Color.White;
            UpdateButton.Location = new Point(29, 250);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(111, 41);
            UpdateButton.TabIndex = 26;
            UpdateButton.Text = "Update Stock";
            UpdateButton.UseVisualStyleBackColor = false;
            UpdateButton.Click += UpdateButton_Click;
           
            ProuctStockLabel.AutoSize = true;
            ProuctStockLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProuctStockLabel.ForeColor = Color.White;
            ProuctStockLabel.Location = new Point(27, 214);
            ProuctStockLabel.Name = "ProuctStockLabel";
            ProuctStockLabel.Size = new Size(133, 30);
            ProuctStockLabel.TabIndex = 17;
            ProuctStockLabel.Text = "Prouct Stock:";
         
            StockTextBox.Location = new Point(235, 221);
            StockTextBox.Name = "StockTextBox";
            StockTextBox.Size = new Size(118, 23);
            StockTextBox.TabIndex = 16;
    
            SelectButton.BackColor = Color.Red;
            SelectButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectButton.ForeColor = Color.White;
            SelectButton.Location = new Point(380, 41);
            SelectButton.Name = "SelectButton";
            SelectButton.Size = new Size(111, 41);
            SelectButton.TabIndex = 30;
            SelectButton.Text = "Select";
            SelectButton.UseVisualStyleBackColor = false;
            SelectButton.Click += SelectButton_Click;
         
            ProductIDLabel.AutoSize = true;
            ProductIDLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProductIDLabel.ForeColor = Color.White;
            ProductIDLabel.Location = new Point(27, 181);
            ProductIDLabel.Name = "ProductIDLabel";
            ProductIDLabel.Size = new Size(111, 30);
            ProductIDLabel.TabIndex = 29;
            ProductIDLabel.Text = "ProductID:";
          
            ProductIDTextBox.Location = new Point(235, 184);
            ProductIDTextBox.Name = "ProductIDTextBox";
            ProductIDTextBox.Size = new Size(118, 23);
            ProductIDTextBox.TabIndex = 28;
        
            BackButton.BackColor = Color.Red;
            BackButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(1041, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(202, 102);
            BackButton.TabIndex = 32;
            BackButton.Text = "Back to Menu";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1255, 607);
            Controls.Add(BackButton);
            Controls.Add(SelectButton);
            Controls.Add(ProductIDLabel);
            Controls.Add(ProductIDTextBox);
            Controls.Add(UpdateButton);
            Controls.Add(ProuctStockLabel);
            Controls.Add(StockTextBox);
            Controls.Add(StockListView);
            Name = "StockManagementForm";
            Text = "StockManagementForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView StockListView;
        private ColumnHeader ProductID;
        private ColumnHeader NameColumn;
        private ColumnHeader CurrentStock;
        private ColumnHeader Type;
        private Button UpdateButton;
        private Label ProductQuantityLabel;
        private TextBox QuantityTextBox;
        private Label ProductPriceLabel;
        private TextBox UnitPriceTextBox;
        private Label ProuctStockLabel;
        private TextBox StockTextBox;
        private Button SelectButton;
        private Label ProductIDLabel;
        private TextBox ProductIDTextBox;
        private Button BackButton;
    }
}