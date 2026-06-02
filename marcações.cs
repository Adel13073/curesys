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
using MySqlX.XDevAPI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace p2_programação_e_BD_
{
    public partial class marcações : Form
    {
        private string conexaoString;

        public marcações()
        {
            InitializeComponent();
        }

        private void voltarReceita_Click(object sender, EventArgs e)
        {
            medico_cadastro_ MedicoCadastro = new medico_cadastro_();
            this.Hide();
            MedicoCadastro.ShowDialog();
        }

        private void marcações_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void marcações_Load(object sender, EventArgs e)
        {

        }

        private void guardarCons_Click(object sender, EventArgs e)
        {
            
         SalvarMarcacao();
        }
        private void SalvarMarcacao()
        {
            dateTimePickerdatamarcação.Format = DateTimePickerFormat.Custom;
            dateTimePickerdatamarcação.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dateTimePickerdatamarcação.ShowUpDown = true;
            string dataMarcacaoSQL = dateTimePickerdatamarcação.Value.ToString("yyyy-MM-dd HH:mm:ss");
            



            using (MySqlConnection conexao = Conexao.Conectar())
            {
                if (conexao == null)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados!", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {

                    // 🔹 1️⃣ Verificar se o NumBI existe na tabela `Paciente`
                    using (MySqlCommand verificarPacienteCmd = new MySqlCommand("SELECT COUNT(*) FROM Paciente WHERE NumBI = @bI", conexao))
                    {
                        verificarPacienteCmd.Parameters.AddWithValue("@bI", NdoBIMarcação.Text);
                        int pacienteExiste = Convert.ToInt32(verificarPacienteCmd.ExecuteScalar());

                        if (pacienteExiste == 0)
                        {
                            MessageBox.Show("Esse número de BI não está cadastrado! Verifique e tente novamente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // 🔹 Sai do método para impedir a inserção
                        }
                    }

                    // 🔹 2️⃣ Verificar se a data já está ocupada
                    using (MySqlCommand verificarDataCmd = new MySqlCommand("SELECT COUNT(*) FROM marcacoes WHERE Data_Marcacao = @dataMarcacao", conexao))
                    {
                        verificarDataCmd.Parameters.AddWithValue("@dataMarcacao", dateTimePickerdatamarcação.Value.Date);
                        int existeData = Convert.ToInt32(verificarDataCmd.ExecuteScalar());

                        if (existeData > 0)
                        {
                            MessageBox.Show("Essa data já está ocupada! Escolha outro horário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // 🔹 Sai do método para impedir a inserção
                        }
                    }

                    // 🔹 3️⃣ Se tudo estiver correto, inserir a nova marcação
                    using (MySqlCommand comando = new MySqlCommand("INSERT INTO marcacoes (BI,Data_Marcacao) VALUES (@bI,@dataMarcacao)", conexao))
                    {
                        comando.Parameters.AddWithValue("@bI", NdoBIMarcação.Text);
                        comando.Parameters.AddWithValue("@dataMarcacao", dataMarcacaoSQL);
                        comando.ExecuteNonQuery();

                        MessageBox.Show("Marcação registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erro MySQL ({ex.Number}): {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




    }
}
    

