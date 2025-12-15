namespace Test
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            pictureBox1 = new PictureBox();
            username = new TextBox();
            password = new TextBox();
            message = new Label();
            orgCode = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.Location = new Point(424, 463);
            button1.Name = "button1";
            button1.Size = new Size(82, 32);
            button1.TabIndex = 4;
            button1.Text = "Connect";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.ImageLocation = "C:\\Users\\Ram\\Desktop\\test\\Test\\logo.png";
            pictureBox1.Location = new Point(336, 116);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(283, 145);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // username
            // 
            username.AccessibleDescription = "Please enter your username";
            username.AccessibleName = "Username";
            username.AccessibleRole = AccessibleRole.None;
            username.Anchor = AnchorStyles.None;
            username.BackColor = Color.White;
            username.CharacterCasing = CharacterCasing.Lower;
            username.Cursor = Cursors.IBeam;
            username.Font = new Font("Segoe UI", 12F);
            username.Location = new Point(377, 337);
            username.Name = "username";
            username.PlaceholderText = "  Enter Username";
            username.Size = new Size(191, 29);
            username.TabIndex = 2;
            username.Tag = "";
            username.TextChanged += username_TextChanged;
            // 
            // password
            // 
            password.AccessibleDescription = "Please enter your password";
            password.AccessibleName = "Password";
            password.AccessibleRole = AccessibleRole.None;
            password.Anchor = AnchorStyles.None;
            password.BackColor = Color.White;
            password.CharacterCasing = CharacterCasing.Lower;
            password.Cursor = Cursors.IBeam;
            password.Font = new Font("Segoe UI", 12F);
            password.Location = new Point(377, 384);
            password.Name = "password";
            password.PasswordChar = '*';
            password.PlaceholderText = "  Enter Password";
            password.Size = new Size(191, 29);
            password.TabIndex = 3;
            password.Tag = "";
            password.TextChanged += password_TextChanged;
            // 
            // message
            // 
            message.Anchor = AnchorStyles.None;
            message.AutoSize = true;
            message.BackColor = Color.White;
            message.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            message.ForeColor = Color.Red;
            message.Location = new Point(377, 431);
            message.Name = "message";
            message.Size = new Size(0, 21);
            message.TabIndex = 4;
            message.Click += label1_Click;
            // 
            // orgCode
            // 
            orgCode.AccessibleDescription = "Please enter your organization code";
            orgCode.AccessibleName = "Organization";
            orgCode.AccessibleRole = AccessibleRole.None;
            orgCode.Anchor = AnchorStyles.None;
            orgCode.BackColor = Color.White;
            orgCode.CharacterCasing = CharacterCasing.Lower;
            orgCode.Cursor = Cursors.IBeam;
            orgCode.Font = new Font("Segoe UI", 12F);
            orgCode.Location = new Point(377, 290);
            orgCode.Name = "orgCode";
            orgCode.PlaceholderText = "  Enter Organization Code";
            orgCode.Size = new Size(191, 29);
            orgCode.TabIndex = 1;
            orgCode.Tag = "";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(963, 554);
            Controls.Add(orgCode);
            Controls.Add(message);
            Controls.Add(password);
            Controls.Add(username);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Name = "LoginForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private PictureBox pictureBox1;
        private TextBox username;
        private TextBox password;
        private Label message;
        private TextBox orgCode;
    }
}
