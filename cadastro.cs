using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace p2_programação_e_BD_
{
    public partial class cadastro : Form
    {
        public cadastro()
        {
            InitializeComponent();
        }

        private void NomeCad_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSobrenome_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelBI_Click(object sender, EventArgs e)
        {

        }

        private void Email_Click(object sender, EventArgs e)
        {

        }

        private void cadastro_Load(object sender, EventArgs e)
        {

        }

        private void Sobrenome_Click(object sender, EventArgs e)
        {

        }

        private void textBoxTelefone_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxBI_TextChanged(object sender, EventArgs e)
        {
            // Atualiza automaticamente o Username com o valor do Numero do BI
            textBoxUserNameCad.Text = textBoxBI.Text;
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonGuardarCad_Click(object sender, EventArgs e)
        {
            // Verificar se os campos obrigatórios estão preenchidos
            if (string.IsNullOrWhiteSpace(textBoxNomeCad.Text) || string.IsNullOrWhiteSpace(textBoxSobrenome.Text) ||
                string.IsNullOrWhiteSpace(textBoxBI.Text) || string.IsNullOrWhiteSpace(textBoxEndereco.Text) ||
                string.IsNullOrWhiteSpace(textBoxEmail.Text) || string.IsNullOrWhiteSpace(textBoxTelefone.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios!", "Erro de Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Capturar os dados dos componentes
            string nome_paciente = textBoxNomeCad.Text;
            string sobrenome = textBoxSobrenome.Text;
            string numBI = textBoxBI.Text;
            string dataNascimento = dateTimePickerDataDeAniversário.Value.ToString("yyyy-MM-dd HH:mm:ss");
            
            string endereco = textBoxEndereco.Text;
            string email = textBoxEmail.Text;
            string telefone = textBoxTelefone.Text;
           string senha = textBoxPasswordCad.Text; // Capturar a senha do TextBox

            // Capturar sexo a partir dos RadioButtons
            string genero = radioButtonMasculino.Checked ? "Masculino" :
                 radioButtonFeminino.Checked ? "Feminino" : "Não informado";

            // Capturar estado civil a partir dos RadioButtons
            string estadoCivil = radioButtonSolteiro.Checked ? "Solteiro" :
                     radioButtonCasado.Checked ? "Casado" :
                     radioButtonViúvo.Checked ? "Viúvo" : "Não informado";


            // Capturar hábitos (Fuma e Consome Bebidas Alcoólicas) a partir dos RadioButtons
            string fuma = radioButtonSimFuma.Checked ? "Sim" : "Não";
            string consomeAlcool = radioButtonSimConsomebebidasalcoólicas.Checked ? "Sim" : "Não";

            // Capturar atividade física a partir dos RadioButtons
            string praticaAtividadeFisica = radioButtonSimPraticaatividadefísica.Checked ? "Sim" : "Não";
            string tipoAtividade = radioButtonSimPraticaatividadefísica.Checked ? textBoxQual.Text : "Nenhum"; 
            string frequenciaAtividade = radioButtonSimPraticaatividadefísica.Checked ? comboBoxcomqualfrequencia.SelectedItem?.ToString() ?? "Nenhum" : "Nenhum";

            // Informações médicas
            string doencasCronicas = "";

            if (checkBoxDiabetes.Checked)
                doencasCronicas += "Diabetes, ";
            if (checkBoxHipertensão.Checked)
                doencasCronicas += "Hipertensão, ";
            if (checkBoxDoençacardíaca.Checked)
                doencasCronicas += "Doença Cardíaca, ";
            if (checkBoxCâncer.Checked)
                doencasCronicas += "Câncer, ";
            if (!string.IsNullOrWhiteSpace(textBoxOutro.Text))
                doencasCronicas += textBoxOutro.Text + ", "; // Adiciona conteúdo do campo "Outro"

            if (nãoADSFTHD.Checked) // Se o usuário marcar "Nenhuma", apagamos todas as outras opções
                doencasCronicas = "Nenhuma";

            // Removendo a última vírgula e espaço, se houver
            doencasCronicas = doencasCronicas.TrimEnd(',', ' ');

           


            string historicoFamiliar = textBoxOutro.Text;

            // Inserir os dados na BD
            using (MySqlConnection conexao = Conexao.Conectar())
{
    if (conexao == null)
    {
        MessageBox.Show("Erro ao conectar ao banco de dados!", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
    }

    try
    {
        // 🔹 Verificar se o usuário já existe na tabela `Utilizador`
        using (MySqlCommand verificarExistencia = new MySqlCommand(
            "SELECT COUNT(*) FROM Utilizador WHERE Username = @username", conexao))
        {
            verificarExistencia.Parameters.AddWithValue("@username", textBoxUserNameCad.Text);
            int existe = Convert.ToInt32(verificarExistencia.ExecuteScalar());

            if (existe > 0)
            {
                MessageBox.Show("Usuário já cadastrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        // 🔹 Inserir o usuário na tabela `Utilizador`
        int idUtilizador = 0;
        using (MySqlCommand commandUtilizador = new MySqlCommand(
            "INSERT INTO Utilizador (Nome, Username, Senha, Tipo_Utilizador, E_mail, Telefone) " +
            "VALUES (@nome, @username, @senha, 'Paciente', @e_mail, @telefone)", conexao))
        {
            commandUtilizador.Parameters.AddWithValue("@nome", textBoxNomeCad.Text);
            commandUtilizador.Parameters.AddWithValue("@username", textBoxUserNameCad.Text);
            commandUtilizador.Parameters.AddWithValue("@senha", senha);
            commandUtilizador.Parameters.AddWithValue("@e_mail", email);
            commandUtilizador.Parameters.AddWithValue("@telefone", telefone);
            commandUtilizador.ExecuteNonQuery();
        }

        // 🔹 Recuperar o ID do usuário recém-inserido
        using (MySqlCommand cmdLastId = new MySqlCommand("SELECT LAST_INSERT_ID();", conexao))
        {
            idUtilizador = Convert.ToInt32(cmdLastId.ExecuteScalar());
        }

        // 🔹 Inserir credenciais na tabela `Inf_Usuario`
        int idInfUsuario = 0;
        using (MySqlCommand commandInfUsuario = new MySqlCommand(
            "INSERT INTO Inf_Usuario (Username, Senha) VALUES (@username, @senha)", conexao))
        {
            commandInfUsuario.Parameters.AddWithValue("@username", textBoxUserNameCad.Text);
            commandInfUsuario.Parameters.AddWithValue("@senha", senha);
            commandInfUsuario.ExecuteNonQuery();
        }

        // 🔹 Recuperar o ID do `Inf_Usuario`
        using (MySqlCommand cmdLastId = new MySqlCommand("SELECT LAST_INSERT_ID();", conexao))
        {
            idInfUsuario = Convert.ToInt32(cmdLastId.ExecuteScalar());
        }

        // 🔹 Inserir os dados do paciente na tabela `Paciente`
        using (MySqlCommand commandPaciente = new MySqlCommand(
            "INSERT INTO Paciente (Nome_Paciente, Sobrenome, NumBI, Data_Nascimento, Estado_Civil, Endereco, E_mail, Telefone, Genero, " +
            "Fuma, Consome_Alcool, Pratica_Atividade_Fisica, Tipo_Atividade_Fisica, Frequencia_Atividade, Doencas_Cronicas, Historico_Familiar, Inf_saude, " +
            "fk_Inf_usuario, fk_Utilizador, fk_Medico) " +
            "VALUES (@nome_paciente, @sobrenome, @numBI, @dataNascimento, @estadoCivil, @endereco, @email, @telefone, @genero, " +
            "@fuma, @consome_alcool, @pratica_atividade_fisica, @tipo_atividade_fisica, @frequencia_atividade, @doencas_cronicas, @historico_familiar, @inf_saude, " +
            "@fk_Inf_usuario, @fk_Utilizador, @fk_Medico)", conexao))
        {
            commandPaciente.Parameters.AddWithValue("@nome_paciente", textBoxNomeCad.Text);
            commandPaciente.Parameters.AddWithValue("@sobrenome", textBoxSobrenome.Text);
            commandPaciente.Parameters.AddWithValue("@numBI", textBoxBI.Text);
            commandPaciente.Parameters.AddWithValue("@dataNascimento", dataNascimento);
            commandPaciente.Parameters.AddWithValue("@estadoCivil", estadoCivil);
            commandPaciente.Parameters.AddWithValue("@endereco", endereco);
            commandPaciente.Parameters.AddWithValue("@email", email);
            commandPaciente.Parameters.AddWithValue("@telefone", telefone);
            commandPaciente.Parameters.AddWithValue("@genero", genero);
            commandPaciente.Parameters.AddWithValue("@fuma", fuma);
            commandPaciente.Parameters.AddWithValue("@consome_alcool", consomeAlcool);
            commandPaciente.Parameters.AddWithValue("@pratica_atividade_fisica", praticaAtividadeFisica);
            commandPaciente.Parameters.AddWithValue("@tipo_atividade_fisica", tipoAtividade);
            commandPaciente.Parameters.AddWithValue("@frequencia_atividade", frequenciaAtividade);
            commandPaciente.Parameters.AddWithValue("@doencas_cronicas", doencasCronicas);
            commandPaciente.Parameters.AddWithValue("@historico_familiar", textBoxOutro.Text);
           
            commandPaciente.Parameters.AddWithValue("@fk_Inf_usuario", idInfUsuario);
            commandPaciente.Parameters.AddWithValue("@fk_Utilizador", idUtilizador);
                        // commandPaciente.Parameters.AddWithValue("@fk_Medico", IdMedico); // Certifique-se de que `fkMedico` está definido corretamente

                        commandPaciente.ExecuteNonQuery();
        }

        MessageBox.Show("Paciente cadastrado com sucesso!", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Hide();
        new medico_cadastro_().ShowDialog();
    }
    catch (MySqlException ex)
    {
        MessageBox.Show($"Erro MySQL ({ex.Number}): {ex.Message}", "Erro no Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}


        }




        private void voltarCad_Click(object sender, EventArgs e)
        {
            medico_cadastro_ MedicoCadastro = new medico_cadastro_();
            this.Hide();
            MedicoCadastro.ShowDialog();
        }

        private void labelQual_Click(object sender, EventArgs e)
        {

        }

        private void radioButtonSimPraticaatividadefísica_CheckedChanged(object sender, EventArgs e)
        {
            // Habilitar a TextBox e ComboBox se o usuário selecionar "Sim"
            if (radioButtonSimPraticaatividadefísica.Checked)
            {
                textBoxQual.Enabled = true;
                comboBoxcomqualfrequencia.Enabled = true;
            }
            else
            {
                // Desabilitar e limpar os campos se "Não" for selecionado
                textBoxQual.Enabled = false;
                textBoxQual.Text = ""; // Limpa o campo
                comboBoxcomqualfrequencia.Enabled = false;
                comboBoxcomqualfrequencia.SelectedIndex = -1; // Reseta seleção
            }
        }

        private void radioButtonSimQualPADC_CheckedChanged(object sender, EventArgs e)
        {

            textBoxSimQual.Enabled = radioButtonSimQualPADC.Checked;

            if (!radioButtonSimQualPADC.Checked)
            {
                textBoxSimQual.Text = ""; // Limpa o campo
            }
        }

        private void radioButtonSimQualPA_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPossuialergias.Enabled = radioButtonSimQualPA.Checked;

            if (!radioButtonSimQualPA.Checked)
            {
                textBoxPossuialergias.Text = ""; // Limpa o campo
            }
        }

        private void radioButtonSimQUALJFSAC_CheckedChanged(object sender, EventArgs e)
        {
            textBoxJáfoisubmetidoacirurgias.Enabled = radioButtonSimQUALJFSAC.Checked;

            if (!radioButtonSimQUALJFSAC.Checked)
            {
                textBoxJáfoisubmetidoacirurgias.Text = ""; // Limpa o campo
            }
        }

        private void radioButtonSimQuais_CheckedChanged(object sender, EventArgs e)
        {
            textBoxFazusocontínuodemedicamentos.Enabled = radioButtonSimQuais.Checked;

            if (!radioButtonSimQuais.Checked)
            {
                textBoxFazusocontínuodemedicamentos.Text = ""; // Limpa o campo
            }
        }

        private void nãoADSFTHD_CheckedChanged(object sender, EventArgs e)
        {
        
            if (nãoADSFTHD.Checked)
            {
                // Desmarcar e desabilitar os outros CheckBoxes
                checkBoxDiabetes.Checked = false;
                checkBoxHipertensão.Checked = false;
                checkBoxDoençacardíaca.Checked = false;
                checkBoxCâncer.Checked = false;
                textBoxOutro.Text = ""; // Limpa a TextBox
                textBoxOutro.Enabled = false; // Desabilita a TextBox

                checkBoxDiabetes.Enabled = false;
                checkBoxHipertensão.Enabled = false;
                checkBoxDoençacardíaca.Enabled = false;
                checkBoxCâncer.Enabled = false; // Desabilita os CheckBoxes
            }
            else
            {
                // Reabilitar os CheckBoxes e TextBox caso "Nenhuma" seja desmarcada
                checkBoxDiabetes.Enabled = true;
                checkBoxHipertensão.Enabled = true;
                checkBoxCâncer.Enabled = true;
                checkBoxDoençacardíaca.Enabled = true;
                textBoxOutro.Enabled = true;
            }
        }

        private void cadastro_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

