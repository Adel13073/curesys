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
    public partial class receita : Form
    {
        public receita()
        {
            InitializeComponent();
        }

        private void voltarReceita_Click(object sender, EventArgs e)
        {
            consulta consulta = new consulta();
            this.Hide();
            consulta.ShowDialog();
        }

        private void receita_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();

        }
    }
}
