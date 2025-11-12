using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleClientes
{
    public class OrdemServicoRepository
    {
        private readonly AppDbContext _context;
        public OrdemServicoRepository() => _context = new AppDbContext();

        public void Adicionar(OrdemServico os)
        {
            _context.OrdensServico.Add(os);
            _context.SaveChanges();
        }

        public List<OrdemServico> ListarTodas()
        {
            return _context.OrdensServico
                .Include(os => os.Cliente)
                .Include(os => os.Servico)
                .ToList();
        }
        public void Atualizar(OrdemServico os)
        {
            _context.OrdensServico.Update(os);
            _context.SaveChanges();
        }
    }
}
