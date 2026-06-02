namespace p2_programação_e_BD_
{
    partial class ConsultaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaForm));
            this.groupBox1InformaçõesdoPaciente = new System.Windows.Forms.GroupBox();
            this.comboBox1TipodeConsulta = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.guardarCons = new System.Windows.Forms.Button();
            this.labelPeso = new System.Windows.Forms.Label();
            this.textBoxPeso = new System.Windows.Forms.TextBox();
            this.labelOquelevouaprocuraromédico = new System.Windows.Forms.Label();
            this.textBoxOquelevouaprocuraromédico = new System.Windows.Forms.TextBox();
            this.labelIdade = new System.Windows.Forms.Label();
            this.textBoxIdade = new System.Windows.Forms.TextBox();
            this.UserNameCon = new System.Windows.Forms.Label();
            this.textBoxUserNameCon = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.examesDeLaboratórioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receitaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.voltarConsulta = new System.Windows.Forms.Button();
            this.groupBox1InformaçõesdoPaciente.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1InformaçõesdoPaciente
            // 
            this.groupBox1InformaçõesdoPaciente.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.comboBox1TipodeConsulta);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.dateTimePicker1);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.guardarCons);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.labelPeso);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.textBoxPeso);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.labelOquelevouaprocuraromédico);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.textBoxOquelevouaprocuraromédico);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.labelIdade);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.textBoxIdade);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.UserNameCon);
            this.groupBox1InformaçõesdoPaciente.Controls.Add(this.textBoxUserNameCon);
            this.groupBox1InformaçõesdoPaciente.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1InformaçõesdoPaciente.Location = new System.Drawing.Point(11, 29);
            this.groupBox1InformaçõesdoPaciente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1InformaçõesdoPaciente.Name = "groupBox1InformaçõesdoPaciente";
            this.groupBox1InformaçõesdoPaciente.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1InformaçõesdoPaciente.Size = new System.Drawing.Size(1063, 166);
            this.groupBox1InformaçõesdoPaciente.TabIndex = 0;
            this.groupBox1InformaçõesdoPaciente.TabStop = false;
            this.groupBox1InformaçõesdoPaciente.Text = "Informações do Paciente";
            this.groupBox1InformaçõesdoPaciente.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // comboBox1TipodeConsulta
            // 
            this.comboBox1TipodeConsulta.BackColor = System.Drawing.Color.SeaShell;
            this.comboBox1TipodeConsulta.FormattingEnabled = true;
            this.comboBox1TipodeConsulta.Items.AddRange(new object[] {
            "Consulta Geral",
            "Pediatria",
            "Fisioterapia"});
            this.comboBox1TipodeConsulta.Location = new System.Drawing.Point(637, 95);
            this.comboBox1TipodeConsulta.Name = "comboBox1TipodeConsulta";
            this.comboBox1TipodeConsulta.Size = new System.Drawing.Size(175, 25);
            this.comboBox1TipodeConsulta.TabIndex = 29;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(813, 34);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker1.MaxDate = new System.DateTime(2050, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(2025, 5, 22, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.ShowUpDown = true;
            this.dateTimePicker1.Size = new System.Drawing.Size(197, 25);
            this.dateTimePicker1.TabIndex = 23;
            // 
            // guardarCons
            // 
            this.guardarCons.BackColor = System.Drawing.Color.SeaShell;
            this.guardarCons.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guardarCons.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guardarCons.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_documento_67;
            this.guardarCons.Location = new System.Drawing.Point(927, 81);
            this.guardarCons.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guardarCons.Name = "guardarCons";
            this.guardarCons.Size = new System.Drawing.Size(125, 81);
            this.guardarCons.TabIndex = 23;
            this.guardarCons.UseVisualStyleBackColor = false;
            // 
            // labelPeso
            // 
            this.labelPeso.AutoSize = true;
            this.labelPeso.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPeso.Location = new System.Drawing.Point(633, 34);
            this.labelPeso.Name = "labelPeso";
            this.labelPeso.Size = new System.Drawing.Size(41, 19);
            this.labelPeso.TabIndex = 28;
            this.labelPeso.Text = "Peso:";
            // 
            // textBoxPeso
            // 
            this.textBoxPeso.Location = new System.Drawing.Point(716, 32);
            this.textBoxPeso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPeso.Name = "textBoxPeso";
            this.textBoxPeso.Size = new System.Drawing.Size(66, 25);
            this.textBoxPeso.TabIndex = 27;
            // 
            // labelOquelevouaprocuraromédico
            // 
            this.labelOquelevouaprocuraromédico.AutoSize = true;
            this.labelOquelevouaprocuraromédico.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOquelevouaprocuraromédico.Location = new System.Drawing.Point(5, 83);
            this.labelOquelevouaprocuraromédico.Name = "labelOquelevouaprocuraromédico";
            this.labelOquelevouaprocuraromédico.Size = new System.Drawing.Size(221, 19);
            this.labelOquelevouaprocuraromédico.TabIndex = 26;
            this.labelOquelevouaprocuraromédico.Text = "O que levou a procurar o médico?";
            // 
            // textBoxOquelevouaprocuraromédico
            // 
            this.textBoxOquelevouaprocuraromédico.Location = new System.Drawing.Point(279, 81);
            this.textBoxOquelevouaprocuraromédico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxOquelevouaprocuraromédico.Multiline = true;
            this.textBoxOquelevouaprocuraromédico.Name = "textBoxOquelevouaprocuraromédico";
            this.textBoxOquelevouaprocuraromédico.Size = new System.Drawing.Size(251, 53);
            this.textBoxOquelevouaprocuraromédico.TabIndex = 25;
            // 
            // labelIdade
            // 
            this.labelIdade.AutoSize = true;
            this.labelIdade.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIdade.Location = new System.Drawing.Point(414, 34);
            this.labelIdade.Name = "labelIdade";
            this.labelIdade.Size = new System.Drawing.Size(46, 19);
            this.labelIdade.TabIndex = 24;
            this.labelIdade.Text = "Idade:";
            // 
            // textBoxIdade
            // 
            this.textBoxIdade.Location = new System.Drawing.Point(498, 32);
            this.textBoxIdade.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdade.Name = "textBoxIdade";
            this.textBoxIdade.Size = new System.Drawing.Size(66, 25);
            this.textBoxIdade.TabIndex = 23;
            // 
            // UserNameCon
            // 
            this.UserNameCon.AutoSize = true;
            this.UserNameCon.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserNameCon.Location = new System.Drawing.Point(13, 34);
            this.UserNameCon.Name = "UserNameCon";
            this.UserNameCon.Size = new System.Drawing.Size(77, 19);
            this.UserNameCon.TabIndex = 22;
            this.UserNameCon.Text = "UserName:";
            // 
            // textBoxUserNameCon
            // 
            this.textBoxUserNameCon.Location = new System.Drawing.Point(128, 32);
            this.textBoxUserNameCon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxUserNameCon.Name = "textBoxUserNameCon";
            this.textBoxUserNameCon.Size = new System.Drawing.Size(251, 25);
            this.textBoxUserNameCon.TabIndex = 21;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.SeaShell;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.examesDeLaboratórioToolStripMenuItem,
            this.receitaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1074, 28);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // examesDeLaboratórioToolStripMenuItem
            // 
            this.examesDeLaboratórioToolStripMenuItem.Name = "examesDeLaboratórioToolStripMenuItem";
            this.examesDeLaboratórioToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.examesDeLaboratórioToolStripMenuItem.Text = "Exames de Laboratório";
            this.examesDeLaboratórioToolStripMenuItem.Click += new System.EventHandler(this.examesDeLaboratórioToolStripMenuItem_Click);
            // 
            // receitaToolStripMenuItem
            // 
            this.receitaToolStripMenuItem.Name = "receitaToolStripMenuItem";
            this.receitaToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.receitaToolStripMenuItem.Text = "Receita";
            this.receitaToolStripMenuItem.Click += new System.EventHandler(this.receitaToolStripMenuItem_Click);
            // 
            // voltarConsulta
            // 
            this.voltarConsulta.BackColor = System.Drawing.Color.SeaShell;
            this.voltarConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.voltarConsulta.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.voltarConsulta.Image = global::p2_programação_e_BD_.Properties.Resources.icons8_voltar_26;
            this.voltarConsulta.Location = new System.Drawing.Point(961, 369);
            this.voltarConsulta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.voltarConsulta.Name = "voltarConsulta";
            this.voltarConsulta.Size = new System.Drawing.Size(70, 58);
            this.voltarConsulta.TabIndex = 22;
            this.voltarConsulta.UseVisualStyleBackColor = false;
            this.voltarConsulta.Click += new System.EventHandler(this.voltarConsulta_Click);
            // 
            // ConsultaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1074, 462);
            this.Controls.Add(this.voltarConsulta);
            this.Controls.Add(this.groupBox1InformaçõesdoPaciente);
            this.Controls.Add(this.menuStrip1);
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ConsultaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "consulta";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ConsultaForm_FormClosing);
            this.Load += new System.EventHandler(this.consulta_Load);
            this.groupBox1InformaçõesdoPaciente.ResumeLayout(false);
            this.groupBox1InformaçõesdoPaciente.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1InformaçõesdoPaciente;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem examesDeLaboratórioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receitaToolStripMenuItem;
        private System.Windows.Forms.Label UserNameCon;
        private System.Windows.Forms.TextBox textBoxUserNameCon;
        private System.Windows.Forms.Label labelOquelevouaprocuraromédico;
        private System.Windows.Forms.TextBox textBoxOquelevouaprocuraromédico;
        private System.Windows.Forms.Label labelIdade;
        private System.Windows.Forms.TextBox textBoxIdade;
        private System.Windows.Forms.Label labelPeso;
        private System.Windows.Forms.TextBox textBoxPeso;
        private System.Windows.Forms.Button voltarConsulta;
        private System.Windows.Forms.Button guardarCons;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox comboBox1TipodeConsulta;
    }
}