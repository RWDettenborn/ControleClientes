namespace ControleClientes
{
    partial class CadastroCidade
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
            cmbNomeCidade = new ComboBox();
            cmbUfCidade = new ComboBox();
            cmbCidade = new Label();
            lblUfCidade = new Label();
            btnCadastroCidade = new Button();
            SuspendLayout();
            // 
            // cmbNomeCidade
            // 
            cmbNomeCidade.FormattingEnabled = true;
            cmbNomeCidade.Location = new Point(52, 84);
            cmbNomeCidade.Name = "cmbNomeCidade";
            cmbNomeCidade.Size = new Size(207, 23);
            cmbNomeCidade.TabIndex = 0;
            // 
            // cmbUfCidade
            // 
            cmbUfCidade.FormattingEnabled = true;
            cmbUfCidade.Location = new Point(52, 160);
            cmbUfCidade.Name = "cmbUfCidade";
            cmbUfCidade.Size = new Size(80, 23);
            cmbUfCidade.TabIndex = 1;
            // 
            // cmbCidade
            // 
            cmbCidade.AutoSize = true;
            cmbCidade.Location = new Point(52, 66);
            cmbCidade.Name = "cmbCidade";
            cmbCidade.Size = new Size(80, 15);
            cmbCidade.TabIndex = 2;
            cmbCidade.Text = "Nome Cidade";
            // 
            // lblUfCidade
            // 
            lblUfCidade.AutoSize = true;
            lblUfCidade.Location = new Point(52, 142);
            lblUfCidade.Name = "lblUfCidade";
            lblUfCidade.Size = new Size(21, 15);
            lblUfCidade.TabIndex = 3;
            lblUfCidade.Text = "UF";
            // 
            // btnCadastroCidade
            // 
            btnCadastroCidade.Image = Properties.Resources.diskette;
            btnCadastroCidade.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadastroCidade.Location = new Point(211, 257);
            btnCadastroCidade.Name = "btnCadastroCidade";
            btnCadastroCidade.Size = new Size(82, 23);
            btnCadastroCidade.TabIndex = 4;
            btnCadastroCidade.Text = "Cadastrar";
            btnCadastroCidade.TextAlign = ContentAlignment.MiddleRight;
            btnCadastroCidade.UseVisualStyleBackColor = true;
            btnCadastroCidade.Click += btnCadastroCidade_Click;
            // 
            // CadastroCidade
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(305, 292);
            Controls.Add(btnCadastroCidade);
            Controls.Add(lblUfCidade);
            Controls.Add(cmbCidade);
            Controls.Add(cmbUfCidade);
            Controls.Add(cmbNomeCidade);
            Name = "CadastroCidade";
            Text = "CadastroCidade";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbNomeCidade;
        private ComboBox cmbUfCidade;
        private Label cmbCidade;
        private Label lblUfCidade;
        private Button btnCadastroCidade;
    }
}