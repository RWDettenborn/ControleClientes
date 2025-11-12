namespace ControleClientes
{
    partial class CadastroServico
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
            txtNomeOs = new TextBox();
            btnSalvar = new Button();
            gridServicos = new DataGridView();
            colIdOs = new DataGridViewTextBoxColumn();
            colNomeOs = new DataGridViewTextBoxColumn();
            colDescricaoOs = new DataGridViewTextBoxColumn();
            colPrecoOs = new DataGridViewTextBoxColumn();
            colCategoriaOs = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            txtPrecoOs = new TextBox();
            label3 = new Label();
            txtDescricaoOs = new TextBox();
            label4 = new Label();
            txtCategoriaOs = new TextBox();
            ((System.ComponentModel.ISupportInitialize)gridServicos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtNomeOs
            // 
            txtNomeOs.Location = new Point(12, 321);
            txtNomeOs.Name = "txtNomeOs";
            txtNomeOs.Size = new Size(273, 23);
            txtNomeOs.TabIndex = 3;
            // 
            // btnSalvar
            // 
            btnSalvar.Image = Properties.Resources.diskette;
            btnSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalvar.Location = new Point(613, 422);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(85, 26);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar   ";
            btnSalvar.TextAlign = ContentAlignment.MiddleRight;
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // gridServicos
            // 
            gridServicos.AllowUserToAddRows = false;
            gridServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridServicos.Columns.AddRange(new DataGridViewColumn[] { colIdOs, colNomeOs, colDescricaoOs, colPrecoOs, colCategoriaOs });
            gridServicos.Dock = DockStyle.Fill;
            gridServicos.Location = new Point(0, 0);
            gridServicos.Name = "gridServicos";
            gridServicos.Size = new Size(698, 274);
            gridServicos.TabIndex = 5;
            // 
            // colIdOs
            // 
            colIdOs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colIdOs.FillWeight = 20F;
            colIdOs.HeaderText = "Id";
            colIdOs.Name = "colIdOs";
            // 
            // colNomeOs
            // 
            colNomeOs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNomeOs.HeaderText = "Nome";
            colNomeOs.Name = "colNomeOs";
            // 
            // colDescricaoOs
            // 
            colDescricaoOs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDescricaoOs.HeaderText = "Descrição";
            colDescricaoOs.Name = "colDescricaoOs";
            // 
            // colPrecoOs
            // 
            colPrecoOs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPrecoOs.FillWeight = 50F;
            colPrecoOs.HeaderText = "Preço";
            colPrecoOs.Name = "colPrecoOs";
            // 
            // colCategoriaOs
            // 
            colCategoriaOs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCategoriaOs.HeaderText = "Categoria";
            colCategoriaOs.Name = "colCategoriaOs";
            // 
            // panel1
            // 
            panel1.Controls.Add(gridServicos);
            panel1.Location = new Point(0, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(698, 274);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 294);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 7;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 366);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 9;
            label2.Text = "Preço";
            // 
            // txtPrecoOs
            // 
            txtPrecoOs.Location = new Point(12, 393);
            txtPrecoOs.Name = "txtPrecoOs";
            txtPrecoOs.Size = new Size(273, 23);
            txtPrecoOs.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(329, 294);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 11;
            label3.Text = "Descrição";
            // 
            // txtDescricaoOs
            // 
            txtDescricaoOs.Location = new Point(329, 321);
            txtDescricaoOs.Name = "txtDescricaoOs";
            txtDescricaoOs.Size = new Size(302, 23);
            txtDescricaoOs.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(329, 366);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 13;
            label4.Text = "Categoria";
            // 
            // txtCategoriaOs
            // 
            txtCategoriaOs.Location = new Point(329, 393);
            txtCategoriaOs.Name = "txtCategoriaOs";
            txtCategoriaOs.Size = new Size(302, 23);
            txtCategoriaOs.TabIndex = 12;
            // 
            // CadastroServico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 450);
            Controls.Add(label4);
            Controls.Add(txtCategoriaOs);
            Controls.Add(label3);
            Controls.Add(txtDescricaoOs);
            Controls.Add(label2);
            Controls.Add(txtPrecoOs);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(btnSalvar);
            Controls.Add(txtNomeOs);
            Name = "CadastroServico";
            Text = "CadastroServico";
            ((System.ComponentModel.ISupportInitialize)gridServicos).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNomeOs;
        private Button btnSalvar;
        private DataGridView gridServicos;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtPrecoOs;
        private Label label3;
        private TextBox txtDescricaoOs;
        private Label label4;
        private TextBox txtCategoriaOs;
        private DataGridViewTextBoxColumn colIdOs;
        private DataGridViewTextBoxColumn colNomeOs;
        private DataGridViewTextBoxColumn colDescricaoOs;
        private DataGridViewTextBoxColumn colPrecoOs;
        private DataGridViewTextBoxColumn colCategoriaOs;
    }
}