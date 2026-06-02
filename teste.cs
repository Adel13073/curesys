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
    public partial class teste : Form
    {
        public teste()
        {
            InitializeComponent();
        }

        private void teste_Load(object sender, EventArgs e)
        {
            var conexao = Conexao.Conectar();
            if (conexao != null)
            {
                MessageBox.Show("Conexão bem-sucedida com o MySQL!");
                conexao.Close();
            }
        }
    }
}
