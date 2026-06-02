using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace p2_programação_e_BD_
{
    public partial class medico_cadastro_ : Form
    {
        public medico_cadastro_()
        {
            InitializeComponent();
        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cadastro Cadastro = new cadastro();
            this.Hide();
            Cadastro.ShowDialog();
        }

        private void pacientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
       
        }

        private void marcaçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            marcações Marcações = new marcações();
            this.Hide();
            Marcações.ShowDialog();
        }

        private void medico_cadastro__Load(object sender, EventArgs e)
        {

        }

        private void toolStripTextBoxconsultarpaciente_Click(object sender, EventArgs e)
        {
           
        }
        private void VerificarCadastroPaciente()
        {
            string numBI = toolStripTextBoxconsultarpaciente.Text;

            if (string.IsNullOrWhiteSpace(numBI))
            {
                MessageBox.Show("Preencha o campo!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            using (MySqlConnection conn = Conexao.Conectar())
            {
                if (conn == null)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    string query = "SELECT COUNT(*) FROM paciente WHERE NumBI = @NumBI";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NumBI", numBI);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Paciente cadastrado na Base de Dados", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Paciente não cadastrado na Base de Dados", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Erro ao consultar o banco de dados: " + ex.Message, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void loginOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            login Login = new login();
            this.Hide();
            Login.ShowDialog();
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaForm Consulta = new ConsultaForm();
            this.Hide();
            Consulta.ShowDialog();
        }

        private void toolStripTextBoxconsultarpaciente_KeyDown(object sender, KeyEventArgs e)
        {
            // Aqui acontece a verificação de cadastro quando Enter for pressionado
            if (e.KeyCode == Keys.Enter)
            {
                VerificarCadastroPaciente();
            }
        }

        private void medico_cadastro__FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
