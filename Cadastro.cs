using MinhaEmpresa.Dados;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms.VisualStyles;

namespace MinhaEmpresa
{
    public partial class Cadastro : Form
    {
        private string conexaoString = "server=localhost;user=root;password=Rxlucas143rx!;database=empresadb;port=3306;"; // String de conexão com o banco de dados MySql
        public Cadastro()
        {
            InitializeComponent();
        }

        private void Cadastro_Load(object sender, EventArgs e) // Evento disparado quando o formulário é carregado
        {
            comboBoxCargo.Items.AddRange(new string[] { "Desenvolvedor", "Analista", "Gerente", "Designer", "Tester" }); // Adiciona opções ao ComboBox de cargos
            comboBoxDepartamento.Items.AddRange(new string[] { "TI", "RH", "Financeiro", "Marketing", "Vendas" }); // Adiciona opções ao ComboBox de departamentos

            comboBoxDepartamento.SelectedIndex = -1; // Nenhum item selecionado inicialmente
            comboBoxCargo.SelectedIndex = -1; // Nenhum item selecionado inicialmente
        }

        private void textBoxNome_TextChanged(object sender, EventArgs e) // Evento disparado quando o texto no TextBox de nome é alterado
        {
            string nome = textBoxNome.Text; // Obtém o nome digitado
        }

        private void btn_Salvar_Click(object sender, EventArgs e) // Evento disparado ao clicar no botão "Salvar"
        {
            string nome = textBoxNome.Text.Trim(); // Obtém o nome do funcionário
            string cargo = comboBoxCargo.Text.Trim(); // Obtém o cargo do funcionário
            string departamento = comboBoxDepartamento.Text.Trim(); // Obtém o departamento do funcionário
            DateTime dataContratacao = DataContratacao.Value; // Obtém a data de contratação do funcionário

            decimal salario; // Declara a variável para o salário do funcionário
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(cargo) || string.IsNullOrEmpty(departamento) || !decimal.TryParse(textBoxSalario.Text.Trim(), out salario)) // Valida os campos obrigatórios
            {
                // Campos inválidos: apenas interrompe
                return;
            }

            try // Tenta salvar os dados no banco de dados
            {
                using (MySqlConnection conn = Conexao.GetConnection()) // Cria uma conexão com o banco de dados MySql
                {
                    conn.Open(); // Abre a conexão
                    string query = @"INSERT INTO Funcionarios 
                            (Nome, Salario, Cargo, Departamento, DataContratacao) 
                            VALUES (@Nome, @Salario, @Cargo, @Departamento, @DataContratacao)"; // Ajusta conforme a tabela criada
                    using (MySqlCommand cmd = new MySqlCommand(query, conn)) // Cria um comando SQL para inserir o registro
                    {
                        cmd.Parameters.AddWithValue("@Nome", nome); // Adiciona o parâmetro Nome
                        cmd.Parameters.AddWithValue("@Salario", salario); // Adiciona o parâmetro Salario
                        cmd.Parameters.AddWithValue("@Cargo", cargo); // Adiciona o parâmetro Cargo
                        cmd.Parameters.AddWithValue("@Departamento", departamento); // Adiciona o parâmetro Departamento
                        cmd.Parameters.AddWithValue("@DataContratacao", dataContratacao); // Adiciona o parâmetro DataContratacao
                        cmd.ExecuteNonQuery(); // Executa o comando SQL
                    }
                }
                // Limpa os campos após salvar
                textBoxNome.Clear();
                textBoxSalario.Clear();
                comboBoxCargo.SelectedIndex = -1;
                comboBoxDepartamento.SelectedIndex = -1;
                DataContratacao.Value = DateTime.Today;
            }
            catch (Exception ex) // Captura qualquer exceção que ocorra durante o processo
            {
                Console.WriteLine(ex.Message); // Exibe o erro no console
                // Erros são ignorados, sem MessageBox
                return;
            }
        }

        private void textBoxSalario_TextChanged(object sender, EventArgs e) // Evento disparado quando o texto no TextBox de salário é alterado
        {
            decimal salario = decimal.Parse(textBoxSalario.Text); // Obtém o salário digitado
        }

        private void btn_Voltar_Click(object sender, EventArgs e) // Evento disparado ao clicar no botão "Voltar"
        {
            this.Close(); //Fecha o formulário atual
        }

        private void DataContratacao_ValueChanged(object sender, EventArgs e) // Evento disparado quando a data de contratação é alterada
        {
            DateTime dataSelecionada = DataContratacao.Value; // Obtém a data selecionada
        }
    }
}


