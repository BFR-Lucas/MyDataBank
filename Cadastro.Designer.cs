namespace MinhaEmpresa
{
    partial class Cadastro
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
            textBoxNome = new TextBox();
            btn_Voltar = new Button();
            btn_Salvar = new Button();
            DataContratacao = new DateTimePicker();
            label5 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxSalario = new TextBox();
            label4 = new Label();
            comboBoxCargo = new ComboBox();
            comboBoxDepartamento = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // textBoxNome
            // 
            textBoxNome.Location = new Point(117, 75);
            textBoxNome.Name = "textBoxNome";
            textBoxNome.Size = new Size(247, 23);
            textBoxNome.TabIndex = 5;
            textBoxNome.TextChanged += textBoxNome_TextChanged;
            // 
            // btn_Voltar
            // 
            btn_Voltar.Location = new Point(256, 274);
            btn_Voltar.Name = "btn_Voltar";
            btn_Voltar.Size = new Size(75, 26);
            btn_Voltar.TabIndex = 11;
            btn_Voltar.Text = "Voltar";
            btn_Voltar.UseVisualStyleBackColor = true;
            btn_Voltar.Click += btn_Voltar_Click;
            // 
            // btn_Salvar
            // 
            btn_Salvar.Location = new Point(158, 274);
            btn_Salvar.Name = "btn_Salvar";
            btn_Salvar.Size = new Size(75, 26);
            btn_Salvar.TabIndex = 7;
            btn_Salvar.Text = "Salvar";
            btn_Salvar.UseVisualStyleBackColor = true;
            btn_Salvar.Click += btn_Salvar_Click;
            // 
            // DataContratacao
            // 
            DataContratacao.Location = new Point(117, 245);
            DataContratacao.Name = "DataContratacao";
            DataContratacao.Size = new Size(247, 23);
            DataContratacao.TabIndex = 10;
            DataContratacao.ValueChanged += DataContratacao_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(185, 227);
            label5.Name = "label5";
            label5.Size = new Size(116, 15);
            label5.TabIndex = 4;
            label5.Text = "Data de contratação:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 109);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Salário:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 138);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Cargo:";
            // 
            // textBoxSalario
            // 
            textBoxSalario.Location = new Point(117, 104);
            textBoxSalario.Name = "textBoxSalario";
            textBoxSalario.Size = new Size(108, 23);
            textBoxSalario.TabIndex = 6;
            textBoxSalario.TextChanged += textBoxSalario_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 168);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 3;
            label4.Text = "Departamento:";
            // 
            // comboBoxCargo
            // 
            comboBoxCargo.FormattingEnabled = true;
            comboBoxCargo.Location = new Point(117, 133);
            comboBoxCargo.Name = "comboBoxCargo";
            comboBoxCargo.Size = new Size(133, 23);
            comboBoxCargo.TabIndex = 8;
            // 
            // comboBoxDepartamento
            // 
            comboBoxDepartamento.FormattingEnabled = true;
            comboBoxDepartamento.Location = new Point(117, 163);
            comboBoxDepartamento.Name = "comboBoxDepartamento";
            comboBoxDepartamento.Size = new Size(133, 23);
            comboBoxDepartamento.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 80);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 12;
            label1.Text = "Nome:";
            // 
            // Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(484, 361);
            Controls.Add(label1);
            Controls.Add(textBoxNome);
            Controls.Add(btn_Voltar);
            Controls.Add(btn_Salvar);
            Controls.Add(DataContratacao);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(textBoxSalario);
            Controls.Add(label4);
            Controls.Add(comboBoxCargo);
            Controls.Add(comboBoxDepartamento);
            Name = "Cadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro";
            Load += Cadastro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNome;
        private ComboBox comboBoxDepartamento;
        private ComboBox comboBoxCargo;
        private Label label4;
        private TextBox textBoxSalario;
        private Label label3;
        private Label label2;
        private Label label5;
        private DateTimePicker DataContratacao;
        private Button btn_Salvar;
        private Button btn_Voltar;
        private Label label1;
    }
}