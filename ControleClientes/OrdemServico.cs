using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleClientes
{
    public class OrdemServico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public int ServicoId { get; set; }
        public Servico Servico { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Quantidade { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataConclusao { get; set; }
        public StatusSevico Status { get; set; }
        public decimal ValorTotal
        {
            get
            {
                return Math.Round(PrecoUnitario * Quantidade, 2);
            }
        }
    }
}
