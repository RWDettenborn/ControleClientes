using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControleClientes
{
    public partial class CadastroServico : Form
    {
        private readonly ServicoRepository _repository = new ServicoRepository();
        public CadastroServico()
        {
            InitializeComponent();
            AtualizarGrid();
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                var servico = new Servico
                {
                    Nome = txtNomeOs.Text,
                    Descricao = txtDescricaoOs.Text,
                    Preco = Convert.ToDecimal(txtPrecoOs.Text),
                    Categoria = txtCategoriaOs.Text
                };

                _repository.Adicionar(servico);
                MessageBox.Show("Serviço salvo!");
                AtualizarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void AtualizarGrid()
        {
            gridServicos.DataSource = _repository.ListarTodos();
        }
    }
}
