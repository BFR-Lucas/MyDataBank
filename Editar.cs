using MinhaEmpresa.Dados;
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;

namespace MinhaEmpresa
{
    public partial class Editar : Form // Form para editar registros existentes
    {
        private string conexaoString = "server=localhost;user=root;password=Rxlucas143rx!;database=empresadb;port=3306;"; // String de conexãp com o banco de dados MySql

        public Editar() // Construtor do Form
        {
            InitializeComponent(); // Inicializa os componentes do Form
        }

        private void Editar_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void CarregarDados() // Método para carregar os dados do banco de dados e exibi-los no DataGridView do formulário
        {
            using (MySqlConnection conn = new MySqlConnection(conexaoString)) // Cria uma conexão com o banco de dados MySql
            {
                try // Tenta abrir a conexão e carregar os dados
                {
                    conn.Open(); // Abre a conexão
                    string query = "SELECT ID, Nome, Salario, Cargo, Departamento, DataContratacao FROM Funcionarios"; // Ajusta conforme a tabela criada
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn); // Cria um adaptador de dados
                    DataTable dt = new DataTable(); // Cria uma tabela de dados
                    da.Fill(dt); // Preenche a tabela com os dados do banco de dados
                    dataGridView2.DataSource = dt; // Define a fonte de dados do DataGridView como a tabela preenchida
                }
                catch (Exception ex) // Captura qualquer exceção que ocorra durante o processo
                {
                    MessageBox.Show("Erro ao carregar dados: " + ex.Message); // Exibe uma mensagem em caso de erro
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e) // Evento disparado ao clicar em uma célula do DataGridView
        {
            if (e.RowIndex >= 0) // Garante que o cabeçalho não seja clicado
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex]; // Obtém a linha clicada
                txtId.Text = row.Cells["ID"].Value.ToString(); // Preenche os campos de texto com os dados da linha selecionada
                txtNome.Text = row.Cells["Nome"].Value.ToString(); // Ajuste conforme o Nome da linha selecionada
                comboBoxDep.Text = row.Cells["Cargo"].Value.ToString(); // Ajuste conforme o Cargo da linha selecionada
                textBoxSalario.Text = row.Cells["Salario"].Value.ToString(); // Ajuste conforme o Salario da linha selecionada
                DataContratacao2.Value = Convert.ToDateTime(row.Cells["DataContratacao"].Value); // Ajuste conforme a Data da contratacao da linha selecionada
                comboBoxCargo.Text = row.Cells["Departamento"].Value.ToString(); // Ajuste conforme o Departamento da linha selecionada
                
                if (DateTime.TryParse(row.Cells["DataContratacao"].Value?.ToString(), out DateTime data))
                {
                    DataContratacao2.Value = data;
                }
            }
        }
        private void btn_Salvar2_Click(object sender, EventArgs e) // Evento disparado ao clicar no botão "Salvar"
        {
            string ID = txtId.Text; // Obtém o ID do funcionário a ser atualizado
            string nome = txtNome.Text.Trim(); // Obtém o nome do funcionário
            string cargo = comboBoxCargo.Text.Trim(); // Obtém o cargo do funcionário
            string departamento = comboBoxDep.Text.Trim(); // Obtém o departamento do funcionário
            DateTime dataContratacao = DataContratacao2.Value; // Obtém a data de contratação do funcionário
            decimal salario; // Declara a variável para o salário do funcionário
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(cargo) || string.IsNullOrEmpty(departamento) || !decimal.TryParse(textBoxSalario.Text.Trim(), out salario)) // Valida os campos obrigatórios
            {
                // Campos inválidos: apenas interrompe
                return;
            }
            try // Tenta atualizar o registro no banco de dados
            {
                using (MySqlConnection conn = Conexao.GetConnection()) // Cria uma conexão com o banco de dados MySql
                {
                    conn.Open(); // Abre a conexão
                    string query = @"UPDATE Funcionarios SET
                             Nome = @Nome, Salario = @Salario, Cargo = @Cargo, Departamento = @Departamento, DataContratacao = @DataContratacao
                             WHERE ID = @ID"; // Ajusta conforme a tabela criada
                    using (MySqlCommand cmd = new MySqlCommand(query, conn)) // Cria um comando SQL para atualizar o registro
                    {
                        cmd.Parameters.AddWithValue("@ID", ID); // Adiciona o parâmetro ID
                        cmd.Parameters.AddWithValue("@Nome", nome); // Adiciona o parâmetro Nome
                        cmd.Parameters.AddWithValue("@Salario", salario); // Adiciona o parâmetro Salario
                        cmd.Parameters.AddWithValue("@Cargo", cargo); // Adiciona o parâmetro Cargo
                        cmd.Parameters.AddWithValue("@Departamento", departamento); // Adiciona o parâmetro Departamento
                        cmd.Parameters.AddWithValue("@DataContratacao", dataContratacao); // Adiciona o parâmetro DataContratacao
                        cmd.ExecuteNonQuery(); // Executa o comando SQL
                        CarregarDados(); // Atualiza os dados no DataGridView
                        MessageBox.Show("Registro atualizado com sucesso!"); // Exibe uma mensagem de sucesso
                    }
                }
            }
            catch (Exception ex) // Captura qualquer exceção que ocorra durante o processo
            {
                Console.WriteLine(ex.Message); // Exibe o erro no console
                return; // Interrompe a execução em caso de erro
            }
        }

        private void btn_Voltar2_Click(object sender, EventArgs e) // Evento disparado ao clicar no botão "Voltar"
        {
            this.Close(); // Fecha o formulário atual
        }

        private void button1_Click(object sender, EventArgs e) // Evento disparado ao clicar no botão "Remover"
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Selecione um registro para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verifica se o valor do ID é numérico
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("O ID informado é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Deseja realmente excluir este registro?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = Conexao.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Funcionarios WHERE ID = @ID";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            // Aqui usamos o valor numérico do txtId convertido para int
                            cmd.Parameters.Add("@ID", MySqlDbType.Int32).Value = id;
                            cmd.ExecuteNonQuery();
                        }

                        CarregarDados();

                        txtId.Clear();
                        txtNome.Clear();
                        comboBoxCargo.SelectedIndex = -1;
                        comboBoxDep.SelectedIndex = -1;
                        textBoxSalario.Clear();

                        MessageBox.Show("Registro excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir registro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}






