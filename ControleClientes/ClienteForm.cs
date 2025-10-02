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
    public partial class ClienteForm : Form
    {
        public ClienteForm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //Tabe Cliente Consulta
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteConsulta);
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteCadastro);
        }

        private void btnVisualisar_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteCadastro);
        }

        //Tabe Cliente Cadastro 
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Excluir Registro?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tcCliente.SelectedTab = (tpClienteConsulta);
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tcCliente.SelectedTab = (tpClienteConsulta);
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Salvar Registro?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tcCliente.SelectedTab = (tpClienteConsulta);
            }
        }

    }
}
