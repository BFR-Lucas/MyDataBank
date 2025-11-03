using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using MinhaEmpresa.Negocio;
using MinhaEmpresa.Dados;

namespace MinhaEmpresa.Data;

    public class FuncionarioDAO
{
    public void AdicionarFuncionario(Funcionario funcionario)
    {
        using (MySqlConnection conn = Conexao.GetConnection())
        {
            conn.Open();
            string query = "INSERT INTO Funcionarios (Nome, Cargo, Salario, DataContratacao, Departamento) VALUES (@Nome, @Cargo, @Salario, @DataContratacao, @Departamento)";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Nome", funcionario.Nome);
                cmd.Parameters.AddWithValue("@Cargo", funcionario.Cargo);
                cmd.Parameters.AddWithValue("@Salario", funcionario.Salario);
                cmd.Parameters.AddWithValue("@DataContratacao", funcionario.DataContratacao);
                cmd.Parameters.AddWithValue("@Departamento", funcionario.Departamento);

                cmd.ExecuteNonQuery();
            }
        }
    }
    public List<Funcionario> ListarFuncionario()
    {
        List<Funcionario> funcionarios = new List<Funcionario>();

        using (MySqlConnection conn = Conexao.GetConnection())
        {
            conn.Open();
            string query = "SELECT * FROM Funcionarios";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Funcionario funcionario = new Funcionario
                        {
                            ID = reader.GetInt32("ID"),
                            Nome = reader.GetString("Nome"),
                            Cargo = reader.GetString("Cargo"),
                            Salario = reader.GetDecimal("Salario"),
                            DataContratacao = reader.GetDateTime("DataContratacao"),
                            Departamento = reader.GetString("Departamento")
                        };
                        funcionarios.Add(funcionario);
                    }
                }
            }
        }

        return funcionarios;
    }
    public void RemoverFuncionario(int ID)
    {
        using (MySqlConnection conn = Conexao.GetConnection())
        {
            conn.Open();
            string query = "DELETE FROM Funcionarios WHERE ID = @ID";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
