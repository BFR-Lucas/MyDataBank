using MySql.Data.MySqlClient;
using System;

namespace MinhaEmpresa.Dados
{
    public class Conexao
    {
        private static string connectionString = "server=localhost;database=empresadb;user=root;password=Rxlucas143rx!;port=3306;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

