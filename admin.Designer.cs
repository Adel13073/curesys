namespace p2_programação_e_BD_
{
    partial class admin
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonPaciente = new System.Windows.Forms.Button();
            this.buttonMedico = new System.Windows.Forms.Button();
            this.button2Sair = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button1Minimizar = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SeaShell;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.buttonPaciente);
            this.panel2.Controls.Add(this.buttonMedico);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 51);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(319, 432);
            this.panel2.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(92, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 19);
            this.label2.TabIndex = 5;
            this.label2.Text = "CureSysAdmin";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(92, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Administrador";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::p2_programação_e_BD_.Properties.Resources.OIP__1_;
            this.pictureBox1.Location = new System.Drawing.Point(104, 54);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(89, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.SeaShell;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PeachPuff;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(74, 389);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(145, 34);
            this.button1.TabIndex = 5;
            this.button1.Text = "Login Out";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonPaciente
            // 
            this.buttonPaciente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonPaciente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPaciente.Location = new System.Drawing.Point(10, 290);
            this.buttonPaciente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonPaciente.Name = "buttonPaciente";
            this.buttonPaciente.Size = new System.Drawing.Size(278, 34);
            this.buttonPaciente.TabIndex = 4;
            this.buttonPaciente.Text = "Paciente";
            this.buttonPaciente.UseVisualStyleBackColor = true;
            this.buttonPaciente.Click += new System.EventHandler(this.buttonPaciente_Click);
            // 
            // buttonMedico
            // 
            this.buttonMedico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMedico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMedico.Location = new System.Drawing.Point(10, 237);
            this.buttonMedico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonMedico.Name = "buttonMedico";
            this.buttonMedico.Size = new System.Drawing.Size(278, 34);
            this.buttonMedico.TabIndex = 3;
            this.buttonMedico.Text = "Médico";
            this.buttonMedico.UseVisualStyleBackColor = true;
            this.buttonMedico.Click += new System.EventHandler(this.buttonMedico_Click);
            // 
            // button2Sair
            // 
            this.button2Sair.BackColor = System.Drawing.Color.Transparent;
            this.button2Sair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2Sair.FlatAppearance.BorderColor = System.Drawing.Color.SeaShell;
            this.button2Sair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button2Sair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2Sair.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2Sair.Location = new System.Drawing.Point(900, 9);
            this.button2Sair.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2Sair.Name = "button2Sair";
            this.button2Sair.Size = new System.Drawing.Size(49, 38);
            this.button2Sair.TabIndex = 6;
            this.button2Sair.Text = "X";
            this.button2Sair.UseVisualStyleBackColor = false;
            this.button2Sair.Click += new System.EventHandler(this.button2Sair_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SeaShell;
            this.panel1.Controls.Add(this.button1Minimizar);
            this.panel1.Controls.Add(this.button2Sair);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(959, 51);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::p2_programação_e_BD_.Properties.Resources.melhore_a_imagem_carregada_pelo_usuário__1_;
            this.pictureBox2.Location = new System.Drawing.Point(316, 51);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(644, 432);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // button1Minimizar
            // 
            this.button1Minimizar.BackColor = System.Drawing.Color.Transparent;
            this.button1Minimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1Minimizar.FlatAppearance.BorderColor = System.Drawing.Color.SeaShell;
            this.button1Minimizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaShell;
            this.button1Minimizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1Minimizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1Minimizar.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_horizontal_line_24;
            this.button1Minimizar.Location = new System.Drawing.Point(856, 9);
            this.button1Minimizar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1Minimizar.Name = "button1Minimizar";
            this.button1Minimizar.Size = new System.Drawing.Size(49, 38);
            this.button1Minimizar.TabIndex = 12;
            this.button1Minimizar.UseVisualStyleBackColor = false;
            this.button1Minimizar.Click += new System.EventHandler(this.button1Minimizar_Click);
            // 
            // admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 483);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "admin";
            this.Load += new System.EventHandler(this.admin_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button2Sair;
        private System.Windows.Forms.Button buttonMedico;
        private System.Windows.Forms.Button buttonPaciente;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1Minimizar;
    }
}