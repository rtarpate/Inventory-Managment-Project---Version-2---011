namespace Inventory_Managment_Project___Version_2___001
{
    partial class LoginForm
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
            UsernameLabel = new Label();
            PasswordLabel = new Label();
            ErrorLabel = new Label();
            UsernameTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            LoginButton = new Button();
            ExitQuitButton = new Button();
            SuspendLayout();
           
            UsernameLabel.AutoSize = true;
            UsernameLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsernameLabel.ForeColor = Color.White;
            UsernameLabel.Location = new Point(12, 29);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(175, 47);
            UsernameLabel.TabIndex = 0;
            UsernameLabel.Text = "Username";
           
            PasswordLabel.AutoSize = true;
            PasswordLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordLabel.ForeColor = Color.White;
            PasswordLabel.Location = new Point(12, 105);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(166, 47);
            PasswordLabel.TabIndex = 1;
            PasswordLabel.Text = "Password";
           
            ErrorLabel.AutoSize = true;
            ErrorLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ErrorLabel.ForeColor = Color.Red;
            ErrorLabel.Location = new Point(21, 174);
            ErrorLabel.Name = "ErrorLabel";
            ErrorLabel.Size = new Size(0, 47);
            ErrorLabel.TabIndex = 2;
           
            UsernameTextBox.Location = new Point(193, 52);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(224, 23);
            UsernameTextBox.TabIndex = 3;
            
            PasswordTextBox.Location = new Point(193, 118);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(224, 23);
            PasswordTextBox.TabIndex = 4;
          
            LoginButton.BackColor = Color.Red;
            LoginButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LoginButton.ForeColor = Color.White;
            LoginButton.Location = new Point(12, 429);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(175, 88);
            LoginButton.TabIndex = 5;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = false;
            LoginButton.Click += LoginButton_Click;
           
            ExitQuitButton.BackColor = Color.Red;
            ExitQuitButton.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExitQuitButton.ForeColor = Color.White;
            ExitQuitButton.Location = new Point(797, 429);
            ExitQuitButton.Name = "ExitQuitButton";
            ExitQuitButton.Size = new Size(175, 88);
            ExitQuitButton.TabIndex = 6;
            ExitQuitButton.Text = "Exit/Quit";
            ExitQuitButton.UseVisualStyleBackColor = false;
            ExitQuitButton.Click += ExitQuitButton_Click;
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(984, 538);
            Controls.Add(ExitQuitButton);
            Controls.Add(LoginButton);
            Controls.Add(PasswordTextBox);
            Controls.Add(UsernameTextBox);
            Controls.Add(ErrorLabel);
            Controls.Add(PasswordLabel);
            Controls.Add(UsernameLabel);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UsernameLabel;
        private Label PasswordLabel;
        private Label ErrorLabel;
        private TextBox UsernameTextBox;
        private TextBox PasswordTextBox;
        private Button LoginButton;
        private Button ExitQuitButton;
    }
}