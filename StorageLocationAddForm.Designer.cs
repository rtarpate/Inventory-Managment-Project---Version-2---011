namespace Inventory_Managment_Project___Version_2___001
{
    partial class StorageLocationAddForm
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
            CancelButton = new Button();
            AddButton = new Button();
            LocationTypeLabel = new Label();
            TypeComboBox = new ComboBox();
            AddressLabel = new Label();
            AddressTextBox = new TextBox();
            LocationNameLabel = new Label();
            NameTextBox = new TextBox();
            BackButton = new Button();
            SuspendLayout();
            
            CancelButton.BackColor = Color.Red;
            CancelButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CancelButton.ForeColor = Color.White;
            CancelButton.Location = new Point(131, 140);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(111, 41);
            CancelButton.TabIndex = 49;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
            
            AddButton.BackColor = Color.Red;
            AddButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(14, 140);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(111, 41);
            AddButton.TabIndex = 48;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            
            LocationTypeLabel.AutoSize = true;
            LocationTypeLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LocationTypeLabel.ForeColor = Color.White;
            LocationTypeLabel.Location = new Point(12, 104);
            LocationTypeLabel.Name = "LocationTypeLabel";
            LocationTypeLabel.Size = new Size(146, 30);
            LocationTypeLabel.TabIndex = 47;
            LocationTypeLabel.Text = "Location Type:";
            
            TypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TypeComboBox.FormattingEnabled = true;
            TypeComboBox.Items.AddRange(new object[] { "Warehouse", "Store", "Office", "Storage", "Other" });
            TypeComboBox.Location = new Point(220, 111);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(121, 23);
            TypeComboBox.TabIndex = 46;
           
            AddressLabel.AutoSize = true;
            AddressLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddressLabel.ForeColor = Color.White;
            AddressLabel.Location = new Point(12, 66);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(92, 30);
            AddressLabel.TabIndex = 45;
            AddressLabel.Text = "Address:";
            
            AddressTextBox.Location = new Point(220, 73);
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(118, 23);
            AddressTextBox.TabIndex = 44;
           
            LocationNameLabel.AutoSize = true;
            LocationNameLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LocationNameLabel.ForeColor = Color.White;
            LocationNameLabel.Location = new Point(12, 26);
            LocationNameLabel.Name = "LocationNameLabel";
            LocationNameLabel.Size = new Size(159, 30);
            LocationNameLabel.TabIndex = 43;
            LocationNameLabel.Text = "Location Name:";
            
            NameTextBox.Location = new Point(220, 33);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(118, 23);
            NameTextBox.TabIndex = 42;
            
            BackButton.BackColor = Color.Red;
            BackButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(586, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(202, 102);
            BackButton.TabIndex = 50;
            BackButton.Text = "Back to Menu";
            BackButton.UseVisualStyleBackColor = false;
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(BackButton);
            Controls.Add(CancelButton);
            Controls.Add(AddButton);
            Controls.Add(LocationTypeLabel);
            Controls.Add(TypeComboBox);
            Controls.Add(AddressLabel);
            Controls.Add(AddressTextBox);
            Controls.Add(LocationNameLabel);
            Controls.Add(NameTextBox);
            Name = "StorageLocationAddForm";
            Text = "StorageLocationAddForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CancelButton;
        private Button AddButton;
        private Label LocationTypeLabel;
        private ComboBox TypeComboBox;
        private Label AddressLabel;
        private TextBox AddressTextBox;
        private Label LocationNameLabel;
        private TextBox NameTextBox;
        private Button BackButton;
    }
}