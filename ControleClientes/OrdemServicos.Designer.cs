namespace ControleClientes
{
    partial class OrdemServicos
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
            cmbCliente = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cmbServico = new ComboBox();
            label3 = new Label();
            cmbStatus = new ComboBox();
            txtQuantidade = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtPreco = new TextBox();
            label6 = new Label();
            txtTotal = new TextBox();
            btnSalvarOr = new Button();
            dtpAbertura = new DateTimePicker();
            dtpConclusao = new DateTimePicker();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(23, 40);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(255, 23);
            cmbCliente.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 13);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 1;
            label1.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 80);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "Serviço";
            // 
            // cmbServico
            // 
            cmbServico.FormattingEnabled = true;
            cmbServico.Location = new Point(22, 107);
            cmbServico.Name = "cmbServico";
            cmbServico.Size = new Size(255, 23);
            cmbServico.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(156, 326);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 5;
            label3.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(156, 353);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(122, 23);
            cmbStatus.TabIndex = 4;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(23, 353);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(100, 23);
            txtQuantidade.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 326);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 7;
            label4.Text = "Quantidade";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 260);
            label5.Name = "label5";
            label5.Size = new Size(37, 15);
            label5.TabIndex = 9;
            label5.Text = "Preço";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(23, 287);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(100, 23);
            txtPreco.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(156, 260);
            label6.Name = "label6";
            label6.Size = new Size(32, 15);
            label6.TabIndex = 11;
            label6.Text = "Total";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(156, 287);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(122, 23);
            txtTotal.TabIndex = 10;
            // 
            // btnSalvarOr
            // 
            btnSalvarOr.Location = new Point(104, 415);
            btnSalvarOr.Name = "btnSalvarOr";
            btnSalvarOr.Size = new Size(75, 23);
            btnSalvarOr.TabIndex = 12;
            btnSalvarOr.Text = "Salvar";
            btnSalvarOr.UseVisualStyleBackColor = true;
            // 
            // dtpAbertura
            // 
            dtpAbertura.Location = new Point(22, 171);
            dtpAbertura.Name = "dtpAbertura";
            dtpAbertura.Size = new Size(255, 23);
            dtpAbertura.TabIndex = 13;
            // 
            // dtpConclusao
            // 
            dtpConclusao.Location = new Point(23, 224);
            dtpConclusao.Name = "dtpConclusao";
            dtpConclusao.Size = new Size(255, 23);
            dtpConclusao.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 206);
            label7.Name = "label7";
            label7.Size = new Size(32, 15);
            label7.TabIndex = 15;
            label7.Text = "Final";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 153);
            label8.Name = "label8";
            label8.Size = new Size(36, 15);
            label8.TabIndex = 16;
            label8.Text = "Inicio";
            // 
            // OrdemServicos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 450);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(dtpConclusao);
            Controls.Add(dtpAbertura);
            Controls.Add(btnSalvarOr);
            Controls.Add(label6);
            Controls.Add(txtTotal);
            Controls.Add(label5);
            Controls.Add(txtPreco);
            Controls.Add(label4);
            Controls.Add(txtQuantidade);
            Controls.Add(label3);
            Controls.Add(cmbStatus);
            Controls.Add(label2);
            Controls.Add(cmbServico);
            Controls.Add(label1);
            Controls.Add(cmbCliente);
            Name = "OrdemServicos";
            Text = "OrdemServicoForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private Label label1;
        private Label label2;
        private ComboBox cmbServico;
        private Label label3;
        private ComboBox cmbStatus;
        private TextBox txtQuantidade;
        private Label label4;
        private Label label5;
        private TextBox txtPreco;
        private Label label6;
        private TextBox txtTotal;
        private Button btnSalvarOr;
        private DateTimePicker dtpAbertura;
        private DateTimePicker dtpConclusao;
        private Label label7;
        private Label label8;
    }
}