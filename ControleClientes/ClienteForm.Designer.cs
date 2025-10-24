namespace ControleClientes
{
    partial class ClienteForm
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
            label1 = new Label();
            tcCliente = new TabControl();
            tpClienteConsulta = new TabPage();
            GridVisualizar = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colEstadoCivil = new DataGridViewTextBoxColumn();
            colCEP = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            inicialBindingSource = new BindingSource(components);
            pnlAcoes = new Panel();
            btnNovo = new Button();
            btnVisualisar = new Button();
            pnlPequisar = new Panel();
            btnPesquisar = new Button();
            txtPesquisar = new TextBox();
            tpClienteCadastro = new TabPage();
            lblUF = new Label();
            lblCidade = new Label();
            lblBairro = new Label();
            lblComplemento = new Label();
            lblNumero = new Label();
            lblLogradouro = new Label();
            cmbCidade = new ComboBox();
            txtUf = new TextBox();
            txtBairro = new TextBox();
            txtComplemento = new TextBox();
            txtNumero = new TextBox();
            txtLogradouro = new TextBox();
            btnBuscarCep = new Button();
            txtCEP = new MaskedTextBox();
            lblCEP = new Label();
            lblEstadoCivil = new Label();
            cmbEstadoCivil = new ComboBox();
            lblGenero = new Label();
            cmbGenero = new ComboBox();
            pnlFerramentas = new Panel();
            btnCancelar = new Button();
            btnExcluir = new Button();
            btnSalvar = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtNome = new TextBox();
            lblNome = new Label();
            cEPBindingSource = new BindingSource(components);
            tcCliente.SuspendLayout();
            tpClienteConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GridVisualizar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)inicialBindingSource).BeginInit();
            pnlAcoes.SuspendLayout();
            pnlPequisar.SuspendLayout();
            tpClienteCadastro.SuspendLayout();
            pnlFerramentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cEPBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // tcCliente
            // 
            tcCliente.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tcCliente.Appearance = TabAppearance.Buttons;
            tcCliente.Controls.Add(tpClienteConsulta);
            tcCliente.Controls.Add(tpClienteCadastro);
            tcCliente.Location = new Point(-4, -27);
            tcCliente.Name = "tcCliente";
            tcCliente.SelectedIndex = 0;
            tcCliente.Size = new Size(666, 390);
            tcCliente.TabIndex = 3;
            tcCliente.TabStop = false;
            // 
            // tpClienteConsulta
            // 
            tpClienteConsulta.Controls.Add(GridVisualizar);
            tpClienteConsulta.Controls.Add(pnlAcoes);
            tpClienteConsulta.Controls.Add(pnlPequisar);
            tpClienteConsulta.Location = new Point(4, 27);
            tpClienteConsulta.Name = "tpClienteConsulta";
            tpClienteConsulta.Padding = new Padding(3);
            tpClienteConsulta.Size = new Size(658, 359);
            tpClienteConsulta.TabIndex = 0;
            tpClienteConsulta.Text = "Consulta";
            tpClienteConsulta.UseVisualStyleBackColor = true;
            // 
            // GridVisualizar
            // 
            GridVisualizar.AllowUserToAddRows = false;
            GridVisualizar.AllowUserToOrderColumns = true;
            GridVisualizar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridVisualizar.Columns.AddRange(new DataGridViewColumn[] { colId, colNome, colEstadoCivil, colCEP, colEmail });
            GridVisualizar.Dock = DockStyle.Fill;
            GridVisualizar.Location = new Point(3, 35);
            GridVisualizar.Name = "GridVisualizar";
            GridVisualizar.Size = new Size(652, 287);
            GridVisualizar.TabIndex = 1;
            // 
            // colId
            // 
            colId.DataPropertyName = "ID";
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.Width = 50;
            // 
            // colNome
            // 
            colNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNome.DataPropertyName = "Nome";
            colNome.HeaderText = "Nome";
            colNome.Name = "colNome";
            // 
            // colEstadoCivil
            // 
            colEstadoCivil.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEstadoCivil.DataPropertyName = "EstadoCivil";
            colEstadoCivil.HeaderText = "EstadoCivil";
            colEstadoCivil.Name = "colEstadoCivil";
            // 
            // colCEP
            // 
            colCEP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCEP.DataPropertyName = "CEP";
            colCEP.HeaderText = "CEP";
            colCEP.Name = "colCEP";
            // 
            // colEmail
            // 
            colEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "E-mail";
            colEmail.Name = "colEmail";
            // 
            // inicialBindingSource
            // 
            inicialBindingSource.DataSource = typeof(Migrations.Inicial);
            // 
            // pnlAcoes
            // 
            pnlAcoes.Controls.Add(btnNovo);
            pnlAcoes.Controls.Add(btnVisualisar);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(3, 322);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(652, 34);
            pnlAcoes.TabIndex = 2;
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovo.Image = Properties.Resources.registro;
            btnNovo.ImageAlign = ContentAlignment.MiddleLeft;
            btnNovo.Location = new Point(443, 3);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(100, 26);
            btnNovo.TabIndex = 3;
            btnNovo.Text = "&Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnVisualisar
            // 
            btnVisualisar.Anchor = AnchorStyles.Right;
            btnVisualisar.Image = Properties.Resources.visualizar;
            btnVisualisar.ImageAlign = ContentAlignment.MiddleLeft;
            btnVisualisar.Location = new Point(549, 3);
            btnVisualisar.Name = "btnVisualisar";
            btnVisualisar.Size = new Size(100, 26);
            btnVisualisar.TabIndex = 4;
            btnVisualisar.Text = "&Visualizar";
            btnVisualisar.UseVisualStyleBackColor = true;
            btnVisualisar.Click += btnVisualisar_Click;
            // 
            // pnlPequisar
            // 
            pnlPequisar.BorderStyle = BorderStyle.FixedSingle;
            pnlPequisar.Controls.Add(btnPesquisar);
            pnlPequisar.Controls.Add(txtPesquisar);
            pnlPequisar.Dock = DockStyle.Top;
            pnlPequisar.Location = new Point(3, 3);
            pnlPequisar.Name = "pnlPequisar";
            pnlPequisar.Size = new Size(652, 32);
            pnlPequisar.TabIndex = 1;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Image = Properties.Resources.arquivo_de_documento;
            btnPesquisar.ImageAlign = ContentAlignment.MiddleLeft;
            btnPesquisar.Location = new Point(544, 2);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(98, 27);
            btnPesquisar.TabIndex = 1;
            btnPesquisar.Text = "&Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPesquisar.ForeColor = SystemColors.InfoText;
            txtPesquisar.Location = new Point(3, 5);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.PlaceholderText = "Pesquisar por nome";
            txtPesquisar.Size = new Size(538, 23);
            txtPesquisar.TabIndex = 0;
            txtPesquisar.TextAlign = HorizontalAlignment.Center;
            // 
            // tpClienteCadastro
            // 
            tpClienteCadastro.Controls.Add(lblUF);
            tpClienteCadastro.Controls.Add(lblCidade);
            tpClienteCadastro.Controls.Add(lblBairro);
            tpClienteCadastro.Controls.Add(lblComplemento);
            tpClienteCadastro.Controls.Add(lblNumero);
            tpClienteCadastro.Controls.Add(lblLogradouro);
            tpClienteCadastro.Controls.Add(cmbCidade);
            tpClienteCadastro.Controls.Add(txtUf);
            tpClienteCadastro.Controls.Add(txtBairro);
            tpClienteCadastro.Controls.Add(txtComplemento);
            tpClienteCadastro.Controls.Add(txtNumero);
            tpClienteCadastro.Controls.Add(txtLogradouro);
            tpClienteCadastro.Controls.Add(btnBuscarCep);
            tpClienteCadastro.Controls.Add(txtCEP);
            tpClienteCadastro.Controls.Add(lblCEP);
            tpClienteCadastro.Controls.Add(lblEstadoCivil);
            tpClienteCadastro.Controls.Add(cmbEstadoCivil);
            tpClienteCadastro.Controls.Add(lblGenero);
            tpClienteCadastro.Controls.Add(cmbGenero);
            tpClienteCadastro.Controls.Add(pnlFerramentas);
            tpClienteCadastro.Controls.Add(txtEmail);
            tpClienteCadastro.Controls.Add(lblEmail);
            tpClienteCadastro.Controls.Add(txtNome);
            tpClienteCadastro.Controls.Add(lblNome);
            tpClienteCadastro.Location = new Point(4, 27);
            tpClienteCadastro.Name = "tpClienteCadastro";
            tpClienteCadastro.Padding = new Padding(3);
            tpClienteCadastro.Size = new Size(658, 359);
            tpClienteCadastro.TabIndex = 1;
            tpClienteCadastro.Text = "Cadastro";
            tpClienteCadastro.UseVisualStyleBackColor = true;
            // 
            // lblUF
            // 
            lblUF.AutoSize = true;
            lblUF.Location = new Point(584, 211);
            lblUF.Name = "lblUF";
            lblUF.Size = new Size(21, 15);
            lblUF.TabIndex = 0;
            lblUF.Text = "UF";
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Location = new Point(388, 211);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(44, 15);
            lblCidade.TabIndex = 0;
            lblCidade.Text = "Cidade";
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.Location = new Point(189, 211);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(38, 15);
            lblBairro.TabIndex = 0;
            lblBairro.Text = "Bairro";
            // 
            // lblComplemento
            // 
            lblComplemento.AutoSize = true;
            lblComplemento.Location = new Point(31, 211);
            lblComplemento.Name = "lblComplemento";
            lblComplemento.Size = new Size(84, 15);
            lblComplemento.TabIndex = 0;
            lblComplemento.Text = "Complemento";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(551, 150);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "Número";
            // 
            // lblLogradouro
            // 
            lblLogradouro.AutoSize = true;
            lblLogradouro.Location = new Point(200, 150);
            lblLogradouro.Name = "lblLogradouro";
            lblLogradouro.Size = new Size(69, 15);
            lblLogradouro.TabIndex = 0;
            lblLogradouro.Text = "Logradouro";
            // 
            // cmbCidade
            // 
            cmbCidade.FormattingEnabled = true;
            cmbCidade.Location = new Point(388, 229);
            cmbCidade.Name = "cmbCidade";
            cmbCidade.Size = new Size(190, 23);
            cmbCidade.TabIndex = 11;
            // 
            // txtUf
            // 
            txtUf.Location = new Point(584, 229);
            txtUf.Name = "txtUf";
            txtUf.Size = new Size(37, 23);
            txtUf.TabIndex = 12;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(189, 229);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(193, 23);
            txtBairro.TabIndex = 10;
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(31, 229);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(152, 23);
            txtComplemento.TabIndex = 9;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(551, 167);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(70, 23);
            txtNumero.TabIndex = 8;
            // 
            // txtLogradouro
            // 
            txtLogradouro.Location = new Point(200, 167);
            txtLogradouro.Name = "txtLogradouro";
            txtLogradouro.Size = new Size(328, 23);
            txtLogradouro.TabIndex = 7;
            // 
            // btnBuscarCep
            // 
            btnBuscarCep.Location = new Point(124, 167);
            btnBuscarCep.Name = "btnBuscarCep";
            btnBuscarCep.Size = new Size(59, 23);
            btnBuscarCep.TabIndex = 6;
            btnBuscarCep.Text = "Buscar";
            btnBuscarCep.UseVisualStyleBackColor = true;
            btnBuscarCep.Click += btnBuscarCep_Click;
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(31, 168);
            txtCEP.Mask = "00000-000";
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(87, 23);
            txtCEP.TabIndex = 5;
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Location = new Point(31, 150);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(28, 15);
            lblCEP.TabIndex = 0;
            lblCEP.Text = "CEP";
            // 
            // lblEstadoCivil
            // 
            lblEstadoCivil.AutoSize = true;
            lblEstadoCivil.Location = new Point(499, 92);
            lblEstadoCivil.Name = "lblEstadoCivil";
            lblEstadoCivil.Size = new Size(68, 15);
            lblEstadoCivil.TabIndex = 0;
            lblEstadoCivil.Text = "Estado Civil";
            // 
            // cmbEstadoCivil
            // 
            cmbEstadoCivil.FormattingEnabled = true;
            cmbEstadoCivil.Location = new Point(500, 110);
            cmbEstadoCivil.Name = "cmbEstadoCivil";
            cmbEstadoCivil.Size = new Size(121, 23);
            cmbEstadoCivil.TabIndex = 4;
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Location = new Point(500, 31);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(45, 15);
            lblGenero.TabIndex = 0;
            lblGenero.Text = "Genero";
            // 
            // cmbGenero
            // 
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(500, 49);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(121, 23);
            cmbGenero.TabIndex = 3;
            // 
            // pnlFerramentas
            // 
            pnlFerramentas.Controls.Add(btnCancelar);
            pnlFerramentas.Controls.Add(btnExcluir);
            pnlFerramentas.Controls.Add(btnSalvar);
            pnlFerramentas.Dock = DockStyle.Bottom;
            pnlFerramentas.Location = new Point(3, 311);
            pnlFerramentas.Name = "pnlFerramentas";
            pnlFerramentas.Size = new Size(652, 45);
            pnlFerramentas.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Right;
            btnCancelar.Image = Properties.Resources.multiply;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(557, 11);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 31);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Image = Properties.Resources.bin;
            btnExcluir.ImageAlign = ContentAlignment.MiddleLeft;
            btnExcluir.Location = new Point(15, 11);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(90, 31);
            btnExcluir.TabIndex = 1;
            btnExcluir.Text = "&Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Anchor = AnchorStyles.Right;
            btnSalvar.Image = Properties.Resources.diskette;
            btnSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalvar.Location = new Point(445, 11);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(90, 31);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "&Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(31, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(429, 23);
            txtEmail.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(31, 92);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "E-mail";
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNome.Location = new Point(31, 49);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(429, 23);
            txtNome.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblNome.AutoSize = true;
            lblNome.Location = new Point(31, 31);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // cEPBindingSource
            // 
            cEPBindingSource.DataSource = typeof(Migrations.CEP);
            // 
            // ClienteForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(662, 365);
            Controls.Add(tcCliente);
            Controls.Add(label1);
            Name = "ClienteForm";
            Text = "Cliente";
            tcCliente.ResumeLayout(false);
            tpClienteConsulta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)GridVisualizar).EndInit();
            ((System.ComponentModel.ISupportInitialize)inicialBindingSource).EndInit();
            pnlAcoes.ResumeLayout(false);
            pnlPequisar.ResumeLayout(false);
            pnlPequisar.PerformLayout();
            tpClienteCadastro.ResumeLayout(false);
            tpClienteCadastro.PerformLayout();
            pnlFerramentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cEPBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private TabControl tcCliente;
        private TabPage tpClienteConsulta;
        private TabPage tpClienteCadastro;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtNome;
        private Label lblNome;
        private Button btnCancelar;
        private Button btnSalvar;
        private Button btnExcluir;
        private DataGridView GridVisualizar;
        private Button btnVisualisar;
        private Button btnPesquisar;
        private Button btnNovo;
        private TextBox txtPesquisar;
        private Panel pnlAcoes;
        private Panel pnlPequisar;
        private Panel pnlFerramentas;
        private Label lblGenero;
        private ComboBox cmbGenero;
        private Label lblEstadoCivil;
        private ComboBox cmbEstadoCivil;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colEstadoCivil;
        private DataGridViewTextBoxColumn colCEP;
        private DataGridViewTextBoxColumn colEmail;
        private Label lblCEP;
        private MaskedTextBox txtCEP;
        private TextBox txtLogradouro;
        private Button btnBuscarCep;
        private Label lblUF;
        private Label lblCidade;
        private Label lblBairro;
        private Label lblComplemento;
        private Label lblNumero;
        private Label lblLogradouro;
        private ComboBox cmbCidade;
        private TextBox txtUf;
        private TextBox txtBairro;
        private TextBox txtComplemento;
        private TextBox txtNumero;
        private BindingSource inicialBindingSource;
        private BindingSource cEPBindingSource;
    }
}