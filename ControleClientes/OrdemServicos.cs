using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ControleClientes
{
    public partial class OrdemServicos : Form
    {
        private readonly ClienteRepository _clienteRepo = new ClienteRepository();
        private readonly ServicoRepository _servicoRepo = new ServicoRepository();
        private readonly OrdemServicoRepository _osRepo = new OrdemServicoRepository();

        private List<Servico> _listaServicos;

        public OrdemServicos()
        {
            InitializeComponent();
            CarregarDadosIniciais();
            txtPreco.ReadOnly = true;
            txtTotal.ReadOnly = true;
        }

        private void CarregarDadosIniciais()
        {
            cmbCliente.DataSource = _clienteRepo.ListarTodos();
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "Id";

            _listaServicos = _servicoRepo.ListarTodos();
            cmbServico.DataSource = _listaServicos;
            cmbServico.DisplayMember = "Nome";
            cmbServico.ValueMember = "Id";

            cmbStatus.DataSource = Enum.GetValues(typeof(StatusSevico));
        }

        private void cmbServico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbServico.SelectedItem is Servico servicoSelecionado)
            {
                txtPreco.Text = servicoSelecionado.Preco.ToString("N2");
                CalcularTotal();
            }
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            if (decimal.TryParse(txtPreco.Text, out decimal preco) &&
                decimal.TryParse(txtQuantidade.Text, out decimal qtd))
            {
                decimal total = preco * qtd;
                txtTotal.Text = $"Total: R$ {total:N2}";
            }
        }

        private void btnSalvarOr_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCliente.SelectedIndex == -1 || cmbServico.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecione um Cliente e um Serviço.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtQuantidade.Text))
                {
                    MessageBox.Show("Informe a Quantidade.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var novaOS = new OrdemServico
                {
                    ClienteId = (int)cmbCliente.SelectedValue,
                    ServicoId = (int)cmbServico.SelectedValue,
                    PrecoUnitario = Convert.ToDecimal(txtPreco.Text),
                    Quantidade = Convert.ToDecimal(txtQuantidade.Text),
                    DataAbertura = dtpAbertura.Value.ToUniversalTime(),
                    DataConclusao = dtpConclusao.Value.ToUniversalTime(),
                    Status = (StatusSevico)cmbStatus.SelectedItem
                };

                _osRepo.Adicionar(novaOS);
                MessageBox.Show("OS Aberta com sucesso!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar OS: " + ex.Message);
            }
        }
    }
}
