using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p2_programação_e_BD_
{
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
        }

        private void button2Sair_Click(object sender, EventArgs e)
        {
            var opcao = MessageBox.Show("deseja sair?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (opcao == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void buttonMedico_Click(object sender, EventArgs e)
        {
            medico_cadastro_ medico_Cadastro = new medico_cadastro_();
            this.Hide();
            medico_Cadastro.ShowDialog();
        }

        private void buttonPaciente_Click(object sender, EventArgs e)
        {
            paciente Pacientes = new paciente();
            this.Hide();
            Pacientes.ShowDialog();
        }

        private void admin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            login Login = new login();
            this.Hide();
            Login.ShowDialog();
        }

        private void button1Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized; 
        }
    }
}
