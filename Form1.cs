using System;
using System.Windows.Forms;

namespace p2_programação_e_BD_
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();

          
        }
       

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBar1.Value = 0; // Inicializa o valor do ProgressBar
            timer1.Start(); // Inicia o Timer

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                
                progressBar1.Value += 1; // Incrementa o valor do ProgressBar   
            }
            else { 
            timer1.Stop(); // Para o Timer
                
                login Login = new login();
                this.Hide(); // Esconde o formulário atual  
                Login.Show(); // Exibe o formulário de login

            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
