using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MinhaEmpresa
{
    public partial class Menu : Form
    {
        MySqlConnection conexao = new MySqlConnection("server=localhost;database=empresadb;user=root;password=Rxlucas143rx!;port=3306;");
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_Cadastro_Click(object sender, EventArgs e)
        {
            Cadastro cadastro = new Cadastro();
            cadastro.ShowDialog();
        }

        private void btn_ListarClick(object sender, EventArgs e)
        {
            Lista lista = new Lista();
            lista.ShowDialog();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            Menu menu = new Menu();
        }

        private void btn_Editar_Click(object sender, EventArgs e)
        {
            Editar editar = new Editar();
            editar.ShowDialog();
        }
    }
}