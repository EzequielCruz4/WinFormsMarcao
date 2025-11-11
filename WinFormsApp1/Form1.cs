using System;
using System.Windows.Forms;
using WinFormsApp1.bd_; // para acessar db_conf

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        db_conf db = new db_conf();

        public Form1()
        {
            InitializeComponent();
        }

        // BOTÃO SALVAR
        private void bsalvar_Click(object sender, EventArgs e)
        {
            string nome = textBox1.Text;
            string endereco = textBox2.Text;

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(endereco))
            {
                MessageBox.Show("Preencha todos os campos!", "Aviso");
                return;
            }

            string query = $"INSERT INTO usuario (nome, endereco) VALUES ('{nome}', '{endereco}')";

            db.ExecutarComando(query);
            CarregarTabela();
        }

        // BOTÃO ENVIAR (opcional — exemplo)
        private void button1_Click(object sender, EventArgs e)
        {
            CarregarTabela();
        }

        private void CarregarTabela()
        {
            string query = "SELECT * FROM usuario";
            dgNomes.DataSource = db.ExecutarConsulta(query);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
