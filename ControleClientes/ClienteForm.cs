using ControleClientes.Migrations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ControleClientes
{
    public partial class ClienteForm : Form
    {
        private readonly ClienteRepository _repository;
        private int? editingId = null;

        private List<Cidade> _cidades;
        private readonly CidadeRepository _cidadeRepository;

        List<ItemGenero> itemGenero = new List<ItemGenero>
        {
            new ItemGenero { Valor = Genero.Masculino, Descricao = "Masculino" },
            new ItemGenero { Valor = Genero.Feminino, Descricao = "Feminino" },
            new ItemGenero { Valor = Genero.Outros, Descricao = "Outros" }
        };
        List<ItemEstadoCivil> itemEstadoCivil = new List<ItemEstadoCivil>
        {
            new ItemEstadoCivil { Valor = EstadoCivil.Solteiro, Descricao = "Solteiro" },
            new ItemEstadoCivil { Valor = EstadoCivil.Casado, Descricao = "Casado" },
            new ItemEstadoCivil { Valor = EstadoCivil.Separado, Descricao = "Separado" },
            new ItemEstadoCivil { Valor = EstadoCivil.Divorciado, Descricao = "Divorciado" },
            new ItemEstadoCivil { Valor = EstadoCivil.Viuvo, Descricao = "Viúvo" },
            new ItemEstadoCivil { Valor = EstadoCivil.UniaoEstavel, Descricao = "União Estavel" }

        };
        private void CarregarGeneros()
        {
            cmbGenero.DataSource = itemGenero;
            cmbGenero.ValueMember = "Valor";
            cmbGenero.DisplayMember = "Descricao";
            cmbGenero.SelectedIndex = -1;
        }
        private void CarregarEstadoCivil()
        {
            cmbEstadoCivil.DataSource = itemEstadoCivil;
            cmbEstadoCivil.ValueMember = "Valor";
            cmbEstadoCivil.DisplayMember = "Descricao";
            cmbEstadoCivil.SelectedIndex = -1;
        }
        private void CarregarCidades()
        {
            _cidades = _cidadeRepository.ListarTodos();
            cmbCidade.DataSource = _cidades;
            cmbCidade.DisplayMember = "Nome";
            cmbCidade.ValueMember = "Id";
            cmbCidade.SelectedIndex = -1;
        }

        public ClienteForm()
        {
            InitializeComponent();

            _repository = new ClienteRepository();
            _cidadeRepository = new CidadeRepository();
            CarregarCidades();
            CarregarGeneros();
            CarregarEstadoCivil();

            ConfigurarGrid();
            AtualizarGrid();
        }
        private void ConfigurarGrid()
        {
            GridVisualizar.AutoGenerateColumns = false;
            GridVisualizar.Columns.Clear();
            GridVisualizar.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            GridVisualizar.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nome",
                HeaderText = "Nome",
                Width = 122,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            GridVisualizar.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EstadoCivil",
                HeaderText = "Estado Civil",
                Width = 80,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            GridVisualizar.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CEP",
                HeaderText = "CEP",
                Width = 20,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            GridVisualizar.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void AtualizarGrid()
        {
            var clientes = _repository.ListarTodos();
            GridVisualizar.DataSource = null; 
            GridVisualizar.DataSource = clientes; 
            GridVisualizar.Refresh();
        }
        private void LimparCampos()
        {
            txtNome.Clear();
            txtEmail.Clear();
            cmbGenero.SelectedIndex = -1;
            cmbEstadoCivil.SelectedIndex = -1;
            txtCEP.Clear();
            editingId = null;
            txtComplemento.Clear();
            txtLogradouro.Clear();
            txtBairro.Clear();
            cmbCidade.SelectedIndex = -1;
            txtUf.Clear();
            txtNumero.Clear();
            GridVisualizar.ClearSelection();
        }
        //
        private async Task<Endereco> BuscarCepAsync(string cep)
        {
            string url = $"https://viacep.com.br/ws/{cep}/json/";
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Endereco>(responseBody);
                }
                else
                    throw new Exception($"Consultando o CEP. Código de status: {response.StatusCode}");
            }
        }

        //Tabe Cliente Consulta
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            var clientes = _repository.ObterPorNome(txtPesquisar.Text);
            GridVisualizar.DataSource = null;
            GridVisualizar.DataSource = clientes;
            GridVisualizar.Refresh();
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tcCliente.SelectedTab = (tpClienteCadastro);
        }

        private void btnVisualisar_Click(object sender, EventArgs e)
        {
            if (GridVisualizar.SelectedRows.Count == 0)
                return;
            var cliente = (Cliente)GridVisualizar.SelectedRows[0].DataBoundItem;
            txtNome.Text = cliente.Nome;
            txtEmail.Text = cliente.Email;
            txtCEP.Text = cliente.CEP;
            txtLogradouro.Text = cliente.Logradouro;
            txtNumero.Text = cliente.Numero;
            txtComplemento.Text = cliente.Complemento;
            txtBairro.Text = cliente.Bairro;
            editingId = cliente.Id;

            cmbGenero.SelectedItem = itemGenero.FirstOrDefault(g => g.Valor == cliente.Genero);
            cmbEstadoCivil.SelectedItem = itemEstadoCivil.FirstOrDefault(ec => ec.Valor == cliente.EstadoCivil);

            var cidadeDoCliente = _cidades.FirstOrDefault(c => c.Id == cliente.CidadeId);
            if (cidadeDoCliente != null)
            {
                cmbCidade.SelectedItem = cidadeDoCliente;
                txtUf.Text = cidadeDoCliente.Uf;
            }
            else
            {
                cmbCidade.SelectedIndex = -1;
                txtUf.Clear();
            }

            tcCliente.SelectTab(tpClienteCadastro);
        }


        //Tabe Cliente Cadastro 
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (GridVisualizar.SelectedRows.Count == 0)
                return;
            if (MessageBox.Show("Excluir registro?", "Clientes",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var cliente = (Cliente)GridVisualizar.SelectedRows[0].DataBoundItem;
                _repository.Remover(cliente.Id);
                AtualizarGrid();
                LimparCampos();
                tcCliente.SelectTab(tpClienteConsulta);
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tcCliente.SelectedTab = (tpClienteConsulta);
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja salvar as alterações?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cidade cidadeSelecionada = (Cidade)cmbCidade.SelectedItem;
                if (cidadeSelecionada == null)
                {
                    MessageBox.Show("Por favor, selecione uma cidade válida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Desfazer as alterações feitas
                if (editingId != null)
                {
                    var clienteExistente = _repository.ObterPorId(editingId.Value);
                    if (clienteExistente != null)
                    {
                        clienteExistente.Nome = txtNome.Text.Trim();
                        clienteExistente.Email = txtEmail.Text.Trim();
                        clienteExistente.CEP = txtCEP.Text;
                        clienteExistente.Logradouro = txtLogradouro.Text;
                        clienteExistente.Bairro = txtBairro.Text;
                        clienteExistente.Complemento = txtComplemento.Text;
                        clienteExistente.Numero = txtNumero.Text;
                        clienteExistente.CidadeId = cidadeSelecionada.Id;
                        cmbGenero.SelectedItem = itemGenero.FirstOrDefault(g => g.Valor == clienteExistente.Genero);
                        cmbEstadoCivil.SelectedItem = itemEstadoCivil.FirstOrDefault(ec => ec.Valor == clienteExistente.EstadoCivil);
                    }
                }
               
                ItemGenero genero = (ItemGenero)cmbGenero.SelectedItem;
                ItemEstadoCivil estadoCivil = (ItemEstadoCivil)cmbEstadoCivil.SelectedItem;

                var cliente = new Cliente()
                {
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    CEP = txtCEP.Text.Trim(),
                    Bairro = txtBairro.Text.Trim(),
                    Logradouro = txtLogradouro.Text.Trim(),
                    Complemento = txtComplemento.Text.Trim(),
                    Numero = txtNumero.Text.Trim(),
                    Genero = genero.Valor,
                    EstadoCivil = estadoCivil.Valor,
                    CidadeId = cidadeSelecionada.Id

                };
                if (editingId == null)
                    _repository.Adicionar(cliente);
                else
                {
                    cliente.Id = editingId.Value;
                    _repository.Atualizar(cliente);
                }

                LimparCampos();
                AtualizarGrid();
                tcCliente.SelectTab(tpClienteConsulta);

            }


        }

        private async void btnBuscarCep_Click(object sender, EventArgs e)
        {
            string cep = txtCEP.Text.Trim();
            if (string.IsNullOrEmpty(cep))
            {
                MessageBox.Show("Por favor, insira um CEP válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Endereco endereco = await BuscarCepAsync(cep);
                txtCEP.Text = endereco.CEP;
                txtLogradouro.Text = endereco.Logradouro;
                txtBairro.Text = endereco.Bairro;
                cmbCidade.Text = endereco.Localidade;
                txtComplemento.Text = endereco.Complemento;
                txtUf.Text = endereco.Uf;
                txtNumero.Text = endereco.Numero;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Erro na requisição HTTP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Desserializando o JSON: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

    }
}
