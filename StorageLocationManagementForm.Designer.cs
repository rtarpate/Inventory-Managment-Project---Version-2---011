namespace Inventory_Managment_Project___Version_2___001
{
    partial class StorageLocationManagementForm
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
            BackButton = new Button();
            AddButton = new Button();
            SelectButton = new Button();
            LocationIDLabel = new Label();
            LocationIDTextBox = new TextBox();
            DeleteButton = new Button();
            UpdateButton = new Button();
            LocationTypeLabel = new Label();
            TypeComboBox = new ComboBox();
            AddressLabel = new Label();
            AddressTextBox = new TextBox();
            LocationNameLabel = new Label();
            LocationNameTextBox = new TextBox();
            LocationListView = new ListView();
            LocationID = new ColumnHeader();
            NameColumn = new ColumnHeader();
            Address = new ColumnHeader();
            Type = new ColumnHeader();
            SuspendLayout();
            
            BackButton.BackColor = Color.Red;
            BackButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(1041, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(202, 102);
            BackButton.TabIndex = 46;
            BackButton.Text = "Back to Menu";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
            
            AddButton.BackColor = Color.Red;
            AddButton.Font = new Font("Segoe UI", 24F);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(1041, 127);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(202, 102);
            AddButton.TabIndex = 45;
            AddButton.Text = "Add New Location";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            
            SelectButton.BackColor = Color.Red;
            SelectButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectButton.ForeColor = Color.White;
            SelectButton.Location = new Point(383, 83);
            SelectButton.Name = "SelectButton";
            SelectButton.Size = new Size(111, 41);
            SelectButton.TabIndex = 44;
            SelectButton.Text = "Select";
            SelectButton.UseVisualStyleBackColor = false;
            SelectButton.Click += SelectButton_Click;
            
            LocationIDLabel.AutoSize = true;
            LocationIDLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LocationIDLabel.ForeColor = Color.White;
            LocationIDLabel.Location = new Point(11, 181);
            LocationIDLabel.Name = "LocationIDLabel";
            LocationIDLabel.Size = new Size(118, 30);
            LocationIDLabel.TabIndex = 43;
            LocationIDLabel.Text = "LocationID:";
             
            LocationIDTextBox.Location = new Point(219, 188);
            LocationIDTextBox.Name = "LocationIDTextBox";
            LocationIDTextBox.Size = new Size(118, 23);
            LocationIDTextBox.TabIndex = 42;
            
            DeleteButton.BackColor = Color.Red;
            DeleteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = Color.White;
            DeleteButton.Location = new Point(130, 328);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(111, 41);
            DeleteButton.TabIndex = 41;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            
            UpdateButton.BackColor = Color.Red;
            UpdateButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UpdateButton.ForeColor = Color.White;
            UpdateButton.Location = new Point(13, 328);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(111, 41);
            UpdateButton.TabIndex = 40;
            UpdateButton.Text = "Update";
            UpdateButton.UseVisualStyleBackColor = false;
            UpdateButton.Click += UpdateButton_Click;
            
            LocationTypeLabel.AutoSize = true;
            LocationTypeLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LocationTypeLabel.ForeColor = Color.White;
            LocationTypeLabel.Location = new Point(11, 292);
            LocationTypeLabel.Name = "LocationTypeLabel";
            LocationTypeLabel.Size = new Size(146, 30);
            LocationTypeLabel.TabIndex = 39;
            LocationTypeLabel.Text = "Location Type:";
            
            TypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TypeComboBox.FormattingEnabled = true;
            TypeComboBox.Items.AddRange(new object[] { "Warehouse", "Store", "Office", "Storage", "Other" });
            TypeComboBox.Location = new Point(219, 299);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(121, 23);
            TypeComboBox.TabIndex = 38;
            
            AddressLabel.AutoSize = true;
            AddressLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddressLabel.ForeColor = Color.White;
            AddressLabel.Location = new Point(11, 254);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(92, 30);
            AddressLabel.TabIndex = 37;
            AddressLabel.Text = "Address:";
            
            AddressTextBox.Location = new Point(219, 261);
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(118, 23);
            AddressTextBox.TabIndex = 36;
            
            LocationNameLabel.AutoSize = true;
            LocationNameLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LocationNameLabel.ForeColor = Color.White;
            LocationNameLabel.Location = new Point(11, 214);
            LocationNameLabel.Name = "LocationNameLabel";
            LocationNameLabel.Size = new Size(159, 30);
            LocationNameLabel.TabIndex = 35;
            LocationNameLabel.Text = "Location Name:";
             
            LocationNameTextBox.Location = new Point(219, 221);
            LocationNameTextBox.Name = "LocationNameTextBox";
            LocationNameTextBox.Size = new Size(118, 23);
            LocationNameTextBox.TabIndex = 34;
            
            LocationListView.Columns.AddRange(new ColumnHeader[] { LocationID, NameColumn, Address, Type });
            LocationListView.FullRowSelect = true;
            LocationListView.GridLines = true;
            LocationListView.Location = new Point(12, 41);
            LocationListView.Name = "LocationListView";
            LocationListView.Size = new Size(362, 137);
            LocationListView.TabIndex = 33;
            LocationListView.UseCompatibleStateImageBehavior = false;
            LocationListView.View = View.Details;
            
            LocationID.Text = "LocationID";
            LocationID.Width = 70;
             
            NameColumn.Text = "Name";
            
            Address.Text = "Address";
            
            Type.Text = "Type";
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1253, 625);
            Controls.Add(BackButton);
            Controls.Add(AddButton);
            Controls.Add(SelectButton);
            Controls.Add(LocationIDLabel);
            Controls.Add(LocationIDTextBox);
            Controls.Add(DeleteButton);
            Controls.Add(UpdateButton);
            Controls.Add(LocationTypeLabel);
            Controls.Add(TypeComboBox);
            Controls.Add(AddressLabel);
            Controls.Add(AddressTextBox);
            Controls.Add(LocationNameLabel);
            Controls.Add(LocationNameTextBox);
            Controls.Add(LocationListView);
            Name = "StorageLocationManagementForm";
            Text = "StorageLocationManagementForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BackButton;
        private Button AddButton;
        private Button SelectButton;
        private Label LocationIDLabel;
        private TextBox LocationIDTextBox;
        private Button DeleteButton;
        private Button UpdateButton;
        private Label LocationTypeLabel;
        private ComboBox TypeComboBox;
        private Label AddressLabel;
        private TextBox AddressTextBox;
        private Label LocationNameLabel;
        private TextBox LocationNameTextBox;
        private ListView LocationListView;
        private ColumnHeader LocationID;
        private ColumnHeader NameColumn;
        private ColumnHeader Address;
        private ColumnHeader Type;
    }
}