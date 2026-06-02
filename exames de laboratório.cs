using System.Collections.Generic;
using System.Windows.Forms;
using System;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;


namespace p2_programação_e_BD_
{
    public partial class exames_de_laboratório : Form
    {
        // Dicionário para mapear CheckBoxes às TextBoxes
        private Dictionary<CheckBox, Control> checkLabelMap;

        public exames_de_laboratório()
        {
            InitializeComponent();
            InicializarMapeamento();
        }

        private void InicializarMapeamento()
        {
            // Associação entre CheckBox e sua TextBox correspondente
            checkLabelMap = new Dictionary<CheckBox, Control>
            {
                { checkBoxGlobulosvermelhos, textBox2 },
                { checkBoxHemoglobinaHb, textBoxHemoglobina },
                { checkBoxHematócritoHt, textBox1 },
                { checkBoxLeucograma, textBox8 },
                { checkBoxContagemdeplaquetas, textBox7 },
                { checkBoxASTTGO, textBox20 },
                { checkBoxALTTGP, textBox19 },
                { checkBoxGGT, textBox6 },
                { checkBoxFosfatasealcalina, textBox5 },
                { checkBoxLDLColesterolruim, textBox12 },
                { checkBoxHDLColesterolbom, textBox11 },
                { checkBoxTrigli, textBox10 },
                { checkBoxvldl, textBox9 },
                { checkBoxUrinatipo1EAS, textBox18 },
                { checkBoxurocultura, textBox17 },
                { checkBoxProteinuria, textBox16 },
                { checkBoxCreatinuria, textBox15 },
                { checkBoxMicroalbuminuria, textBox14 },
                { checkBoxcreatinaserica, textBox24 },
                { checkBoxureia, textBox23 },
                { checkBoxclearancedecreatinina, textBox22 },
                { checkBoxTDFG, textBox21 },
                { checkBoxPCR, textBox28 },
                { checkBoxVHS, textBox27 },
                { checkBoxFERRITININA, textBox26 }
            };
            foreach (var item in checkLabelMap)
            {
                item.Key.CheckedChanged += (s, e) => AtualizarTextBoxes();
            }

            
        }
        private void AtualizarTextBoxes()
        {
            foreach (var item in checkLabelMap)
            {
                item.Value.Enabled = item.Key.Checked;
            }
        }

        private void Exames_de_laboratório_Load(object sender, EventArgs e)
        {
            AtualizarTextBoxes();
        }


        private void exames_de_laboratório_Load(object sender, EventArgs e)
        {
            // Desativa todas as TextBoxes no início
            foreach (var item in checkLabelMap.Values)
            {
                item.Enabled = false;
            }
        }

        
       private void voltarCad_Click(object sender, EventArgs e)
        {
            ConsultaForm consulta = new ConsultaForm();
            this.Hide();
            consulta.ShowDialog();
        }

        private void exames_de_laboratório_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void SalvarDadosExames()
        {

            using (MySqlConnection conexao = Conexao.Conectar())
            {
                try
                {
                   

                    

                    using (MySqlCommand comando = new MySqlCommand("INSERT INTO exames_medicos (username, hemoglobina, hematocrito, leucograma, " +
                        "plaquetas, vcm, hcm, chcm, colesterol_total, ldl, hdl, triglicerideos, vldl, urina_tipo1, urocultura, " +
                        "proteinuria, creatinuria, microalbuminuria, ast, alt, ggt, fosfatase_alcalina, creatinina_serica, ureia, " +
                        "clearance_creatinina, tfg, pcr, vhs, ferritina) VALUES (@username, @data_consulta, @hemoglobina, " +
                        "@hematocrito, @leucograma, @plaquetas, @vcm, @hcm, @chcm, @colesterol_total, @ldl, @hdl, @triglicerideos, " +
                        "@vldl, @urina_tipo1, @urocultura, @proteinuria, @creatinuria, @microalbuminuria, @ast, @alt, @ggt, " +
                        "@fosfatase_alcalina, @creatinina_serica, @ureia, @clearance_creatinina, @tfg, @pcr, @vhs, @ferritina", conexao))
                    {
                        comando.Parameters.AddWithValue("@username", "PacienteExemplo"); // Ajuste conforme necessário
                        comando.Parameters.AddWithValue("@hemoglobina", textBoxHemoglobina.Text);
                        comando.Parameters.AddWithValue("@hematocrito", textBox1.Text);
                        comando.Parameters.AddWithValue("@leucograma", textBox8.Text);
                        comando.Parameters.AddWithValue("@plaquetas", textBox7.Text);
                        comando.Parameters.AddWithValue("@vcm", textBox20.Text);
                        comando.Parameters.AddWithValue("@hcm", textBox19.Text);
                        comando.Parameters.AddWithValue("@chcm", textBox6.Text);
                        comando.Parameters.AddWithValue("@colesterol_total", textBox12.Text);
                        comando.Parameters.AddWithValue("@ldl", textBox11.Text);
                        comando.Parameters.AddWithValue("@hdl", textBox10.Text);
                        comando.Parameters.AddWithValue("@triglicerideos", textBox9.Text);
                        comando.Parameters.AddWithValue("@vldl", textBox18.Text);
                        comando.Parameters.AddWithValue("@urina_tipo1", textBox17.Text);
                        comando.Parameters.AddWithValue("@urocultura", textBox16.Text);
                        comando.Parameters.AddWithValue("@proteinuria", textBox15.Text);
                        comando.Parameters.AddWithValue("@creatinuria", textBox14.Text);
                        comando.Parameters.AddWithValue("@microalbuminuria", textBox24.Text);
                        comando.Parameters.AddWithValue("@ast", textBox23.Text);
                        comando.Parameters.AddWithValue("@alt", textBox22.Text);
                        comando.Parameters.AddWithValue("@ggt", textBox21.Text);
                        comando.Parameters.AddWithValue("@fosfatase_alcalina", textBox28.Text);
                        comando.Parameters.AddWithValue("@creatinina_serica", textBox27.Text);
                        comando.Parameters.AddWithValue("@ureia", textBox26.Text);
                        comando.Parameters.AddWithValue("@clearance_creatinina", textBox5.Text);
                        comando.Parameters.AddWithValue("@pcr", textBox20.Text);
                        comando.Parameters.AddWithValue("@vhs", textBox15.Text);
                        comando.Parameters.AddWithValue("@ferritina", textBox7.Text);

                        comando.ExecuteNonQuery();
                    }
                    MessageBox.Show("Dados de exames salvos com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erro MySQL ({ex.Number}): {ex.Message}", "Erro no Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }



        

        }
        private void checkBoxCâncer_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

      
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is CheckBox checkBox && checkLabelMap.ContainsKey(checkBox))
            {
                checkLabelMap[checkBox].Enabled = checkBox.Checked; // Habilita se marcado, desabilita se desmarcado
            }
        }

        private void guardarREC_Click(object sender, EventArgs e)
        {
            SalvarDadosExames();
        }
    }
}
