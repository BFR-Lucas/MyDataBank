namespace MinhaEmpresa
{
    partial class Menu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_Cadastro = new Button();
            btn_Listar = new Button();
            btn_Editar = new Button();
            SuspendLayout();
            // 
            // btn_Cadastro
            // 
            btn_Cadastro.AutoSize = true;
            btn_Cadastro.Location = new Point(42, 24);
            btn_Cadastro.Name = "btn_Cadastro";
            btn_Cadastro.Size = new Size(294, 50);
            btn_Cadastro.TabIndex = 0;
            btn_Cadastro.Text = "Cadastrar Funcionário";
            btn_Cadastro.UseVisualStyleBackColor = true;
            btn_Cadastro.Click += btn_Cadastro_Click;
            // 
            // btn_Listar
            // 
            btn_Listar.AutoSize = true;
            btn_Listar.Location = new Point(42, 80);
            btn_Listar.Name = "btn_Listar";
            btn_Listar.Size = new Size(294, 50);
            btn_Listar.TabIndex = 1;
            btn_Listar.Text = "Listar Funcionários";
            btn_Listar.UseVisualStyleBackColor = true;
            btn_Listar.Click += btn_ListarClick;
            // 
            // btn_Editar
            // 
            btn_Editar.Location = new Point(42, 136);
            btn_Editar.Name = "btn_Editar";
            btn_Editar.Size = new Size(294, 50);
            btn_Editar.TabIndex = 2;
            btn_Editar.Text = "Editar";
            btn_Editar.UseVisualStyleBackColor = true;
            btn_Editar.Click += btn_Editar_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(378, 211);
            Controls.Add(btn_Editar);
            Controls.Add(btn_Listar);
            Controls.Add(btn_Cadastro);
            Name = "Menu";
            Text = "Gerenciamento de Funcionários";
            Load += Menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Cadastro;
        private Button btn_Listar;
        private Button btn_Editar;
    }
}
