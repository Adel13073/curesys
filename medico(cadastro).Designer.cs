namespace p2_programação_e_BD_
{
    partial class medico_cadastro_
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(medico_cadastro_));
            this.menuStripMedico = new System.Windows.Forms.MenuStrip();
            this.novoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.verificarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pacientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBoxconsultarpaciente = new System.Windows.Forms.ToolStripTextBox();
            this.marcaçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loginOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStripMedico.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMedico
            // 
            this.menuStripMedico.BackColor = System.Drawing.Color.SeaShell;
            this.menuStripMedico.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStripMedico.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem,
            this.verificarToolStripMenuItem,
            this.loginOutToolStripMenuItem});
            this.menuStripMedico.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.menuStripMedico.Location = new System.Drawing.Point(0, 0);
            this.menuStripMedico.Name = "menuStripMedico";
            this.menuStripMedico.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStripMedico.Size = new System.Drawing.Size(997, 28);
            this.menuStripMedico.TabIndex = 0;
            // 
            // novoToolStripMenuItem
            // 
            this.novoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastroToolStripMenuItem,
            this.consultaToolStripMenuItem,
            this.toolStripSeparator1});
            this.novoToolStripMenuItem.Name = "novoToolStripMenuItem";
            this.novoToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.novoToolStripMenuItem.Text = "Novo";
            // 
            // cadastroToolStripMenuItem
            // 
            this.cadastroToolStripMenuItem.BackColor = System.Drawing.Color.SeaShell;
            this.cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            this.cadastroToolStripMenuItem.Size = new System.Drawing.Size(151, 26);
            this.cadastroToolStripMenuItem.Text = "Cadastro";
            this.cadastroToolStripMenuItem.Click += new System.EventHandler(this.cadastroToolStripMenuItem_Click);
            // 
            // consultaToolStripMenuItem
            // 
            this.consultaToolStripMenuItem.BackColor = System.Drawing.Color.SeaShell;
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            this.consultaToolStripMenuItem.Size = new System.Drawing.Size(151, 26);
            this.consultaToolStripMenuItem.Text = "Consulta";
            this.consultaToolStripMenuItem.Click += new System.EventHandler(this.consultaToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(148, 6);
            // 
            // verificarToolStripMenuItem
            // 
            this.verificarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pacientesToolStripMenuItem,
            this.marcaçõesToolStripMenuItem});
            this.verificarToolStripMenuItem.Name = "verificarToolStripMenuItem";
            this.verificarToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.verificarToolStripMenuItem.Text = "Verificar";
            // 
            // pacientesToolStripMenuItem
            // 
            this.pacientesToolStripMenuItem.BackColor = System.Drawing.Color.SeaShell;
            this.pacientesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxconsultarpaciente});
            this.pacientesToolStripMenuItem.Name = "pacientesToolStripMenuItem";
            this.pacientesToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.pacientesToolStripMenuItem.Text = "Consultar Paciente";
            this.pacientesToolStripMenuItem.Click += new System.EventHandler(this.pacientesToolStripMenuItem_Click);
            // 
            // toolStripTextBoxconsultarpaciente
            // 
            this.toolStripTextBoxconsultarpaciente.BackColor = System.Drawing.Color.SeaShell;
            this.toolStripTextBoxconsultarpaciente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBoxconsultarpaciente.Name = "toolStripTextBoxconsultarpaciente";
            this.toolStripTextBoxconsultarpaciente.Size = new System.Drawing.Size(100, 27);
            this.toolStripTextBoxconsultarpaciente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.toolStripTextBoxconsultarpaciente_KeyDown);
            this.toolStripTextBoxconsultarpaciente.Click += new System.EventHandler(this.toolStripTextBoxconsultarpaciente_Click);
            // 
            // marcaçõesToolStripMenuItem
            // 
            this.marcaçõesToolStripMenuItem.BackColor = System.Drawing.Color.SeaShell;
            this.marcaçõesToolStripMenuItem.Name = "marcaçõesToolStripMenuItem";
            this.marcaçõesToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.marcaçõesToolStripMenuItem.Text = "Marcações";
            this.marcaçõesToolStripMenuItem.Click += new System.EventHandler(this.marcaçõesToolStripMenuItem_Click);
            // 
            // loginOutToolStripMenuItem
            // 
            this.loginOutToolStripMenuItem.Name = "loginOutToolStripMenuItem";
            this.loginOutToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.loginOutToolStripMenuItem.Text = "Login Out";
            this.loginOutToolStripMenuItem.Click += new System.EventHandler(this.loginOutToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(610, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 1;
            // 
            // medico_cadastro_
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(997, 482);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStripMedico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStripMedico;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "medico_cadastro_";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CureSys(Médico)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.medico_cadastro__FormClosing);
            this.Load += new System.EventHandler(this.medico_cadastro__Load);
            this.menuStripMedico.ResumeLayout(false);
            this.menuStripMedico.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMedico;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cadastroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verificarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pacientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem marcaçõesToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBoxconsultarpaciente;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem loginOutToolStripMenuItem;
    }
}