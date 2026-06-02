
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace p2_programação_e_BD_
{
    public partial class ConsultaForm : Form
    {
        public ConsultaForm()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            
            SalvarConsulta();
        }


        private void SalvarConsulta()
        {
            string servidor = "localhost";
            string bancoDados = "curesys2";
            string usuario = "root";
            string senha = "";

            string conexaoString = $"server={servidor};database={bancoDados};uid={usuario};pwd={senha};"; ;

            using (SqlConnection conexao = new SqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();

                    string sql = "INSERT INTO consulta (Data_Consulta,Situacao_medica,Tipo_consulta) VALUES (@data_consulta,@situacao_medica, @tipo_consulta)";

            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                 comando.Parameters.AddWithValue("@data_consulta", dateTimePicker1.Value.Date); // Insere a data atual 
                comando.Parameters.AddWithValue("@situacao_medica", textBoxOquelevouaprocuraromédico.Text);
                comando.Parameters.AddWithValue("@tipo_consulta", comboBox1TipodeConsulta.Text);
                comando.ExecuteNonQuery();
                        MessageBox.Show("Consulta registrada com sucesso!");

                    }
        }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar consulta: " + ex.Message);
                }
}
            

            string conexaoString1 = $"server={servidor};database={bancoDados};uid=root;pwd={senha};";

            using (SqlConnection conexao = new SqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();
        string sql = "INSERT INTO consulta (Data_Consulta,Situacao_medica,Tipo_consulta) VALUES (@data_consulta,@situacao_medica, @tipo_consulta)";

            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
            
                        comando.Parameters.AddWithValue("@nome", textBoxUserNameCon.Text);
                        comando.Parameters.AddWithValue("@idade", int.Parse(textBoxIdade.Text));
                        comando.Parameters.AddWithValue("@peso", textBoxPeso.Text);

                        MessageBox.Show("Consulta registrada com sucesso!");
            }
        }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar consulta: " + ex.Message);
                }
}
        }

        

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void consulta_Load(object sender, EventArgs e)
        {

        }

        private void voltarConsulta_Click(object sender, EventArgs e)
        {
            medico_cadastro_ medicoCadastro = new medico_cadastro_();
            this.Hide();
            medicoCadastro.ShowDialog();
        }

        private void examesDeLaboratórioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            exames_de_laboratório Exames_de_Laboratório = new exames_de_laboratório();
            this.Hide();
            Exames_de_Laboratório.ShowDialog();
        }

        private void receitaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            receita Receita = new receita();
            this.Hide();
            Receita.ShowDialog();
        }

        private void ConsultaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void guardarCons_Click(object sender, EventArgs e)
        {
            SalvarConsulta();
        }
    }
}
