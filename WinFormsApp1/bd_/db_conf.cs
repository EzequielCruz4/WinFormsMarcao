using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WinFormsApp1.bd_
{
    internal class db_conf
    {
        private static readonly string conf =
            "server=localhost;userid=root;pwd=123456;database=mysqldotnet;";

        private readonly MySqlConnection conexao;

        public db_conf()
        {
            conexao = new MySqlConnection(conf);
        }

        public MySqlConnection GetConexao()
        {
            return conexao;
        }

        public void AbrirConexao()
        {
            try
            {
                if (conexao.State == ConnectionState.Closed)
                    conexao.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir conexão: {ex.Message}", "Erro");
            }
        }

        public void FecharConexao()
        {
            try
            {
                if (conexao.State == ConnectionState.Open)
                    conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao fechar conexão: {ex.Message}", "Erro");
            }
        }

        public void ExecutarComando(string query)
        {
            try
            {
                AbrirConexao();

                using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                {
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registro inserido com sucesso!", "Sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao executar comando: {ex.Message}", "Erro");
            }
            finally
            {
                FecharConexao();
            }
        }

        public DataTable ExecutarConsulta(string query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                AbrirConexao();

                using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dataTable);
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro ao carregar os dados da tabela usuario: {ex.Message}", "Erro");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar dados: {ex.Message}", "Erro");
            }
            finally
            {
                FecharConexao();
            }

            return dataTable;
        }
    }
}