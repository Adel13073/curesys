
namespace p2_programação_e_BD_
{
    partial class login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            this.textBox1UserName = new System.Windows.Forms.TextBox();
            this.textBox2Password = new System.Windows.Forms.TextBox();
            this.label1UserName = new System.Windows.Forms.Label();
            this.label2Password = new System.Windows.Forms.Label();
            this.button1Login = new System.Windows.Forms.Button();
            this.button2Sair = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.labelUsernameError = new System.Windows.Forms.Label();
            this.labelPasswordError = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBoxlogin = new System.Windows.Forms.GroupBox();
            this.SuspendLayout();
            // 
            // textBox1UserName
            // 
            this.textBox1UserName.Location = new System.Drawing.Point(431, 211);
            this.textBox1UserName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1UserName.Name = "textBox1UserName";
            this.textBox1UserName.Size = new System.Drawing.Size(407, 22);
            this.textBox1UserName.TabIndex = 0;
            // 
            // textBox2Password
            // 
            this.textBox2Password.Location = new System.Drawing.Point(431, 300);
            this.textBox2Password.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2Password.Name = "textBox2Password";
            this.textBox2Password.Size = new System.Drawing.Size(407, 22);
            this.textBox2Password.TabIndex = 1;
            this.textBox2Password.TextChanged += new System.EventHandler(this.textBox2Password_TextChanged);
            // 
            // label1UserName
            // 
            this.label1UserName.AutoSize = true;
            this.label1UserName.BackColor = System.Drawing.Color.Transparent;
            this.label1UserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1UserName.Location = new System.Drawing.Point(428, 178);
            this.label1UserName.Name = "label1UserName";
            this.label1UserName.Size = new System.Drawing.Size(80, 18);
            this.label1UserName.TabIndex = 2;
            this.label1UserName.Text = "UserName";
            this.label1UserName.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2Password
            // 
            this.label2Password.AutoSize = true;
            this.label2Password.BackColor = System.Drawing.Color.Transparent;
            this.label2Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2Password.Location = new System.Drawing.Point(428, 270);
            this.label2Password.Name = "label2Password";
            this.label2Password.Size = new System.Drawing.Size(75, 18);
            this.label2Password.TabIndex = 3;
            this.label2Password.Text = "Password";
            this.label2Password.Click += new System.EventHandler(this.label2_Click);
            // 
            // button1Login
            // 
            this.button1Login.BackColor = System.Drawing.Color.SeaShell;
            this.button1Login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1Login.Location = new System.Drawing.Point(431, 374);
            this.button1Login.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1Login.Name = "button1Login";
            this.button1Login.Size = new System.Drawing.Size(147, 38);
            this.button1Login.TabIndex = 4;
            this.button1Login.Text = "Login";
            this.button1Login.UseVisualStyleBackColor = false;
            this.button1Login.Click += new System.EventHandler(this.button1Entrar_Click);
            // 
            // button2Sair
            // 
            this.button2Sair.BackColor = System.Drawing.Color.White;
            this.button2Sair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2Sair.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button2Sair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button2Sair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2Sair.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2Sair.Location = new System.Drawing.Point(901, 2);
            this.button2Sair.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2Sair.Name = "button2Sair";
            this.button2Sair.Size = new System.Drawing.Size(49, 38);
            this.button2Sair.TabIndex = 5;
            this.button2Sair.Text = "X";
            this.button2Sair.UseVisualStyleBackColor = false;
            this.button2Sair.Click += new System.EventHandler(this.button2Sair_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(395, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 32);
            this.label1.TabIndex = 7;
            this.label1.Text = "Login Account";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(722, 326);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(111, 19);
            this.checkBox1.TabIndex = 8;
            this.checkBox1.Text = "Show Password";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // labelUsernameError
            // 
            this.labelUsernameError.AutoSize = true;
            this.labelUsernameError.ForeColor = System.Drawing.Color.Red;
            this.labelUsernameError.Location = new System.Drawing.Point(428, 246);
            this.labelUsernameError.Name = "labelUsernameError";
            this.labelUsernameError.Size = new System.Drawing.Size(0, 16);
            this.labelUsernameError.TabIndex = 9;
            // 
            // labelPasswordError
            // 
            this.labelPasswordError.AutoSize = true;
            this.labelPasswordError.ForeColor = System.Drawing.Color.Red;
            this.labelPasswordError.Location = new System.Drawing.Point(428, 328);
            this.labelPasswordError.Name = "labelPasswordError";
            this.labelPasswordError.Size = new System.Drawing.Size(0, 16);
            this.labelPasswordError.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaShell;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_horizontal_line_24;
            this.button1.Location = new System.Drawing.Point(846, 2);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(49, 38);
            this.button1.TabIndex = 11;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBoxlogin
            // 
            this.groupBoxlogin.BackColor = System.Drawing.Color.SeaShell;
            this.groupBoxlogin.BackgroundImage = global::p2_programação_e_BD_.Properties.Resources.Capturar;
            this.groupBoxlogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBoxlogin.Location = new System.Drawing.Point(1, -18);
            this.groupBoxlogin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxlogin.Name = "groupBoxlogin";
            this.groupBoxlogin.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxlogin.Size = new System.Drawing.Size(388, 578);
            this.groupBoxlogin.TabIndex = 6;
            this.groupBoxlogin.TabStop = false;
            this.groupBoxlogin.Enter += new System.EventHandler(this.groupBoxlogin_Enter);
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(952, 526);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelPasswordError);
            this.Controls.Add(this.labelUsernameError);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2Sair);
            this.Controls.Add(this.groupBoxlogin);
            this.Controls.Add(this.textBox1UserName);
            this.Controls.Add(this.button1Login);
            this.Controls.Add(this.textBox2Password);
            this.Controls.Add(this.label1UserName);
            this.Controls.Add(this.label2Password);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CureSys";
            this.Load += new System.EventHandler(this.login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1UserName;
        private System.Windows.Forms.TextBox textBox2Password;
        private System.Windows.Forms.Label label1UserName;
        private System.Windows.Forms.Label label2Password;
        private System.Windows.Forms.Button button1Login;
        private System.Windows.Forms.Button button2Sair;
        private System.Windows.Forms.GroupBox groupBoxlogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label labelUsernameError;
        private System.Windows.Forms.Label labelPasswordError;
        private System.Windows.Forms.Button button1;
    }
}