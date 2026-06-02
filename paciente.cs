using System;


using System.Windows.Forms;

namespace p2_programação_e_BD_
{
    public partial class paciente : Form
    {
        public paciente()
        {
            InitializeComponent();
        }

        private void marcaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void loginOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            login Login = new login();
            this.Hide();
            Login.ShowDialog();
        }

        private void fichaDeExamesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void receitaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void marcaçãoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            marcações Marcações = new marcações();
            this.Hide();
            Marcações.ShowDialog();
        }
    }
}
