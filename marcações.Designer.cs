namespace p2_programação_e_BD_
{
    partial class marcações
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(marcações));
            this.voltarMarcações = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NdoBIMarcação = new System.Windows.Forms.TextBox();
            this.dateTimePickerdatamarcação = new System.Windows.Forms.DateTimePicker();
            this.checkBoxAtivo = new System.Windows.Forms.CheckBox();
            this.guardarCons = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // voltarMarcações
            // 
            this.voltarMarcações.BackColor = System.Drawing.Color.Transparent;
            this.voltarMarcações.Cursor = System.Windows.Forms.Cursors.Hand;
            this.voltarMarcações.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.voltarMarcações.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.voltarMarcações.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_voltar_26;
            this.voltarMarcações.Location = new System.Drawing.Point(11, 10);
            this.voltarMarcações.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.voltarMarcações.Name = "voltarMarcações";
            this.voltarMarcações.Size = new System.Drawing.Size(54, 42);
            this.voltarMarcações.TabIndex = 2;
            this.voltarMarcações.UseVisualStyleBackColor = false;
            this.voltarMarcações.Click += new System.EventHandler(this.voltarReceita_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(82, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nº do BI";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(483, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Data da Marcação";
            // 
            // NdoBIMarcação
            // 
            this.NdoBIMarcação.Location = new System.Drawing.Point(86, 131);
            this.NdoBIMarcação.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NdoBIMarcação.Name = "NdoBIMarcação";
            this.NdoBIMarcação.Size = new System.Drawing.Size(236, 22);
            this.NdoBIMarcação.TabIndex = 6;
            // 
            // dateTimePickerdatamarcação
            // 
            this.dateTimePickerdatamarcação.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dateTimePickerdatamarcação.Location = new System.Drawing.Point(487, 130);
            this.dateTimePickerdatamarcação.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePickerdatamarcação.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.dateTimePickerdatamarcação.MinDate = new System.DateTime(2025, 5, 22, 0, 0, 0, 0);
            this.dateTimePickerdatamarcação.Name = "dateTimePickerdatamarcação";
            this.dateTimePickerdatamarcação.ShowUpDown = true;
            this.dateTimePickerdatamarcação.Size = new System.Drawing.Size(222, 22);
            this.dateTimePickerdatamarcação.TabIndex = 9;
            // 
            // checkBoxAtivo
            // 
            this.checkBoxAtivo.AutoSize = true;
            this.checkBoxAtivo.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxAtivo.Location = new System.Drawing.Point(700, 22);
            this.checkBoxAtivo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxAtivo.Name = "checkBoxAtivo";
            this.checkBoxAtivo.Size = new System.Drawing.Size(59, 20);
            this.checkBoxAtivo.TabIndex = 10;
            this.checkBoxAtivo.Text = "Ativo";
            this.checkBoxAtivo.UseVisualStyleBackColor = false;
            // 
            // guardarCons
            // 
            this.guardarCons.BackColor = System.Drawing.Color.White;
            this.guardarCons.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guardarCons.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guardarCons.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_documento_67;
            this.guardarCons.Location = new System.Drawing.Point(625, 330);
            this.guardarCons.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guardarCons.Name = "guardarCons";
            this.guardarCons.Size = new System.Drawing.Size(84, 81);
            this.guardarCons.TabIndex = 24;
            this.guardarCons.UseVisualStyleBackColor = false;
            this.guardarCons.Click += new System.EventHandler(this.guardarCons_Click);
            // 
            // marcações
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.BackgroundImage = global::p2_programação_e_BD_.Properties.Resources.melhore_a_imagem_carregada_pelo_usuário__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(772, 422);
            this.Controls.Add(this.guardarCons);
            this.Controls.Add(this.checkBoxAtivo);
            this.Controls.Add(this.dateTimePickerdatamarcação);
            this.Controls.Add(this.NdoBIMarcação);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.voltarMarcações);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "marcações";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Marcações";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.marcações_FormClosing);
            this.Load += new System.EventHandler(this.marcações_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button voltarMarcações;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NdoBIMarcação;
        private System.Windows.Forms.DateTimePicker dateTimePickerdatamarcação;
        private System.Windows.Forms.CheckBox checkBoxAtivo;
        private System.Windows.Forms.Button guardarCons;
    }
}