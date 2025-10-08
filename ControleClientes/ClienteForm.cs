using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ControleClientes
{
    public partial class ClienteForm : Form
    {
        private readonly ClienteRepository _repository;
        private int? editingId = null;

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
           // cmbGenero.SelectedIndex = -1;
        }
        private void CarregarEstadoCivil()
        {
            cmbEstadoCivil.DataSource = itemEstadoCivil;
            cmbEstadoCivil.ValueMember = "Valor";
            cmbEstadoCivil.DisplayMember = "Descricao";
            // cmbEstadoCivil.SelectedIndex = -1;
        }
        public ClienteForm()
        {
            InitializeComponent();
            CarregarGeneros();
            CarregarEstadoCivil();


            _repository = new ClienteRepository();
            AtualizarGrid();
        }
        private void AtualizarGrid()
        {
            var clientes = _repository.ListarTodos();
            GridVisualizar.DataSource = clientes;
        }
        private void LimparCampos()
        {
            txtNome.Clear();
            txtEmail.Clear();
            cmbGenero.SelectedIndex = -1;
            cmbEstadoCivil.SelectedIndex = -1;
            editingId = null;
            GridVisualizar.ClearSelection();
        }

        //Tabe Cliente Consulta
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteConsulta);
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
            editingId = cliente.Id;
            cmbGenero.SelectedItem = itemGenero.FirstOrDefault(g => g.Valor == cliente.Genero);
            cmbEstadoCivil.SelectedItem = itemEstadoCivil.FirstOrDefault(ec => ec.Valor == cliente.EstadoCivil);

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
                tcCliente.SelectTab(tpClienteConsulta);
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteConsulta);
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja salvar as alterações?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Desfazer as alterações feitas
                if (editingId != null)
                {
                    var clienteExistente = _repository.ObterPorId(editingId.Value);
                    if (clienteExistente != null)
                    {
                        txtNome.Text = clienteExistente.Nome;
                        txtEmail.Text = clienteExistente.Email;
                        cmbGenero.SelectedItem = itemGenero.FirstOrDefault(g => g.Valor == clienteExistente.Genero);
                        cmbEstadoCivil.SelectedItem = itemEstadoCivil.FirstOrDefault(ec => ec.Valor == clienteExistente.EstadoCivil);
                    }
                }
                /*else
                {
                    LimparCampos();
                }*/
                ItemGenero genero = (ItemGenero)cmbGenero.SelectedItem;
                ItemEstadoCivil estadoCivil = (ItemEstadoCivil)cmbEstadoCivil.SelectedItem;

                var cliente = new Cliente()
                {
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Genero = genero.Valor,
                    EstadoCivil = estadoCivil.Valor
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

    }
}
