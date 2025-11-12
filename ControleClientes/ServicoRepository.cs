using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleClientes
{
    public class ServicoRepository
    {
        private readonly AppDbContext _context;
        public ServicoRepository() => _context = new AppDbContext();
        public void Adicionar(Servico servico)
        {
            _context.Servicos.Add(servico);
            _context.SaveChanges();
        }
        public List<Servico> ListarTodos()
        {
            return _context.Servicos.ToList();
        }
        public void Remover(int id)
        {
            var s = _context.Servicos.Find(id);
            if (s != null) { _context.Servicos.Remove(s); _context.SaveChanges(); }
        }
        public void Atualizar(Servico servico)
        {
            _context.Servicos.Update(servico);
            _context.SaveChanges();
        }
    }
}
