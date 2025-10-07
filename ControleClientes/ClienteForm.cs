using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

        List<ItemGenero> itemGeneros = new List<ItemGenero>()
        {
            new ItemGenero() { Valor = Genero.Masculino, Descricao = "Masculino" },
            new ItemGenero() { Valor = Genero.Feminino, Descricao = "Feminino" },
            new ItemGenero() { Valor = Genero.Outros, Descricao = "Outros" }
        };
        private void CarregarGeneros()
        {
            cmbGenero.DataSource = itemGeneros;
            cmbGenero.ValueMember = "Valor";
            cmbGenero.DisplayMember = "Descricao";
            cmbGenero.SelectedIndex = -1; // Nenhum item selecionado inicialmente
        }
        public ClienteForm()
        {
            InitializeComponent();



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
            var cliente = new Cliente()
            {
                Nome = txtNome.Text.Trim(),
                Email = txtEmail.Text.Trim()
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
        
            if (MessageBox.Show("Salvar Registro?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tcCliente.SelectedTab = (tpClienteConsulta);
            }
        }

    }
}
