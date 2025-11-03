using System.Drawing.Text;

namespace MinhaEmpresa
{
    partial class Editar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView2 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nome = new DataGridViewTextBoxColumn();
            Cargo = new DataGridViewTextBoxColumn();
            Salario = new DataGridViewTextBoxColumn();
            DataContratacao = new DataGridViewTextBoxColumn();
            Departamento = new DataGridViewTextBoxColumn();
            funcionarioBindingSource = new BindingSource(components);
            funcionarioBindingSource1 = new BindingSource(components);
            txtNome = new TextBox();
            txtId = new TextBox();
            comboBoxCargo = new ComboBox();
            textBoxSalario = new TextBox();
            DataContratacao2 = new DateTimePicker();
            comboBoxDep = new ComboBox();
            btn_Salvar2 = new Button();
            btn_Voltar2 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)funcionarioBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)funcionarioBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToOrderColumns = true;
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { ID, Nome, Cargo, Salario, DataContratacao, Departamento });
            dataGridView2.DataSource = funcionarioBindingSource;
            dataGridView2.Location = new Point(12, 12);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(644, 536);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // Nome
            // 
            Nome.DataPropertyName = "Nome";
            Nome.HeaderText = "Nome";
            Nome.Name = "Nome";
            // 
            // Cargo
            // 
            Cargo.DataPropertyName = "Cargo";
            Cargo.HeaderText = "Cargo";
            Cargo.Name = "Cargo";
            // 
            // Salario
            // 
            Salario.DataPropertyName = "Salario";
            Salario.HeaderText = "Salario";
            Salario.Name = "Salario";
            // 
            // DataContratacao
            // 
            DataContratacao.DataPropertyName = "DataContratacao";
            DataContratacao.HeaderText = "DataContratacao";
            DataContratacao.Name = "DataContratacao";
            // 
            // Departamento
            // 
            Departamento.DataPropertyName = "Departamento";
            Departamento.HeaderText = "Departamento";
            Departamento.Name = "Departamento";
            // 
            // funcionarioBindingSource
            // 
            funcionarioBindingSource.DataSource = typeof(Negocio.Funcionario);
            // 
            // funcionarioBindingSource1
            // 
            funcionarioBindingSource1.DataSource = typeof(Negocio.Funcionario);
            // 
            // txtNome
            // 
            txtNome.Location = new Point(662, 56);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(346, 23);
            txtNome.TabIndex = 8;
            // 
            // txtId
            // 
            txtId.Location = new Point(689, 12);
            txtId.Name = "txtId";
            txtId.Size = new Size(68, 23);
            txtId.TabIndex = 9;
            // 
            // comboBoxCargo
            // 
            comboBoxCargo.FormattingEnabled = true;
            comboBoxCargo.Items.AddRange(new object[] { "Desenvolvedor", "Analista", "Gerente", "Designer", "Tester" });
            comboBoxCargo.Location = new Point(710, 85);
            comboBoxCargo.Name = "comboBoxCargo";
            comboBoxCargo.Size = new Size(194, 23);
            comboBoxCargo.TabIndex = 10;
            // 
            // textBoxSalario
            // 
            textBoxSalario.Location = new Point(710, 116);
            textBoxSalario.Name = "textBoxSalario";
            textBoxSalario.Size = new Size(116, 23);
            textBoxSalario.TabIndex = 11;
            // 
            // DataContratacao2
            // 
            DataContratacao2.Location = new Point(689, 207);
            DataContratacao2.Name = "DataContratacao2";
            DataContratacao2.Size = new Size(260, 23);
            DataContratacao2.TabIndex = 12;
            // 
            // comboBoxDep
            // 
            comboBoxDep.FormattingEnabled = true;
            comboBoxDep.Items.AddRange(new object[] { "TI", "RH", "Financeiro", "Marketing", "Vendas" });
            comboBoxDep.Location = new Point(756, 145);
            comboBoxDep.Name = "comboBoxDep";
            comboBoxDep.Size = new Size(148, 23);
            comboBoxDep.TabIndex = 13;
            // 
            // btn_Salvar2
            // 
            btn_Salvar2.Location = new Point(702, 236);
            btn_Salvar2.Name = "btn_Salvar2";
            btn_Salvar2.Size = new Size(75, 23);
            btn_Salvar2.TabIndex = 14;
            btn_Salvar2.Text = "Salvar";
            btn_Salvar2.UseVisualStyleBackColor = true;
            btn_Salvar2.Click += btn_Salvar2_Click;
            // 
            // btn_Voltar2
            // 
            btn_Voltar2.Location = new Point(864, 236);
            btn_Voltar2.Name = "btn_Voltar2";
            btn_Voltar2.Size = new Size(75, 23);
            btn_Voltar2.TabIndex = 15;
            btn_Voltar2.Text = "Voltar";
            btn_Voltar2.UseVisualStyleBackColor = true;
            btn_Voltar2.Click += btn_Voltar2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(662, 17);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 16;
            label1.Text = "ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(662, 38);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 17;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(666, 90);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 18;
            label3.Text = "Cargo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(663, 121);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 19;
            label4.Text = "Salário:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(668, 150);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 20;
            label5.Text = "Departamento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(756, 189);
            label6.Name = "label6";
            label6.Size = new Size(115, 15);
            label6.TabIndex = 21;
            label6.Text = "Data da Contratação";
            // 
            // button1
            // 
            button1.Location = new Point(783, 236);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 22;
            button1.Text = "Remover";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Editar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 560);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_Voltar2);
            Controls.Add(btn_Salvar2);
            Controls.Add(txtId);
            Controls.Add(txtNome);
            Controls.Add(comboBoxCargo);
            Controls.Add(textBoxSalario);
            Controls.Add(DataContratacao2);
            Controls.Add(comboBoxDep);
            Controls.Add(dataGridView2);
            Name = "Editar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Editar";
            Load += Editar_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)funcionarioBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)funcionarioBindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView2;
        private BindingSource funcionarioBindingSource;
        private BindingSource funcionarioBindingSource1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Cargo;
        private DataGridViewTextBoxColumn Salario;
        private DataGridViewTextBoxColumn DataContratacao;
        private DataGridViewTextBoxColumn Departamento;
        private TextBox txtNome;
        private TextBox txtId;
        private ComboBox comboBoxCargo;
        private TextBox textBoxSalario;
        private DateTimePicker DataContratacao2;
        private ComboBox comboBoxDep;
        private Button btn_Salvar2;
        private Button btn_Voltar2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
    }
}