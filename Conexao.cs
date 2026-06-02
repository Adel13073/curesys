
  using MySql.Data.MySqlClient;
  using System;
  using System.Windows.Forms;

namespace p2_programação_e_BD_
{


    public class Conexao
    {
        public static MySqlConnection Conectar()
        {
            try
            {
                string servidor = "localhost";
                string bancoDados = "curesys2";
                string usuario = "root";
                string senha = ""; 

                string conexaoString = $"server={servidor};database={bancoDados};uid={usuario};pwd={senha};";

                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();

                return conexao;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro na conexão com o banco de dados!\n" + ex.Message);
                return null;
            }
        }
    }
}
