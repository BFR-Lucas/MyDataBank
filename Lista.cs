using MinhaEmpresa.Dados;
using MinhaEmpresa.Data;
using MinhaEmpresa.Negocio;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

namespace MinhaEmpresa
{
    public partial class Lista : Form
    {
        private string conexaoString = "server=localhost;user=root;password=Rxlucas143rx!;database=empresadb;port=3306;"; //String de conexão com o banco de dados MySql
        public Lista()
        {
            InitializeComponent(); //Inicializa os componentes do formulário
        }

        private void Lista_Load(object sender, EventArgs e)
        {
            CarregarDados();// Chama o método para carregar os dados ao iniciar o formulário
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close(); //Fecha o formulário atual
        }
        private void CarregarDados() //Método para carregar os dados do banco e exibi-los no DataGridView
        {
            try //Tenta executar o bloco de código
            {
                using (MySqlConnection conn = Conexao.GetConnection()) //Usa a conexão obtida da classe Conexao
                {
                    conn.Open(); //Abre a conexão com o banco de dados
                    string query = "SELECT ID, Nome, Salario, Cargo, Departamento, DataContratacao FROM Funcionarios";// Consulta SQL para selecionar os dados
                    using (MySqlCommand cmd = new MySqlCommand(query, conn)) //Cria um comando SQL
                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd); //Usa um DataAdapter para preencher os dados
                        DataTable dt = new DataTable(); //Cria uma tabela de dados temporária
                        adapter.Fill(dt); //Preenche a tabela com os dados do banco
                        dataGridView1.DataSource = dt; //Define a fonte de dados do DataGridView como a tabela preenchida
                    }
                }
            }
            catch (Exception ex) //Captura qualquer erro que ocorra durante a conexão ou consulta
            {
                Console.WriteLine("Erro ao carregar dados: " + ex.Message); //Loga o erro no console
            }
        }
    }
}
