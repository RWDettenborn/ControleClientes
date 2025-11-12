namespace ControleClientes
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClienteForm cliente = new ClienteForm();
            cliente.MdiParent = this;

            cliente.Show();

        }

        private void cascataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void ladoALadoHorizontaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ladoALadoVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void íconesMinimizadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void cidadeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            CadastroCidade cidadeForm = new CadastroCidade();
            cidadeForm.MdiParent = this;
            cidadeForm.Show();

        }

        private void ordemServiçoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            OrdemServicos osForm = new OrdemServicos();
            osForm.MdiParent = this;
            osForm.Show();
        }

        private void cadastrarOSToolStripMenuItem_Click(object sender, EventArgs e)
        {

            CadastroServico cadastroServicoForm = new CadastroServico();
            cadastroServicoForm.MdiParent = this;
            cadastroServicoForm.Show();
        }
    }
}
