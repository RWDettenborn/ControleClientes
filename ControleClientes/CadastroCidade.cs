using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControleClientes
{
    public partial class CadastroCidade : Form
    {
        private readonly CidadeRepository _repository;
        public CadastroCidade()
        {
            InitializeComponent();
            _repository = new CidadeRepository();
        }

        private void btnCadastroCidade_Click(object sender, EventArgs e)
        {
            try
            {
                string nomeCidade = cmbNomeCidade.Text.Trim();
                string uf = cmbUfCidade.Text.Trim();

                if (string.IsNullOrEmpty(nomeCidade) || string.IsNullOrEmpty(uf))
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (uf.Length > 2)
                {
                    MessageBox.Show("A UF deve ter apenas 2 letras (Ex: SP, SC, RJ).", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Cidade novaCidade = new Cidade
                {
                    Nome = nomeCidade,
                    Uf = uf.ToUpper()
                };
                _repository.Adicionar(novaCidade);
                MessageBox.Show("Cidade cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private void LimparCampos()
            {
            cmbNomeCidade.Text = "";
            cmbUfCidade.Text = "";
            cmbNomeCidade.Focus();
            }
    }

}
