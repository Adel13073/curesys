using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace p2_programação_e_BD_
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Evento de clique no Label2
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Evento de clique no Label1
        }

        private void button2Sair_Click(object sender, EventArgs e)
        {
            var opcao = MessageBox.Show("Deseja sair?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (opcao == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button1Entrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1UserName.Text) || string.IsNullOrWhiteSpace(textBox2Password.Text))
            {
                MessageBox.Show("Preencha todos os campos!", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Limpar mensagens das Labels antes de verificar no BD
            labelUsernameError.Text = "";
            labelPasswordError.Text = "";

            using (MySqlConnection conexao = Conexao.Conectar())
            {
                if (conexao == null)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // Verificar se o usuário existe na tabela 
                    string queryUsuario = "SELECT Username FROM Utilizador WHERE Username = @username";
                    using (MySqlCommand commandUsuario = new MySqlCommand(queryUsuario, conexao))
                    {
                        commandUsuario.Parameters.AddWithValue("@username", textBox1UserName.Text);
                        object usuarioEncontrado = commandUsuario.ExecuteScalar();

                        // Se o usuário não existir, exibir erro na label correspondente
                        if (usuarioEncontrado == null)
                        {
                            labelUsernameError.Text = "Usuário não encontrado!";
                            MessageBox.Show("Usuário inválido!", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Agora verificar se a senha corresponde ao usuário
                    string querySenha = "SELECT Senha FROM Utilizador WHERE Username = @username AND Senha = @senha";
                    using (MySqlCommand commandSenha = new MySqlCommand(querySenha, conexao))
                    {
                        commandSenha.Parameters.AddWithValue("@username", textBox1UserName.Text);
                        commandSenha.Parameters.AddWithValue("@senha", textBox2Password.Text);
                        object senhaEncontrada = commandSenha.ExecuteScalar();

                        // Se a senha não corresponder, exibir erro na label correspondente
                        if (senhaEncontrada == null)
                        {
                            labelPasswordError.Text = "Senha incorreta!";
                            MessageBox.Show("Senha inválida!", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Se chegou até aqui, significa que usuário e senha estão corretos
                    string queryTipoUsuario = "SELECT Tipo_Utilizador FROM Utilizador WHERE Username = @username"; // Agora consulta a tabela geral de usuários
                    using (MySqlCommand commandTipo = new MySqlCommand(queryTipoUsuario, conexao))
                    {
                        commandTipo.Parameters.AddWithValue("@username", textBox1UserName.Text);
                        object tipoUsuario = commandTipo.ExecuteScalar();

                        if (tipoUsuario == null)
                        {
                            MessageBox.Show("Usuário não encontrado!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show("Login realizado com sucesso!", "", MessageBoxButtons.OK, MessageBoxIcon.None);
                        this.Hide();

                        switch (tipoUsuario.ToString())
                        {
                            case "ADM":
                                new admin().ShowDialog();
                                break;
                            case "Medico":
                                new medico_cadastro_().ShowDialog();
                                break;
                            case "Paciente":
                                new paciente().ShowDialog();
                                break;
                            default:
                                MessageBox.Show("Tipo de usuário desconhecido!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro: {ex.Message}");
                }
            }
        }

        private void groupBoxlogin_Enter(object sender, EventArgs e)
        {
            // Evento de entrada no GroupBox do login
        }

        private void textBox2Password_TextChanged(object sender, EventArgs e)
        {
            textBox2Password.PasswordChar = '*'; // Oculta a senha com '*'
            textBox2Password.UseSystemPasswordChar = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2Password.PasswordChar = '\0'; // Exibe a senha sem máscara
                textBox2Password.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2Password.PasswordChar = '*'; // Oculta a senha com '*'
                textBox2Password.UseSystemPasswordChar = false;
            }
        }

        private void login_Load(object sender, EventArgs e)
        {
            // Evento de carregamento do formulário login
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized; // Minimizar  janela
        }
    }
}


