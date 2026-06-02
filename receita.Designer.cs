namespace p2_programação_e_BD_
{
    partial class receita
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(receita));
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.voltarReceita = new System.Windows.Forms.Button();
            this.label1paciente = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.labelreceita = new System.Windows.Forms.Label();
            this.guardarReceita = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(246, 108);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(351, 210);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // voltarReceita
            // 
            this.voltarReceita.BackColor = System.Drawing.Color.Transparent;
            this.voltarReceita.FlatAppearance.BorderColor = System.Drawing.Color.SeaShell;
            this.voltarReceita.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.voltarReceita.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_voltar_26;
            this.voltarReceita.Location = new System.Drawing.Point(1, 0);
            this.voltarReceita.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.voltarReceita.Name = "voltarReceita";
            this.voltarReceita.Size = new System.Drawing.Size(54, 42);
            this.voltarReceita.TabIndex = 1;
            this.voltarReceita.UseVisualStyleBackColor = false;
            this.voltarReceita.Click += new System.EventHandler(this.voltarReceita_Click);
            // 
            // label1paciente
            // 
            this.label1paciente.AutoSize = true;
            this.label1paciente.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1paciente.Location = new System.Drawing.Point(99, 48);
            this.label1paciente.Name = "label1paciente";
            this.label1paciente.Size = new System.Drawing.Size(89, 25);
            this.label1paciente.TabIndex = 2;
            this.label1paciente.Text = "Paciente:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(246, 52);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(356, 22);
            this.textBox1.TabIndex = 3;
            // 
            // labelreceita
            // 
            this.labelreceita.AutoSize = true;
            this.labelreceita.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelreceita.Location = new System.Drawing.Point(105, 117);
            this.labelreceita.Name = "labelreceita";
            this.labelreceita.Size = new System.Drawing.Size(79, 25);
            this.labelreceita.TabIndex = 6;
            this.labelreceita.Text = "Receita:";
            // 
            // guardarReceita
            // 
            this.guardarReceita.BackColor = System.Drawing.Color.SeaShell;
            this.guardarReceita.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guardarReceita.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guardarReceita.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_documento_67;
            this.guardarReceita.Location = new System.Drawing.Point(684, 346);
            this.guardarReceita.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guardarReceita.Name = "guardarReceita";
            this.guardarReceita.Size = new System.Drawing.Size(109, 74);
            this.guardarReceita.TabIndex = 24;
            this.guardarReceita.UseVisualStyleBackColor = false;
            // 
            // receita
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(830, 430);
            this.Controls.Add(this.guardarReceita);
            this.Controls.Add(this.labelreceita);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1paciente);
            this.Controls.Add(this.voltarReceita);
            this.Controls.Add(this.richTextBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "receita";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receita";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.receita_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button voltarReceita;
        private System.Windows.Forms.Label label1paciente;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label labelreceita;
        private System.Windows.Forms.Button guardarReceita;
    }
}